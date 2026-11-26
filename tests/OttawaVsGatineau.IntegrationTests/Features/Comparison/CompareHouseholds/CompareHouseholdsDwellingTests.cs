using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;

namespace OttawaVsGatineau.IntegrationTests.Features.Comparison.CompareHouseholds;

// GET /comparisons with a dwelling (task 3.6), on the real reference data: each of the eight households in a dwelling of task 3.4, its
// dwelling in the query string, the lines "Loyer" and "Électricité et chauffage" exact to the cent on the side of its case, its taxes
// unchanged and its benefits with the Ontario energy and property tax credit on the rent of its neighbourhood; the dwelling echoed in the
// response and absent from it without one; and the 400 that names each field of the dwelling at fault. The expected amounts are read
// from the cases, never written here.
public sealed class CompareHouseholdsDwellingTests(PostgresDatabase database)
{
    private static readonly string[] HousingPrefixes = ["housing.", "electricity.", "natural-gas."];

    // The sales taxes of the household on its basket (sales-tax.*, task 3.8), which task 3.9 serves: until then, never read here.
    private const string SalesTaxPrefix = "sales-tax.";

    public static TheoryData<string> Cases() =>
    [
        "ottawa-housing-single-city-average-55000", "ottawa-housing-single-orleans-est-55000",
        "ottawa-housing-family-city-average-85000-55000", "ottawa-housing-family-orleans-est-85000-55000",
        "gatineau-housing-single-city-average-55000", "gatineau-housing-single-le-plateau-55000",
        "gatineau-housing-family-city-average-85000-55000", "gatineau-housing-family-le-plateau-85000-55000",
    ];

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Finds_each_case_in_a_dwelling_exact_to_the_cent_with_its_dwelling_in_the_query_string(string caseId)
    {
        var (queryString, lines, dwelling) = Case(caseId);
        var ottawa = caseId.StartsWith("ottawa-", StringComparison.Ordinal);
        await using var app = new AppFactory(database);

        var comparison = await Get(app, queryString);

        comparison.Dwelling.ShouldBe(dwelling);
        comparison.Lines.Select(line => line.Id).TakeLast(2).ShouldBe(["rent", "electricity-and-heating"]);
        var rent = comparison.Lines.Single(line => line.Id == "rent");
        var energy = comparison.Lines.Single(line => line.Id == "electricity-and-heating");
        rent.Label.ShouldBe("Loyer");
        energy.Label.ShouldBe("Électricité et chauffage");
        rent.Direction.ShouldBe(ComparisonNames.Paid);
        energy.Direction.ShouldBe(ComparisonNames.Paid);
        rent.Sources.ShouldNotBeEmpty();
        energy.Sources.ShouldNotBeEmpty();
        var served = comparison.Lines.SelectMany(line => ottawa ? line.Trace.Ottawa : line.Trace.Gatineau).ToDictionary(step => step.LineId, step => step.Amount);
        var housing = rent.Trace.Ottawa.Concat(energy.Trace.Ottawa).Select(step => (step.LineId, step.Amount));
        (ottawa ? housing : rent.Trace.Gatineau.Concat(energy.Trace.Gatineau).Select(step => (step.LineId, step.Amount)))
            .ShouldBe(lines.Where(line => HousingPrefixes.Any(prefix => line.LineId.StartsWith(prefix, StringComparison.Ordinal))));
        foreach (var (lineId, amount) in lines.Where(line => !IsCashFlowLine(line.LineId) && !line.LineId.StartsWith(SalesTaxPrefix, StringComparison.Ordinal)))
            served[lineId].ShouldBe(amount, $"{caseId}: {lineId}");
        var paid = comparison.Lines.Where(line => line.Direction == ComparisonNames.Paid).Sum(line => ottawa ? line.Ottawa : line.Gatineau);
        var received = comparison.Lines.Single(line => line.Id == "benefits");
        (ottawa ? comparison.Remaining.Ottawa : comparison.Remaining.Gatineau)
            .ShouldBe(comparison.GrossIncome - paid + (ottawa ? received.Ottawa : received.Gatineau));
        comparison.Assumptions.Select(assumption => assumption.Id).ShouldNotContain("benefits.ontario-energy-property-rent");
        comparison.Assumptions.Select(assumption => assumption.Id).TakeLast(5).ShouldBe(
            ["housing.rent-source", "housing.rent-not-estimated", "housing.heating", "housing.energy-use", "housing.ontario-tiered-plan"]);
    }

    [Fact]
    public async Task Serves_no_dwelling_and_no_line_of_the_housing_without_bedrooms()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(ComparisonModule.Route + "?year=2026&income=55000", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var json = JsonNode.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))!.AsObject();
        json.ContainsKey("dwelling").ShouldBeFalse();
        json["lines"]!.AsArray().Select(line => (string)line!["id"]!).ShouldBe(["taxes-and-contributions", "benefits"]);
        json["assumptions"]!.AsArray().Select(assumption => (string)assumption!["id"]!).ShouldContain("benefits.ontario-energy-property-rent");
    }

    [Fact]
    public async Task Takes_the_average_of_each_city_and_a_rent_without_the_heating_by_default()
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, "?year=2026&income=55000&bedrooms=two-bedrooms");

        comparison.Dwelling.ShouldBe(new DwellingDto("two-bedrooms", null, null, false));
        comparison.Lines.Single(line => line.Id == "electricity-and-heating").Trace.Ottawa.Select(step => step.LineId).ShouldContain("natural-gas.total");
        comparison.Assumptions.Single(assumption => assumption.Id == "housing.rent-source").Text
            .ShouldContain("À Ottawa, la moyenne de la ville, cote de fiabilité");
    }

    [Theory]
    [InlineData("&bedrooms=four-bedrooms", "bedrooms")]
    [InlineData("&bedrooms=one-bedroom&ottawaNeighbourhood=le-plateau", "ottawaNeighbourhood")]
    [InlineData("&bedrooms=one-bedroom&gatineauNeighbourhood=Le-Plateau", "gatineauNeighbourhood")]
    [InlineData("&bedrooms=studio&ottawaNeighbourhood=orleans-est", "ottawaNeighbourhood")]
    [InlineData("&bedrooms=studio&gatineauNeighbourhood=masson-angers", "gatineauNeighbourhood")]
    [InlineData("&ottawaNeighbourhood=orleans-est", "ottawaNeighbourhood")]
    [InlineData("&gatineauNeighbourhood=le-plateau", "gatineauNeighbourhood")]
    [InlineData("&heatingIncluded=true", "heatingIncluded")]
    public async Task Rejects_a_dwelling_at_fault_with_a_validation_problem_that_names_its_field(string dwelling, string field)
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(ComparisonModule.Route + "?year=2026&income=55000" + dwelling, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe([field]);
    }

    [Fact]
    public async Task Names_the_bedrooms_that_a_neighbourhood_publishes_when_it_publishes_no_rent_for_those_of_the_dwelling()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(
            ComparisonModule.Route + "?year=2026&income=55000&bedrooms=studio&ottawaNeighbourhood=orleans-est", TestContext.Current.CancellationToken);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors["ottawaNeighbourhood"].ShouldBe(
            ["'ottawaNeighbourhood': the SCHL publishes no rent of studio in orleans-est, only of one-bedroom, two-bedrooms, three-bedrooms-or-more: choose another neighbourhood, or the average of the city without one."]);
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

    // The query string of the household of a case (its adults with their workplace, its children, its dwelling in its neighbourhood on
    // the side of the case), every line of the case in the order of the file, and the dwelling that the response echoes.
    private static (string QueryString, (string LineId, decimal Amount)[] Lines, DwellingDto Dwelling) Case(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        var household = json.RootElement.GetProperty("household");
        var adults = household.GetProperty("adults").EnumerateArray().ToArray();
        var query = Invariant($"?year=2026&income={adults[0].GetProperty("employmentIncome").GetDecimal()}&workplace={adults[0].GetProperty("workplace").GetString()}");
        if (adults.Length > 1)
            query += Invariant($"&secondIncome={adults[1].GetProperty("employmentIncome").GetDecimal()}&secondWorkplace={adults[1].GetProperty("workplace").GetString()}");
        foreach (var child in household.GetProperty("children").EnumerateArray())
        {
            query += Invariant($"&child={child.GetProperty("age").GetInt32()}");
            if (child.TryGetProperty("childcare", out var childcare))
            {
                query += Invariant($",{childcare.GetProperty("daysPerWeek").GetInt32()}");
                if (childcare.TryGetProperty("dailyRate", out var rate))
                    query += Invariant($",{rate.GetDecimal()}");
            }
        }

        var dwelling = household.GetProperty("dwelling");
        var bedrooms = dwelling.GetProperty("bedrooms").GetString()!;
        var heatingIncluded = dwelling.GetProperty("heatingIncluded").GetBoolean();
        var neighbourhood = dwelling.TryGetProperty("neighbourhood", out var code) ? code.GetString() : null;
        var ottawa = id.StartsWith("ottawa-", StringComparison.Ordinal);
        query += $"&bedrooms={bedrooms}&heatingIncluded={(heatingIncluded ? "true" : "false")}";
        if (neighbourhood is not null)
            query += $"&{(ottawa ? "ottawa" : "gatineau")}Neighbourhood={neighbourhood}";

        var lines = json.RootElement.GetProperty("lines").EnumerateArray()
            .Select(line => (line.GetProperty("id").GetString()!, line.GetProperty("amount").GetDecimal()))
            .ToArray();
        return (query, lines, new DwellingDto(bedrooms, ottawa ? neighbourhood : null, ottawa ? null : neighbourhood, heatingIncluded));
    }

    private static string Invariant(FormattableString text) => text.ToString(CultureInfo.InvariantCulture);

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
