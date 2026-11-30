using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;

namespace OttawaVsGatineau.IntegrationTests.Features.Comparison.CompareHouseholds;

// GET /comparisons with a house (task 5.20), on the real reference data: each of the six households that own their house of task 5.19,
// its prices on each side in the query string, every line of its case exact to the cent on its side, the line « Impôt foncier et
// services municipaux » in place of the rent and the purchase in a section apart that never changes what is left; the house echoed in
// the response and absent from it without one; and the 400 that names the field of a house at fault. The expected amounts are read from
// the cases, never written here.
public sealed class CompareHouseholdsHomeTests(PostgresDatabase database)
{
    public static TheoryData<string> Cases() =>
    [
        "ottawa-owner-family-120000-0", "gatineau-owner-family-120000-0",
        "ottawa-owner-single-55000", "gatineau-owner-single-55000",
        "ottawa-owner-couple-55000-55000", "gatineau-owner-couple-55000-55000",
    ];

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Finds_each_case_of_an_owner_exact_to_the_cent_with_its_house_in_the_query_string(string caseId)
    {
        var (queryString, lines, home) = Case(caseId);
        var ottawa = caseId.StartsWith("ottawa-", StringComparison.Ordinal);
        await using var app = new AppFactory(database);

        var comparison = await Get(app, queryString);

        comparison.Home.ShouldBe(home);
        comparison.Dwelling.ShouldBeNull();
        comparison.Lines.Select(line => line.Id).ShouldNotContain("rent");
        comparison.Lines.Select(line => line.Id).ShouldNotContain("purchase");
        var property = comparison.Lines.Single(line => line.Id == "property-tax");
        (property.Label, property.Direction).ShouldBe(("Impôt foncier et services municipaux", ComparisonNames.Paid));
        property.Sources.ShouldNotBeEmpty();
        var purchase = comparison.Purchase.ShouldNotBeNull();
        (purchase.Id, purchase.Label, purchase.Direction).ShouldBe(("purchase", "Achat de la maison", ComparisonNames.Paid));
        purchase.Sources.ShouldNotBeEmpty();
        var served = comparison.Lines.Append(purchase).SelectMany(line => ottawa ? line.Trace.Ottawa : line.Trace.Gatineau)
            .ToDictionary(step => step.LineId, step => step.Amount);
        foreach (var (lineId, amount) in lines.Where(line => !IsCashFlowLine(line.LineId)))
            served[lineId].ShouldBe(amount, $"{caseId}: {lineId}");
        var paid = comparison.Lines.Where(line => line.Direction == ComparisonNames.Paid).Sum(line => ottawa ? line.Ottawa : line.Gatineau);
        var received = comparison.Lines.Single(line => line.Id == "benefits");
        (ottawa ? comparison.Remaining.Ottawa : comparison.Remaining.Gatineau)
            .ShouldBe(comparison.GrossIncome - paid + (ottawa ? received.Ottawa : received.Gatineau));
        comparison.Assumptions.Select(assumption => assumption.Id).ShouldContain("home.mortgage-and-insurance");
        comparison.Assumptions.Single(assumption => assumption.Id == "home.purchase").Lines.ShouldBe(["purchase"]);
    }

    [Fact]
    public async Task Serves_no_house_and_no_purchase_without_its_prices()
    {
        await using var app = new AppFactory(database);
        var response = await app.CreateClient().GetAsync(ComparisonModule.Route + "?year=2026&income=55000", TestContext.Current.CancellationToken);
        var json = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var document = JsonDocument.Parse(json);
        document.RootElement.TryGetProperty("home", out _).ShouldBeFalse();
        document.RootElement.TryGetProperty("purchase", out _).ShouldBeFalse();
    }

    [Theory]
    [InlineData("&ottawaHomePrice=49999&gatineauHomePrice=500000", "ottawaHomePrice")]
    [InlineData("&ottawaHomePrice=500000", "gatineauHomePrice")]
    [InlineData("&gatineauHomePrice=abc&ottawaHomePrice=500000", "gatineauHomePrice")]
    [InlineData("&bedrooms=studio&ottawaHomePrice=500000&gatineauHomePrice=500000", "ottawaHomePrice")]
    [InlineData("&firstHome=true", "firstHome")]
    public async Task Rejects_a_house_at_fault_with_a_validation_problem_that_names_its_field(string home, string field)
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(ComparisonModule.Route + "?year=2026&income=55000" + home, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        problem.RootElement.GetProperty("errors").TryGetProperty(field, out _).ShouldBeTrue(field);
    }

    private static async Task<ComparisonDto> Get(AppFactory app, string queryString)
    {
        var response = await app.CreateClient().GetAsync(ComparisonModule.Route + queryString, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var comparison = await response.Content.ReadFromJsonAsync<ComparisonDto>(TestContext.Current.CancellationToken);
        comparison.ShouldNotBeNull();
        return comparison;
    }

    private static bool IsCashFlowLine(string lineId)
    {
        var id = lineId.StartsWith("adult-", StringComparison.Ordinal) ? lineId[(lineId.IndexOf('.', StringComparison.Ordinal) + 1)..] : lineId;
        return id.StartsWith("withholding.", StringComparison.Ordinal) || id.StartsWith("settlement.", StringComparison.Ordinal) || id.StartsWith("instalments.", StringComparison.Ordinal);
    }

    // The query string of the household of a case (its adults with their workplace, its children, its cars, its house at its price on the
    // side of the case and at that of the case of the same household across the river), every line of the case in the order of the file,
    // and the house that the response echoes.
    private static (string QueryString, (string LineId, decimal Amount)[] Lines, HomeDto Home) Case(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(PathOf(id)));
        var household = json.RootElement.GetProperty("household");
        var adults = household.GetProperty("adults").EnumerateArray().ToArray();
        string[] income = ["income", "secondIncome"];
        string[] workplace = ["workplace", "secondWorkplace"];
        var query = "?year=2026";
        for (var index = 0; index < adults.Length; index++)
        {
            query += Invariant($"&{income[index]}={adults[index].GetProperty("employmentIncome").GetDecimal()}");
            if (adults[index].TryGetProperty("workplace", out var place))
                query += $"&{workplace[index]}={place.GetString()}";
        }

        foreach (var child in household.GetProperty("children").EnumerateArray())
            query += Invariant($"&child={child.GetProperty("age").GetInt32()}");
        if (household.TryGetProperty("cars", out var cars))
        {
            foreach (var car in cars.EnumerateArray())
                query += Invariant($"&car={car.GetProperty("annualKilometres").GetInt32()}");
        }

        var ottawa = id.StartsWith("ottawa-", StringComparison.Ordinal);
        var home = household.GetProperty("home");
        using var pair = JsonDocument.Parse(File.ReadAllText(PathOf(ottawa ? "gatineau-" + id["ottawa-".Length..] : "ottawa-" + id["gatineau-".Length..])));
        var own = home.GetProperty("price").GetDecimal();
        var other = pair.RootElement.GetProperty("household").GetProperty("home").GetProperty("price").GetDecimal();
        var firstHome = home.GetProperty("firstHome").GetBoolean();
        var (ottawaPrice, gatineauPrice) = ottawa ? (own, other) : (other, own);
        query += Invariant($"&ottawaHomePrice={ottawaPrice}&gatineauHomePrice={gatineauPrice}&firstHome={(firstHome ? "true" : "false")}");

        var lines = json.RootElement.GetProperty("lines").EnumerateArray()
            .Select(line => (line.GetProperty("id").GetString()!, line.GetProperty("amount").GetDecimal()))
            .ToArray();
        return (query, lines, new HomeDto(ottawaPrice, gatineauPrice, firstHome));
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

    private static string PathOf(string id) => Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json");

    private static string Root
    {
        get
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (!File.Exists(Path.Combine(root.FullName, "OttawaVsGatineau.slnx")))
                root = root.Parent ?? throw new InvalidOperationException("No OttawaVsGatineau.slnx above the tests.");
            return root.FullName;
        }
    }
}
