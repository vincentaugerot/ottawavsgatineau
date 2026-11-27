using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;

namespace OttawaVsGatineau.IntegrationTests.Features.Comparison.CompareHouseholds;

// GET /comparisons with cars and public transit (task 3.14), on the real reference data: each of the eight households of the
// transportation of tasks 3.13 and 4.1, its cars, the public transit of its adults and its dwelling in the query string, the lines "Auto" and
// "Transport en commun" exact to the cent on the side of its case, after the sales taxes, every other line of the case unchanged; the cars
// and the public transit echoed in the response and absent from it without them; and the 400 that names each field at fault. The
// expected amounts are read from the cases, never written here.
public sealed class CompareHouseholdsTransportTests(PostgresDatabase database)
{
    private static readonly string[] TransportPrefixes = ["car.", "transit."];

    public static TheoryData<string> Cases() =>
    [
        "ottawa-transport-commuter-55000", "ottawa-transport-family-85000-55000",
        "gatineau-transport-commuter-55000", "gatineau-transport-family-85000-55000",
        "ottawa-transport-couple-55000-55000", "ottawa-transport-single-55000",
        "gatineau-transport-couple-55000-55000", "gatineau-transport-single-55000",
    ];

    // The households with a car or public transit that one request compares on both sides (task 4.1, the household archetypes of phase
    // 4): the couple with one car, without a workplace; the single adult by public transit whose employer is in Ottawa, then in Gatineau,
    // on its own side of the river on one side and across it on the other.
    public static TheoryData<string, string, string> Pairs() => new()
    {
        { "?year=2026&income=55000&secondIncome=55000&bedrooms=two-bedrooms&heatingIncluded=false&car=15000", "ottawa-transport-couple-55000-55000", "gatineau-transport-couple-55000-55000" },
        { "?year=2026&income=55000&workplace=ottawa&transitTeleworkDays=2&bedrooms=one-bedroom&heatingIncluded=true", "ottawa-transport-single-55000", "gatineau-transport-commuter-55000" },
        { "?year=2026&income=55000&workplace=gatineau&transitTeleworkDays=2&bedrooms=one-bedroom&heatingIncluded=true", "ottawa-transport-commuter-55000", "gatineau-transport-single-55000" },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task Finds_each_case_of_the_transportation_exact_to_the_cent_with_its_cars_and_its_public_transit_in_the_query_string(string caseId)
    {
        var (queryString, lines, cars, transit) = Case(caseId);
        var ottawa = caseId.StartsWith("ottawa-", StringComparison.Ordinal);
        await using var app = new AppFactory(database);

        var comparison = await Get(app, queryString);

        comparison.Cars.ShouldBe(cars.Length == 0 ? null : cars);
        comparison.Adults.Select(adult => adult.Transit?.TeleworkDaysPerWeek).ShouldBe(transit);
        string[] transport = [.. cars.Length > 0 ? ["car"] : Array.Empty<string>(), .. transit.Any(days => days is not null) ? ["transit"] : Array.Empty<string>()];
        comparison.Lines.Select(line => line.Id).SkipWhile(id => id != "sales-tax").Skip(1).ShouldBe(transport);
        foreach (var line in comparison.Lines.Where(line => line.Id is "car" or "transit"))
        {
            line.Label.ShouldBe(line.Id == "car" ? "Auto" : "Transport en commun");
            line.Direction.ShouldBe(ComparisonNames.Paid);
            line.Sources.ShouldNotBeEmpty();
            line.Gap.ShouldBe(line.Gatineau - line.Ottawa);
        }

        comparison.Lines.Where(line => line.Id is "car" or "transit").SelectMany(line => ottawa ? line.Trace.Ottawa : line.Trace.Gatineau)
            .Select(step => (step.LineId, step.Amount))
            .ShouldBe(lines.Where(line => TransportPrefixes.Any(prefix => line.LineId.StartsWith(prefix, StringComparison.Ordinal))));
        var served = comparison.Lines.SelectMany(line => ottawa ? line.Trace.Ottawa : line.Trace.Gatineau).ToDictionary(step => step.LineId, step => step.Amount);
        foreach (var (lineId, amount) in lines.Where(line => !IsCashFlowLine(line.LineId)))
            served[lineId].ShouldBe(amount, $"{caseId}: {lineId}");
        var paid = comparison.Lines.Where(line => line.Direction == ComparisonNames.Paid).Sum(line => ottawa ? line.Ottawa : line.Gatineau);
        var received = comparison.Lines.Single(line => line.Id == "benefits");
        (ottawa ? comparison.Remaining.Ottawa : comparison.Remaining.Gatineau)
            .ShouldBe(comparison.GrossIncome - paid + (ottawa ? received.Ottawa : received.Gatineau));
    }

    [Theory]
    [MemberData(nameof(Pairs))]
    public async Task Finds_both_cases_of_each_pair_exact_to_the_cent_in_one_request(string queryString, string ottawaCase, string gatineauCase)
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, queryString);

        foreach (var (caseId, ottawa) in new[] { (ottawaCase, true), (gatineauCase, false) })
        {
            var served = comparison.Lines.SelectMany(line => ottawa ? line.Trace.Ottawa : line.Trace.Gatineau).ToDictionary(step => step.LineId, step => step.Amount);
            var lines = Case(caseId).Lines.Where(line => !IsCashFlowLine(line.LineId)).ToArray();
            served.Keys.Where(lineId => !IsCashFlowLine(lineId)).ShouldBe(lines.Select(line => line.LineId), ignoreOrder: true, caseId);
            foreach (var (lineId, amount) in lines)
                served[lineId].ShouldBe(amount, $"{caseId}: {lineId}");
        }
    }

    [Fact]
    public async Task Serves_neither_cars_nor_public_transit_nor_their_lines_without_them()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(ComparisonModule.Route + "?year=2026&income=55000&workplace=gatineau", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var json = JsonNode.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken))!.AsObject();
        json.ContainsKey("cars").ShouldBeFalse();
        json["adults"]!.AsArray().ShouldAllBe(adult => !adult!.AsObject().ContainsKey("transit"));
        json["lines"]!.AsArray().Select(line => (string)line!["id"]!).ShouldBe(["taxes-and-contributions", "benefits", "sales-tax"]);
        json["assumptions"]!.AsArray().Select(assumption => (string)assumption!["id"]!)
            .ShouldNotContain(id => id.StartsWith("car.", StringComparison.Ordinal) || id.StartsWith("transit.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Says_what_the_cars_and_the_public_transit_assume()
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, "?year=2026&income=55000&workplace=ottawa&car=12000&transitTeleworkDays=5");

        comparison.Cars.ShouldBe([new CarDto(1, 12000)]);
        comparison.Lines.Single(line => line.Id == "transit").Ottawa.ShouldBe(0m);
        comparison.Assumptions.Select(assumption => assumption.Id).TakeLast(6).ShouldBe(
            ["car.insurance-estimate", "car.typical-vehicle", "car.registration-and-licence", "car.exclusions", "transit.rule", "transit.telework"]);
    }

    [Theory]
    [InlineData("&car=15000&car=8000&car=5000", "car")]
    [InlineData("&car=15000&car=0", "car[1]")]
    [InlineData("&car=100001", "car[0]")]
    [InlineData("&car=quinze", "car[0]")]
    [InlineData("&transitTeleworkDays=2", "transitTeleworkDays")]
    [InlineData("&workplace=ottawa&transitTeleworkDays=6", "transitTeleworkDays")]
    [InlineData("&workplace=ottawa&transitTeleworkDays=-1", "transitTeleworkDays")]
    [InlineData("&workplace=ottawa&secondTransitTeleworkDays=2", "secondTransitTeleworkDays")]
    [InlineData("&workplace=ottawa&secondIncome=40000&secondTransitTeleworkDays=2", "secondTransitTeleworkDays")]
    [InlineData("&workplace=ottawa&secondIncome=40000&secondWorkplace=gatineau&secondTransitTeleworkDays=7", "secondTransitTeleworkDays")]
    public async Task Rejects_cars_or_public_transit_at_fault_with_a_validation_problem_that_names_its_field(string transport, string field)
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(ComparisonModule.Route + "?year=2026&income=55000" + transport, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe([field]);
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

    // The query string of the household of a case (its adults with their workplace and their public transit, its children, its dwelling
    // in the average of each city, its cars), every line of the case in the order of the file, and the cars and the public transit that
    // the response echoes.
    private static (string QueryString, (string LineId, decimal Amount)[] Lines, CarDto[] Cars, int?[] Transit) Case(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        var household = json.RootElement.GetProperty("household");
        var adults = household.GetProperty("adults").EnumerateArray().ToArray();
        var query = Invariant($"?year=2026&income={adults[0].GetProperty("employmentIncome").GetDecimal()}&workplace={adults[0].GetProperty("workplace").GetString()}");
        if (adults.Length > 1)
            query += Invariant($"&secondIncome={adults[1].GetProperty("employmentIncome").GetDecimal()}&secondWorkplace={adults[1].GetProperty("workplace").GetString()}");
        int?[] transit = [.. adults.Select(adult => adult.TryGetProperty("transit", out var commute) ? (int?)commute.GetProperty("teleworkDaysPerWeek").GetInt32() : null)];
        if (transit[0] is { } first)
            query += Invariant($"&transitTeleworkDays={first}");
        if (transit.Length > 1 && transit[1] is { } second)
            query += Invariant($"&secondTransitTeleworkDays={second}");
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
        query += $"&bedrooms={dwelling.GetProperty("bedrooms").GetString()}&heatingIncluded={(dwelling.GetProperty("heatingIncluded").GetBoolean() ? "true" : "false")}";
        CarDto[] cars = [.. household.GetProperty("cars").EnumerateArray().Select((car, index) => new CarDto(index + 1, car.GetProperty("annualKilometres").GetInt32()))];
        foreach (var car in cars)
            query += Invariant($"&car={car.AnnualKilometres}");

        var lines = json.RootElement.GetProperty("lines").EnumerateArray()
            .Select(line => (line.GetProperty("id").GetString()!, line.GetProperty("amount").GetDecimal()))
            .ToArray();
        return (query, lines, cars, transit);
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
