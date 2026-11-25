using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.IntegrationTests.Features.Sources;
using OttawaVsGatineau.Shared.Persistence;

namespace OttawaVsGatineau.IntegrationTests.Features.Comparison.CompareHouseholds;

// GET /comparisons on the real reference data: each pair of reference cases of a single person (data/reference-cases/2026/),
// found by HTTP exact to the cent, the total of each side, the gap and every line of their traces, without a workplace as in phase 1
// and with each workplace as the README of the cases pairs them (task 2.4); the cash flow of the commuter and of the reverse case, served
// apart from the lines, and absent without a workplace (task 2.5); the 400 of each invalid filter;
// and the confidence of the line, on the real data, all captured, then on the same data cross-checked by the maintainer but for one
// value. The expected amounts are read from the cases, never written here.
public sealed class CompareHouseholdsTests(PostgresDatabase database)
{
    private const string Route = ComparisonModule.Route;

    private const string TotalLine = "total.taxes-and-contributions";

    private static readonly string[] CashFlowPrefixes = ["withholding.", "settlement.", "instalments."];

    // TestInstants.Start, 2100-01-04 at 09:00 UTC, is 04:00 on the same day in Ottawa.
    private static readonly DateOnly Today = new(2100, 1, 4);

    [Theory]
    [InlineData(30000)]
    [InlineData(55000)]
    [InlineData(85000)]
    [InlineData(125000)]
    [InlineData(250000)]
    public async Task Finds_the_total_of_each_side_and_the_gap_of_the_reference_cases_exact_to_the_cent(int income)
    {
        var ottawa = Case($"ottawa-single-{income}");
        var gatineau = Case($"gatineau-single-{income}");
        await using var app = new AppFactory(database);

        var comparison = await Get(app, $"?year=2026&income={income}");

        comparison.Year.ShouldBe(2026);
        comparison.GrossIncome.ShouldBe(ottawa.EmploymentIncome);
        var line = comparison.Lines.ShouldHaveSingleItem();
        line.Id.ShouldBe("taxes-and-contributions");
        line.Label.ShouldBe("Impôts et cotisations");
        line.Ottawa.ShouldBe(ottawa.Amounts[TotalLine]);
        line.Gatineau.ShouldBe(gatineau.Amounts[TotalLine]);
        line.Gap.ShouldBe(gatineau.Amounts[TotalLine] - ottawa.Amounts[TotalLine]);
        line.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(ottawa.Amounts.Select(amount => (amount.Key, amount.Value)));
        line.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(gatineau.Amounts.Select(amount => (amount.Key, amount.Value)));
        comparison.CashFlow.ShouldBeNull();
        var ottawaRemaining = ottawa.EmploymentIncome - ottawa.Amounts[TotalLine];
        var gatineauRemaining = gatineau.EmploymentIncome - gatineau.Amounts[TotalLine];
        comparison.Remaining.ShouldBe(new SidesDto(ottawaRemaining, gatineauRemaining, gatineauRemaining - ottawaRemaining));
        var ottawaMonthly = decimal.Round(ottawaRemaining / 12, 2, MidpointRounding.AwayFromZero);
        var gatineauMonthly = decimal.Round(gatineauRemaining / 12, 2, MidpointRounding.AwayFromZero);
        comparison.MonthlyRemaining.ShouldBe(new SidesDto(ottawaMonthly, gatineauMonthly, gatineauMonthly - ottawaMonthly));
    }

    // The pairs of the README of the cases (task 2.3): workplace=ottawa puts the commuter of Gatineau in face of the employee of Ottawa,
    // workplace=gatineau the reverse case in face of the employee of Gatineau.
    public static TheoryData<string, string, string> WorkplacePairs()
    {
        var pairs = new TheoryData<string, string, string>();
        foreach (var income in new[] { 30000, 55000, 85000, 125000, 250000 })
        {
            pairs.Add(ComparisonNames.Ottawa, $"ottawa-single-{income}", $"gatineau-commuter-{income}");
            pairs.Add(ComparisonNames.Gatineau, $"ottawa-commuter-{income}", $"gatineau-single-{income}");
        }

        return pairs;
    }

    [Theory]
    [MemberData(nameof(WorkplacePairs))]
    public async Task Finds_with_a_workplace_the_pair_of_cases_of_the_README_exact_to_the_cent(string workplace, string ottawaCase, string gatineauCase)
    {
        var ottawa = Case(ottawaCase);
        var gatineau = Case(gatineauCase);
        await using var app = new AppFactory(database);

        var comparison = await Get(app, $"?year=2026&income={ottawa.EmploymentIncome}&workplace={workplace}");

        comparison.Workplace.ShouldBe(workplace);
        comparison.GrossIncome.ShouldBe(gatineau.EmploymentIncome);
        var line = comparison.Lines.ShouldHaveSingleItem();
        line.Ottawa.ShouldBe(ottawa.Amounts[TotalLine]);
        line.Gatineau.ShouldBe(gatineau.Amounts[TotalLine]);
        line.Gap.ShouldBe(gatineau.Amounts[TotalLine] - ottawa.Amounts[TotalLine]);
        line.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(ottawa.Amounts.Select(amount => (amount.Key, amount.Value)));
        line.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(gatineau.Amounts.Select(amount => (amount.Key, amount.Value)));
        comparison.Assumptions.ShouldBeEmpty();
    }

    // The cash flow of the commuter case of the pair, exact to the cent, each step under the line identifier of the case, and what is
    // left as without it.
    [Theory]
    [MemberData(nameof(WorkplacePairs))]
    public async Task Serves_with_a_workplace_the_cash_flow_of_the_commuter_case_apart_from_the_lines(string workplace, string ottawaCase, string gatineauCase)
    {
        var commuter = workplace == ComparisonNames.Ottawa ? gatineauCase : ottawaCase;
        var cashFlow = CashFlowOf(commuter);
        var lines = Case(commuter);
        await using var app = new AppFactory(database);

        var comparison = await Get(app, $"?year=2026&income={lines.EmploymentIncome}&workplace={workplace}");

        var section = comparison.CashFlow.ShouldNotBeNull();
        section.Side.ShouldBe(workplace == ComparisonNames.Ottawa ? ComparisonNames.Gatineau : ComparisonNames.Ottawa);
        section.Trace.Select(step => (step.LineId, step.Amount)).ShouldBe(cashFlow);
        section.Trace.ShouldAllBe(step => step.Form != null && step.FormLine != null && step.Label.Length > 0);
        section.Confidence.Level.ShouldBe("to-confirm");
        section.Sources.ShouldNotBeEmpty();
        section.Notes.Select(note => note.Id).ShouldContain("cash-flow.first-year");
        section.Notes.Select(note => note.Id).ShouldContain("cash-flow.no-additional-withholding");
        var remaining = workplace == ComparisonNames.Ottawa ? comparison.Remaining.Gatineau : comparison.Remaining.Ottawa;
        remaining.ShouldBe(lines.EmploymentIncome - lines.Amounts[TotalLine]);
    }

    [Fact]
    public async Task Serves_the_due_dates_of_the_instalments_and_of_the_quebec_balance_of_the_commuter()
    {
        await using var app = new AppFactory(database);
        var taxation = app.Services.GetRequiredService<TaxationReference>();

        var commuter = (await Get(app, "?year=2026&income=250000&workplace=ottawa")).CashFlow.ShouldNotBeNull();
        var reverse = (await Get(app, "?year=2026&income=250000&workplace=gatineau")).CashFlow.ShouldNotBeNull();

        commuter.InstalmentDueDates.ShouldBe([new DateOnly(2026, 3, 15), new DateOnly(2026, 6, 15), new DateOnly(2026, 9, 15), new DateOnly(2026, 12, 15)]);
        commuter.Sources.Select(source => source.Id).ShouldBe(SourceIds([.. taxation.QuebecCommuterCashFlowValues(2026)]));
        commuter.Notes.Select(note => note.Id).ShouldContain("cash-flow.quebec-tax-transfer");
        reverse.BalanceDueDate.ShouldBeNull();
        reverse.Sources.Select(source => source.Id).ShouldBe(SourceIds([.. taxation.OntarioCommuterCashFlowValues(2026)]));
        reverse.Notes.Select(note => note.Id).ShouldContain("cash-flow.interprovincial-indicator");
    }

    [Fact]
    public async Task Says_without_a_workplace_that_each_side_assumes_an_employer_of_its_province()
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, "?year=2026&income=85000");

        comparison.Workplace.ShouldBeNull();
        var assumption = comparison.Assumptions.ShouldHaveSingleItem();
        assumption.Id.ShouldBe("workplace.employer-on-each-side");
        assumption.Text.ShouldContain("nouvel arrivant qui n'a pas encore d'emploi");
    }

    [Fact]
    public async Task Gives_the_line_with_a_workplace_the_sources_of_the_values_that_each_side_reads_for_that_employer()
    {
        await using var app = new AppFactory(database);
        var taxation = app.Services.GetRequiredService<TaxationReference>();

        var commuter = (await Get(app, "?year=2026&income=85000&workplace=ottawa")).Lines.Single();
        var reverse = (await Get(app, "?year=2026&income=85000&workplace=gatineau")).Lines.Single();

        commuter.Sources.Select(source => source.Id).ShouldBe(SourceIds([.. taxation.OntarioResidentValues(2026), .. taxation.QuebecCommuterValues(2026)]));
        reverse.Sources.Select(source => source.Id).ShouldBe(SourceIds([.. taxation.OntarioCommuterValues(2026), .. taxation.QuebecResidentValues(2026)]));
    }

    [Fact]
    public async Task Answers_with_the_trace_the_sources_and_the_edition_of_the_reference_data()
    {
        await using var app = new AppFactory(database);
        var catalog = app.Services.GetRequiredService<ReferenceCatalog>();
        var taxation = app.Services.GetRequiredService<TaxationReference>();

        var comparison = await Get(app, "?year=2026&income=85000");

        comparison.Edition.Years.ShouldBe([2026]);
        comparison.Edition.Fingerprint.ShouldBe(catalog.Edition.Fingerprint);
        comparison.ConfidenceOn.ShouldBe(Today);
        var line = comparison.Lines.Single();
        var federal = line.Trace.Ottawa.Single(step => step.LineId == "federal.net-tax");
        federal.Label.ShouldNotBeNullOrWhiteSpace();
        federal.Form.ShouldBe("t1");
        line.Trace.Gatineau.Select(step => step.LineId).ShouldContain("quebec.tax");
        var values = taxation.OntarioResidentValues(2026).Concat(taxation.QuebecResidentValues(2026)).ToArray();
        var cited = values
            .Select(value => value.Citation.Source)
            .DistinctBy(source => source.Id)
            .OrderBy(source => source.Id, StringComparer.Ordinal)
            .Select(source => new LineSourceDto(source.Id, source.Publisher, source.Title, source.Url.OriginalString, ReferenceNames.NameOf(source.Authority)));
        line.Sources.ShouldBe(cited);
        line.Sources.ShouldNotBeEmpty();
        // Every value of data/2026/ is captured by an agent and waits for the cross-check of the maintainer.
        line.Confidence.Level.ShouldBe(ReferenceNames.ToConfirm);
        line.Confidence.OldestRecordedOn.ShouldBe(values.Min(value => value.Citation.RecordedOn));
    }

    // The calculation never reads the database (D2): an instance whose connection string points to no server starts and computes.
    [Fact]
    public async Task Starts_and_computes_without_a_reachable_database()
    {
        await using var app = new AppFactory(database);
        var unreachable = app.WithWebHostBuilder(builder => builder.UseSetting(
            $"ConnectionStrings:{PersistenceServiceCollectionExtensions.ConnectionStringName}",
            "Host=127.0.0.1;Port=1;Database=none;Username=none;Password=none;Timeout=1"));

        var response = await unreachable.CreateClient().GetAsync(Route + "?year=2026&income=85000", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var comparison = await response.Content.ReadFromJsonAsync<ComparisonDto>(TestContext.Current.CancellationToken);
        comparison.ShouldNotBeNull().Lines.ShouldHaveSingleItem().Id.ShouldBe("taxes-and-contributions");
    }

    [Fact]
    public async Task A_line_whose_values_are_all_cross_checked_is_official_and_one_value_that_is_not_makes_it_to_confirm()
    {
        await using var app = new AppFactory(database);

        var confirmed = await Get(app, "?year=2026&income=85000", Confirmed());
        var oneLeft = await Get(app, "?year=2026&income=85000", Confirmed(except: ("data/2026/quebec/income-tax.json", "$.livingAloneAmount.amount")));

        confirmed.Lines.Single().Confidence.Level.ShouldBe(ReferenceNames.Official);
        oneLeft.Lines.Single().Confidence.Level.ShouldBe(ReferenceNames.ToConfirm);
        oneLeft.Lines.Single().Ottawa.ShouldBe(confirmed.Lines.Single().Ottawa);
    }

    [Fact]
    public async Task Rejects_a_request_without_its_filters_with_a_validation_problem_before_its_handler()
    {
        await using var app = new AppFactory(database);

        var problem = await Rejected(app, "");

        problem.Errors.Keys.ShouldBe(["year", "income"]);
    }

    [Theory]
    [InlineData("?year=2025&income=85000", "year")]
    [InlineData("?year=2027&income=85000", "year")]
    [InlineData("?year=2026&income=-0.01", "income")]
    [InlineData("?year=2026&income=1000000.01", "income")]
    [InlineData("?year=2026&income=85000.005", "income")]
    [InlineData("?income=85000", "year")]
    [InlineData("?year=2026", "income")]
    [InlineData("?year=2026&income=85000&workplace=remote", "workplace")]
    [InlineData("?year=2026&income=85000&workplace=Ottawa", "workplace")]
    [InlineData("?year=2026&income=85000&workplace=montreal", "workplace")]
    [InlineData("?year=2026&income=85000&workplace=", "workplace")]
    public async Task Rejects_each_invalid_filter_with_a_validation_problem_that_names_it(string queryString, string field)
    {
        await using var app = new AppFactory(database);

        var problem = await Rejected(app, queryString);

        problem.Errors.Keys.ShouldBe([field]);
    }

    [Theory]
    [InlineData("?year=abc&income=85000", "Year")]
    [InlineData("?year=2026&income=abc", "Income")]
    public async Task Rejects_a_filter_that_is_not_a_number_when_it_binds_the_request(string queryString, string field)
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route + queryString, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldContain(field);
    }

    private static async Task<ComparisonDto> Get(AppFactory app, string queryString, ReferenceCatalog? catalog = null)
    {
        var instance = app.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<TimeProvider>(new FakeTimeProvider(TestInstants.Start));
            if (catalog is null)
                return;

            // The catalog of the test: the parameters of Taxation and the household budgets are built on it when the instance starts,
            // as AddTaxationModule and AddComparisonModule build them from the provider.
            services.AddSingleton(catalog);
        }));
        var response = await instance.CreateClient().GetAsync(Route + queryString, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var comparison = await response.Content.ReadFromJsonAsync<ComparisonDto>(TestContext.Current.CancellationToken);
        comparison.ShouldNotBeNull();
        return comparison;
    }

    private static async Task<HttpValidationProblemDetails> Rejected(WebApplicationFactory<Program> app, string queryString)
    {
        var response = await app.CreateClient().GetAsync(Route + queryString, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        return problem;
    }

    // The real reference data of the clone, each citation counter-checked by the maintainer, or reviewed for an interpretation 3, but
    // the value at except, left as the file writes it (captured).
    private static ReferenceCatalog Confirmed((string File, string Path)? except = null) =>
        ReferenceCatalog.Load(RepositoryData.Files().ToDictionary(
            file => file.Key,
            file => file.Key == ReferenceCatalog.SourcesFile ? file.Value : Confirm(file.Key, file.Value, except),
            StringComparer.Ordinal));

    private static byte[] Confirm(string file, byte[] bytes, (string File, string Path)? except)
    {
        var root = JsonNode.Parse(bytes)!;
        Visit(root, "$");
        return Encoding.UTF8.GetBytes(root.ToJsonString());

        void Visit(JsonNode node, string path)
        {
            switch (node)
            {
                case JsonObject value when value["citation"] is JsonObject citation:
                    if (except != (file, path))
                    {
                        var level = citation["interpretation"]!["level"]!.GetValue<int>();
                        citation["verification"] = new JsonObject
                        {
                            ["status"] = level == 3 ? "reviewed" : "counter-checked",
                            ["by"] = "maintainer",
                            ["on"] = "2026-11-25",
                        };
                    }

                    break;
                case JsonObject group:
                    foreach (var (name, child) in group.ToArray())
                        if (child is not null)
                            Visit(child, $"{path}.{name}");
                    break;
                case JsonArray list:
                    for (var index = 0; index < list.Count; index++)
                        Visit(list[index]!, $"{path}[{index}]");
                    break;
            }
        }
    }

    private static string[] SourceIds(Domain.Sources.CitedValue[] values) =>
        [.. values.Select(value => value.Citation.Source.Id).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    // The employment income of the single adult of a reference case, and the amount of each of its annual lines, in the order of the
    // file, without the lines of the cash flow of a commuter (withholding.*, settlement.*, instalments.*), which CashFlowOf reads.
    private static (decimal EmploymentIncome, IReadOnlyDictionary<string, decimal> Amounts) Case(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        var root = json.RootElement;
        var income = root.GetProperty("household").GetProperty("adults").EnumerateArray().Single().GetProperty("employmentIncome").GetDecimal();
        var amounts = new OrderedDictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in root.GetProperty("lines").EnumerateArray())
        {
            var lineId = line.GetProperty("id").GetString()!;
            if (!CashFlowPrefixes.Any(prefix => lineId.StartsWith(prefix, StringComparison.Ordinal)))
                amounts.Add(lineId, line.GetProperty("amount").GetDecimal());
        }
        return (income, amounts);
    }

    // The lines of the cash flow of a commuter case, in the order of the file.
    private static (string LineId, decimal Amount)[] CashFlowOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("lines").EnumerateArray()
                .Select(line => (LineId: line.GetProperty("id").GetString()!, Amount: line.GetProperty("amount").GetDecimal()))
                .Where(line => CashFlowPrefixes.Any(prefix => line.LineId.StartsWith(prefix, StringComparison.Ordinal))),
        ];
    }

    private static string Root
    {
        get
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (!File.Exists(Path.Combine(root.FullName, "OttawaVsGatineau.slnx")))
                root = root.Parent ?? throw new InvalidOperationException($"No OttawaVsGatineau.slnx above {AppContext.BaseDirectory}.");
            return root.FullName;
        }
    }
}
