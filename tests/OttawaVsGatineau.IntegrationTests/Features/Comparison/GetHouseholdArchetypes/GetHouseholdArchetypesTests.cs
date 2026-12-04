using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Comparison.GetHouseholdArchetypes;

namespace OttawaVsGatineau.IntegrationTests.Features.Comparison.GetHouseholdArchetypes;

// GET /comparisons/archetypes?year= on the reference data embedded in the application (task 4.2): the eight household archetypes of the
// maintainer (one an owner, task 5.21; the couples with one and three children, task 5.28), each with its name, its description, its query string and its cases; then each archetype
// compared by GET /comparisons with its query string, which gives on each side every line of its case exact to the cent, in the order of
// the case, the cash flow of the side where the adult works across the river, and the purchase of the house of an owner, apart. The expected amounts are read from the cases, never written here.
public sealed class GetHouseholdArchetypesTests(PostgresDatabase database)
{
    private const string Route = ComparisonModule.Route + "/archetypes";

    private static readonly string[] CashFlowPrefixes = ["withholding.", "settlement.", "instalments."];

    private const string PurchasePrefix = "purchase.";

    [Fact]
    public async Task Lists_the_household_archetypes_of_the_year_with_their_name_their_query_and_their_cases()
    {
        await using var app = new AppFactory(database);

        var archetypes = await Archetypes(app);

        archetypes.Select(archetype => (archetype.Code, archetype.OttawaCase, archetype.GatineauCase)).ShouldBe(
        [
            ("personne-seule", "ottawa-housing-single-city-average-55000", "gatineau-housing-single-city-average-55000"),
            ("couple-sans-enfant", "ottawa-transport-couple-55000-55000", "gatineau-transport-couple-55000-55000"),
            ("couple-un-enfant", "ottawa-transport-family-one-child-85000-55000", "gatineau-transport-family-one-child-85000-55000"),
            ("famille-garderie", "ottawa-transport-family-85000-55000", "gatineau-transport-family-85000-55000"),
            ("couple-trois-enfants", "ottawa-transport-family-three-children-85000-55000", "gatineau-transport-family-three-children-85000-55000"),
            ("navetteur", "ottawa-transport-single-55000", "gatineau-transport-commuter-55000"),
            ("cas-inverse", "ottawa-transport-commuter-55000", "gatineau-transport-single-55000"),
            ("famille-proprietaire", "ottawa-owner-family-120000-0", "gatineau-owner-family-120000-0"),
        ]);
        var households = app.Services.GetRequiredService<HouseholdArchetypes>().Of(2026);
        archetypes.ShouldBe(
        [
            .. households.Select(archetype => new HouseholdArchetypeDto(
                archetype.Code,
                ComparisonNames.ArchetypeNameOf(archetype.Code)!,
                ComparisonNames.ArchetypeDescriptionOf(archetype.Code)!,
                ComparisonNames.QueryOf(archetype.Household),
                archetype.OttawaCase,
                archetype.GatineauCase)),
        ]);
        archetypes[0].Name.ShouldBe("Personne seule");
        archetypes[0].Query.ShouldBe("year=2026&income=55000&bedrooms=one-bedroom&heatingIncluded=true");
    }

    public static TheoryData<string> Codes() => [.. ComparisonNames.Archetypes];

    [Theory]
    [MemberData(nameof(Codes))]
    public async Task Gives_on_each_side_the_lines_of_its_case_exact_to_the_cent_in_the_order_of_the_case(string code)
    {
        await using var app = new AppFactory(database);
        var archetype = (await Archetypes(app)).Single(archetype => archetype.Code == code);

        var response = await app.CreateClient().GetAsync(ComparisonModule.Route + "?" + archetype.Query, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var comparison = await response.Content.ReadFromJsonAsync<ComparisonDto>(TestContext.Current.CancellationToken);
        comparison.ShouldNotBeNull();
        foreach (var (caseId, side) in new[] { (archetype.OttawaCase, ComparisonNames.Ottawa), (archetype.GatineauCase, ComparisonNames.Gatineau) })
        {
            var lines = CaseLines(caseId);
            var served = comparison.Lines
                .SelectMany(line => side == ComparisonNames.Ottawa ? line.Trace.Ottawa : line.Trace.Gatineau)
                .Select(step => (step.LineId, step.Amount));
            served.ShouldBe(lines.Where(line => !IsCashFlowLine(line.LineId) && !IsPurchaseLine(line.LineId)), $"{code}: {caseId}");
            IReadOnlyList<StepDto> purchase = comparison.Purchase is { } bought ? side == ComparisonNames.Ottawa ? bought.Trace.Ottawa : bought.Trace.Gatineau : [];
            purchase.Select(step => (step.LineId, step.Amount)).ShouldBe(lines.Where(line => IsPurchaseLine(line.LineId)), $"{code}: {caseId}");
            comparison.CashFlows.Where(cashFlow => cashFlow.Side == side).SelectMany(cashFlow => cashFlow.Trace)
                .Select(step => (step.LineId, step.Amount))
                .ShouldBe(lines.Where(line => IsCashFlowLine(line.LineId)), $"{code}: {caseId}");
        }
    }

    [Fact]
    public async Task Rejects_a_request_without_its_filters_with_a_validation_problem_before_its_handler()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe(["year"]);
    }

    [Fact]
    public async Task Rejects_a_year_that_no_comparison_covers()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route + "?year=2025", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors["year"].ShouldBe(["'year' must be a year of the reference data: 2026."]);
    }

    private static async Task<HouseholdArchetypeDto[]> Archetypes(AppFactory app)
    {
        var response = await app.CreateClient().GetAsync(Route + "?year=2026", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var archetypes = await response.Content.ReadFromJsonAsync<HouseholdArchetypeDto[]>(TestContext.Current.CancellationToken);
        return archetypes.ShouldNotBeNull();
    }

    private static bool IsCashFlowLine(string lineId)
    {
        var id = lineId.StartsWith("adult-", StringComparison.Ordinal) ? lineId[(lineId.IndexOf('.', StringComparison.Ordinal) + 1)..] : lineId;
        return CashFlowPrefixes.Any(prefix => id.StartsWith(prefix, StringComparison.Ordinal));
    }

    private static bool IsPurchaseLine(string lineId) => lineId.StartsWith(PurchasePrefix, StringComparison.Ordinal);

    // Every line of the case, in the order of its file.
    private static (string LineId, decimal Amount)[] CaseLines(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("lines").EnumerateArray()
                .Select(line => (line.GetProperty("id").GetString()!, line.GetProperty("amount").GetDecimal())),
        ];
    }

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
