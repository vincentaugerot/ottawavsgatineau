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
// apart from the lines, and absent without a workplace (task 2.5); each pair of reference cases of a couple (task 2.8), with the second
// adult in the query string, and the cash flow of each adult who works across the river; each pair of reference cases of a family
// (task 2.14), its children in the query string, the line of its childcare apart from the taxes; the line of the benefits of all 36
// cases, received, without the Ontario energy and property tax credit, which the API serves only with a rent (task 2.15); the 400 of
// each invalid filter;
// and the confidence of the line, on the real data, all captured, then on the same data cross-checked by the maintainer but for one
// value. The expected amounts are read from the cases, never written here.
public sealed class CompareHouseholdsTests(PostgresDatabase database)
{
    private const string Route = ComparisonModule.Route;

    private const string TotalLine = "total.taxes-and-contributions";

    private static readonly string[] CashFlowPrefixes = ["withholding.", "settlement.", "instalments."];

    // The benefits of the household (benefits.*, task 2.12), served in a line of their own (task 2.15).
    private const string BenefitsPrefix = "benefits.";

    // The sales taxes of the household on its basket (sales-tax.*, task 3.8), served in a line of their own, last (task 3.9).
    private const string SalesTaxPrefix = "sales-tax.";

    private const string SalesTaxTotalLine = "sales-tax.total";

    private const string BenefitsTotalLine = "benefits.total";

    // The Ontario energy and property tax credit, which the API never serves before the line of the housing gives a rent (decision of
    // the maintainer, task 2.10): the cases of Ottawa have it on the rent of their written assumption.
    private const string EnergyPropertyPrefix = "benefits.ontario-energy-property.";

    private const string EnergyPropertyCreditLine = "benefits.ontario-energy-property.credit";

    // The lines of the childcare (childcare.*, task 2.13), served in a line of their own.
    private const string ChildcarePrefix = "childcare.";

    private const string ChildcareTotalLine = "childcare.total";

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
        comparison.Lines.Select(line => line.Id).ShouldBe(["taxes-and-contributions", "benefits", "sales-tax"]);
        var line = TaxesOf(comparison);
        line.Id.ShouldBe("taxes-and-contributions");
        line.Label.ShouldBe("Impôts et cotisations");
        line.Direction.ShouldBe(ComparisonNames.Paid);
        line.Ottawa.ShouldBe(ottawa.Amounts[TotalLine]);
        line.Gatineau.ShouldBe(gatineau.Amounts[TotalLine]);
        line.Gap.ShouldBe(gatineau.Amounts[TotalLine] - ottawa.Amounts[TotalLine]);
        line.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(ottawa.Amounts.Select(amount => (amount.Key, amount.Value)));
        line.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(gatineau.Amounts.Select(amount => (amount.Key, amount.Value)));
        comparison.CashFlows.ShouldBeEmpty();
        comparison.Adults.ShouldBe([new AdultDto(1, ottawa.EmploymentIncome, null)]);
        var ottawaRemaining = ottawa.EmploymentIncome - ottawa.Amounts[TotalLine] + ServedBenefitsTotal($"ottawa-single-{income}") - SalesTaxTotal($"ottawa-single-{income}");
        var gatineauRemaining = gatineau.EmploymentIncome - gatineau.Amounts[TotalLine] + ServedBenefitsTotal($"gatineau-single-{income}") - SalesTaxTotal($"gatineau-single-{income}");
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

        comparison.Adults.ShouldBe([new AdultDto(1, ottawa.EmploymentIncome, workplace)]);
        comparison.GrossIncome.ShouldBe(gatineau.EmploymentIncome);
        var line = TaxesOf(comparison);
        line.Ottawa.ShouldBe(ottawa.Amounts[TotalLine]);
        line.Gatineau.ShouldBe(gatineau.Amounts[TotalLine]);
        line.Gap.ShouldBe(gatineau.Amounts[TotalLine] - ottawa.Amounts[TotalLine]);
        line.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(ottawa.Amounts.Select(amount => (amount.Key, amount.Value)));
        line.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(gatineau.Amounts.Select(amount => (amount.Key, amount.Value)));
        WithoutBenefits(comparison.Assumptions).ShouldBeEmpty();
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

        var section = comparison.CashFlows.ShouldHaveSingleItem();
        section.Adult.ShouldBe(1);
        section.Side.ShouldBe(workplace == ComparisonNames.Ottawa ? ComparisonNames.Gatineau : ComparisonNames.Ottawa);
        section.Trace.Select(step => (step.LineId, step.Amount)).ShouldBe(cashFlow);
        section.Trace.ShouldAllBe(step => step.Form != null && step.FormLine != null && step.Label.Length > 0);
        // Every value of the cash flow is cross-checked, or reviewed for an interpretation 3, since 2026-12-09.
        section.Confidence.Level.ShouldBe(ReferenceNames.Official);
        section.Sources.ShouldNotBeEmpty();
        section.Notes.Select(note => note.Id).ShouldContain("cash-flow.first-year");
        section.Notes.Select(note => note.Id).ShouldContain("cash-flow.no-additional-withholding");
        var remaining = workplace == ComparisonNames.Ottawa ? comparison.Remaining.Gatineau : comparison.Remaining.Ottawa;
        remaining.ShouldBe(lines.EmploymentIncome - lines.Amounts[TotalLine] + ServedBenefitsTotal(commuter) - SalesTaxTotal(commuter));
    }

    [Fact]
    public async Task Serves_the_due_dates_of_the_instalments_and_of_the_quebec_balance_of_the_commuter()
    {
        await using var app = new AppFactory(database);
        var taxation = app.Services.GetRequiredService<TaxationReference>();

        var commuter = (await Get(app, "?year=2026&income=250000&workplace=ottawa")).CashFlows.ShouldHaveSingleItem();
        var reverse = (await Get(app, "?year=2026&income=250000&workplace=gatineau")).CashFlows.ShouldHaveSingleItem();

        commuter.InstalmentDueDates.ShouldBe([new DateOnly(2026, 3, 15), new DateOnly(2026, 6, 15), new DateOnly(2026, 9, 15), new DateOnly(2026, 12, 15)]);
        commuter.Sources.Select(source => source.Id).ShouldBe(SourceIds([.. taxation.QuebecCommuterCashFlowValues(2026)]));
        commuter.Notes.Select(note => note.Id).ShouldContain("cash-flow.quebec-tax-transfer");
        reverse.BalanceDueDate.ShouldBeNull();
        reverse.Sources.Select(source => source.Id).ShouldBe(SourceIds([.. taxation.OntarioCommuterCashFlowValues(2026)]));
        reverse.Notes.Select(note => note.Id).ShouldContain("cash-flow.interprovincial-indicator");
    }

    // The pairs of the README of the cases for a couple (task 2.7): each couple in face of itself on the other side, without a workplace,
    // and the couple whose adult 1 works in Ottawa and adult 2 in Gatineau, the query string of the site that keeps the household.
    public static TheoryData<string, string, string> CouplePairs() => new()
    {
        { "?year=2026&income=55000&secondIncome=55000", "ottawa-couple-55000-55000", "gatineau-couple-55000-55000" },
        { "?year=2026&income=85000&secondIncome=0", "ottawa-couple-85000-0", "gatineau-couple-85000-0" },
        { "?year=2026&income=125000&secondIncome=12000", "ottawa-couple-125000-12000", "gatineau-couple-125000-12000" },
        {
            "?year=2026&income=85000&workplace=ottawa&secondIncome=55000&secondWorkplace=gatineau",
            "ottawa-commuter-couple-85000-55000",
            "gatineau-commuter-couple-85000-55000"
        },
    };

    [Theory]
    [MemberData(nameof(CouplePairs))]
    public async Task Finds_each_pair_of_cases_of_a_couple_exact_to_the_cent_with_the_second_adult_in_the_query_string(
        string queryString, string ottawaCase, string gatineauCase)
    {
        var ottawa = Case(ottawaCase);
        var gatineau = Case(gatineauCase);
        await using var app = new AppFactory(database);

        var comparison = await Get(app, queryString);

        comparison.GrossIncome.ShouldBe(ottawa.EmploymentIncome + ottawa.SecondEmploymentIncome!.Value);
        comparison.Adults.Select(adult => (adult.Number, adult.EmploymentIncome)).ShouldBe(
            [(1, ottawa.EmploymentIncome), (2, ottawa.SecondEmploymentIncome!.Value)]);
        var line = TaxesOf(comparison);
        line.Ottawa.ShouldBe(ottawa.Amounts[TotalLine]);
        line.Gatineau.ShouldBe(gatineau.Amounts[TotalLine]);
        line.Gap.ShouldBe(gatineau.Amounts[TotalLine] - ottawa.Amounts[TotalLine]);
        line.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(ottawa.Amounts.Select(amount => (amount.Key, amount.Value)));
        line.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(gatineau.Amounts.Select(amount => (amount.Key, amount.Value)));
        comparison.Remaining.Ottawa.ShouldBe(comparison.GrossIncome - ottawa.Amounts[TotalLine] + ServedBenefitsTotal(ottawaCase) - SalesTaxTotal(ottawaCase));
        comparison.Assumptions.Select(assumption => assumption.Id).ShouldContain("couple.spouse-amount-and-transfer");
    }

    [Fact]
    public async Task Serves_the_cash_flow_of_each_adult_of_a_couple_who_works_across_the_river_exact_to_the_cent()
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, "?year=2026&income=85000&workplace=ottawa&secondIncome=55000&secondWorkplace=gatineau");

        comparison.Adults.ShouldBe([new AdultDto(1, 85000m, ComparisonNames.Ottawa), new AdultDto(2, 55000m, ComparisonNames.Gatineau)]);
        comparison.CashFlows.Select(cashFlow => (cashFlow.Adult, cashFlow.Side)).ShouldBe([(1, ComparisonNames.Gatineau), (2, ComparisonNames.Ottawa)]);
        comparison.CashFlows[0].Trace.Select(step => (step.LineId, step.Amount)).ShouldBe(CashFlowOf("gatineau-commuter-couple-85000-55000"));
        comparison.CashFlows[1].Trace.Select(step => (step.LineId, step.Amount)).ShouldBe(CashFlowOf("ottawa-commuter-couple-85000-55000"));
        comparison.CashFlows.ShouldAllBe(cashFlow => cashFlow.Confidence.Level == ReferenceNames.Official);
        WithoutBenefits(comparison.Assumptions).Select(assumption => assumption.Id).ShouldBe(["couple.spouse-amount-and-transfer"]);
    }

    [Fact]
    public async Task Says_for_a_couple_which_adult_each_side_assumes_an_employer_of_its_province_for()
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, "?year=2026&income=85000&secondIncome=55000&secondWorkplace=ottawa");

        WithoutBenefits(comparison.Assumptions).Select(assumption => assumption.Id).ShouldBe(["adult-1.workplace.employer-on-each-side", "couple.spouse-amount-and-transfer"]);
        comparison.CashFlows.ShouldHaveSingleItem().Adult.ShouldBe(2);
    }

    [Fact]
    public async Task Says_without_a_workplace_that_each_side_assumes_an_employer_of_its_province()
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, "?year=2026&income=85000");

        comparison.Adults.ShouldHaveSingleItem().Workplace.ShouldBeNull();
        var assumption = WithoutBenefits(comparison.Assumptions).ShouldHaveSingleItem();
        assumption.Id.ShouldBe("workplace.employer-on-each-side");
        assumption.Text.ShouldContain("nouvel arrivant qui n'a pas encore d'emploi");
    }

    [Fact]
    public async Task Gives_the_line_with_a_workplace_the_sources_of_the_values_that_each_side_reads_for_that_employer()
    {
        await using var app = new AppFactory(database);
        var taxation = app.Services.GetRequiredService<TaxationReference>();

        var commuter = TaxesOf(await Get(app, "?year=2026&income=85000&workplace=ottawa"));
        var reverse = TaxesOf(await Get(app, "?year=2026&income=85000&workplace=gatineau"));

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
        var line = TaxesOf(comparison);
        var federal = line.Trace.Ottawa.Single(step => step.LineId == "federal.net-tax");
        federal.Label.ShouldNotBeNullOrWhiteSpace();
        federal.Form.ShouldBe("t1");
        line.Trace.Gatineau.Select(step => step.LineId).ShouldContain("quebec.tax");
        var values = taxation.OntarioResidentValues(2026).Concat(taxation.QuebecResidentValues(2026)).ToArray();
        var cited = values
            .Select(value => value.Citation.Source)
            .DistinctBy(source => source.Id)
            .OrderBy(source => source.Id, StringComparer.Ordinal)
            .Select(source => (source.Id, source.Publisher, source.Title, source.Url.OriginalString, ReferenceNames.NameOf(source.Authority)));
        line.Sources.Select(source => (source.Id, source.Publisher, source.Title, source.Url, source.Authority)).ShouldBe(cited);
        line.Sources.ShouldNotBeEmpty();
        // Each source with the citations of it that the line reads, each once (task 4.6a).
        foreach (var source in line.Sources)
        {
            var expected = values
                .Select(value => value.Citation)
                .Where(citation => citation.Source.Id == source.Id)
                .Distinct()
                .OrderBy(citation => citation.Location, StringComparer.Ordinal)
                .ThenBy(citation => citation.RecordedOn)
                .ThenBy(citation => citation.Quote, StringComparer.Ordinal)
                .Select(citation => new LineCitationDto(
                    citation.Quote, citation.Location, citation.RecordedOn, (int)citation.Interpretation.Level,
                    ReferenceNames.NameOf(citation.Verification.Status), citation.ValidUntil, ReferenceNames.NameOf(citation.ConfidenceOn(Today))));
            source.Citations.ShouldBe(expected);
        }
        // Every value that a resident of each side reads is cross-checked, or reviewed for an interpretation 3, since 2026-12-09.
        line.Confidence.Level.ShouldBe(ReferenceNames.Official);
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
        comparison.ShouldNotBeNull().Lines.Select(line => line.Id).ShouldBe(["taxes-and-contributions", "benefits", "sales-tax"]);
    }

    [Fact]
    public async Task A_line_whose_values_are_all_cross_checked_is_official_and_one_value_that_is_not_makes_it_to_confirm()
    {
        await using var app = new AppFactory(database);

        var confirmed = await Get(app, "?year=2026&income=85000", Confirmed());
        var oneLeft = await Get(app, "?year=2026&income=85000", Confirmed(except: ("data/2026/quebec/income-tax.json", "$.livingAloneAmount.amount")));

        TaxesOf(confirmed).Confidence.Level.ShouldBe(ReferenceNames.Official);
        BenefitsOf(confirmed).Confidence.Level.ShouldBe(ReferenceNames.Official);
        TaxesOf(oneLeft).Confidence.Level.ShouldBe(ReferenceNames.ToConfirm);
        TaxesOf(oneLeft).Ottawa.ShouldBe(TaxesOf(confirmed).Ottawa);
        BenefitsOf(oneLeft).Confidence.Level.ShouldBe(ReferenceNames.Official);
    }

    // The basket is our construction (docs/methods/panier.md), cited under the estimate estimation-panier (D, task 4.0): every value of
    // every household reviewed, the line of the sales taxes is an estimate, never official, with or without children.
    [Theory]
    [InlineData("?year=2026&income=15000")]
    [InlineData("?year=2026&income=85000")]
    [InlineData("?year=2026&income=250000&secondIncome=125000")]
    [InlineData("?year=2026&income=55000&child=3,5&child=8")]
    [InlineData("?year=2026&income=85000&secondIncome=55000&child=1,5&child=10")]
    public async Task The_line_of_the_sales_taxes_whose_values_are_all_reviewed_is_an_estimate_never_official(string queryString)
    {
        await using var app = new AppFactory(database);

        var reviewed = await Get(app, queryString, Confirmed());

        var line = reviewed.Lines.Single(line => line.Id == "sales-tax");
        line.Confidence.Level.ShouldBe(ReferenceNames.Estimate);
        TaxesOf(reviewed).Confidence.Level.ShouldBe(ReferenceNames.Official);
        line.Sources.Where(source => source.Authority != "A").Select(source => source.Id).ShouldBe(["estimation-panier"]);
    }

    // The families of task 2.13: without a workplace, each side assumes an employer of its province, as each case of the pair does.
    public static TheoryData<string> Families() =>
        ["single-parent-55000", "family-subsidized-85000-55000", "family-unsubsidized-85000-55000", "family-school-age-125000-0"];

    [Theory]
    [MemberData(nameof(Families))]
    public async Task Finds_each_pair_of_cases_of_a_family_exact_to_the_cent_with_its_children_in_the_query_string(string family)
    {
        var ottawa = Case($"ottawa-{family}");
        var gatineau = Case($"gatineau-{family}");
        var children = ChildrenOf($"gatineau-{family}");
        await using var app = new AppFactory(database);

        var comparison = await Get(app, QueryOf(ottawa) + string.Concat(children.Select(child => $"&child={child.Query}")));

        comparison.Children.ShouldBe([.. children.Select((child, index) => child.Dto with { Number = index + 1 })]);
        var taxes = comparison.Lines.Single(line => line.Id == "taxes-and-contributions");
        taxes.Ottawa.ShouldBe(ottawa.Amounts[TotalLine]);
        taxes.Gatineau.ShouldBe(gatineau.Amounts[TotalLine]);
        taxes.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(TaxLinesOf(ottawa));
        taxes.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(TaxLinesOf(gatineau));

        var childcare = comparison.Lines.SingleOrDefault(line => line.Id == "childcare");
        if (!ottawa.Amounts.ContainsKey(ChildcareTotalLine))
        {
            childcare.ShouldBeNull();
            comparison.Lines.Select(line => line.Id).ShouldBe(["taxes-and-contributions", "benefits", "sales-tax"]);
            return;
        }

        childcare.ShouldNotBeNull();
        childcare.Label.ShouldBe("Garde des enfants");
        childcare.Ottawa.ShouldBe(ottawa.Amounts[ChildcareTotalLine]);
        childcare.Gatineau.ShouldBe(gatineau.Amounts[ChildcareTotalLine]);
        childcare.Gap.ShouldBe(gatineau.Amounts[ChildcareTotalLine] - ottawa.Amounts[ChildcareTotalLine]);
        childcare.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(ChildcareLinesOf(ottawa));
        childcare.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(ChildcareLinesOf(gatineau));
        comparison.Lines.Select(line => line.Id).ShouldBe(["taxes-and-contributions", "childcare", "benefits", "sales-tax"]);
        comparison.Remaining.Ottawa.ShouldBe(
            comparison.GrossIncome - ottawa.Amounts[TotalLine] - ottawa.Amounts[ChildcareTotalLine] + ServedBenefitsTotal($"ottawa-{family}") - SalesTaxTotal($"ottawa-{family}"));
        comparison.Remaining.Gatineau.ShouldBe(
            comparison.GrossIncome - gatineau.Amounts[TotalLine] - gatineau.Amounts[ChildcareTotalLine] + ServedBenefitsTotal($"gatineau-{family}") - SalesTaxTotal($"gatineau-{family}"));
        comparison.Assumptions.Select(assumption => assumption.Id).ShouldContain("childcare.days");
    }

    [Fact]
    public async Task Serves_no_child_and_no_line_of_childcare_without_a_child_in_the_query_string()
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, "?year=2026&income=85000&secondIncome=55000");

        comparison.Children.ShouldBeEmpty();
        comparison.Lines.Select(line => line.Id).ShouldBe(["taxes-and-contributions", "benefits", "sales-tax"]);
    }

    // Every pair of reference cases (task 2.15): the single persons without a workplace and with each workplace, the couples and the
    // families, the 36 cases, each with the query string of its household.
    public static TheoryData<string, string, string> AllPairs()
    {
        var pairs = new TheoryData<string, string, string>();
        foreach (var income in new[] { 30000, 55000, 85000, 125000, 250000 })
        {
            pairs.Add($"?year=2026&income={income}", $"ottawa-single-{income}", $"gatineau-single-{income}");
            pairs.Add($"?year=2026&income={income}&workplace=ottawa", $"ottawa-single-{income}", $"gatineau-commuter-{income}");
            pairs.Add($"?year=2026&income={income}&workplace=gatineau", $"ottawa-commuter-{income}", $"gatineau-single-{income}");
        }

        foreach (var pair in CouplePairs())
            pairs.Add(pair.Data.Item1, pair.Data.Item2, pair.Data.Item3);
        foreach (var family in Families())
        {
            var children = string.Concat(ChildrenOf($"gatineau-{family.Data}").Select(child => $"&child={child.Query}"));
            pairs.Add(QueryOf(Case($"ottawa-{family.Data}")) + children, $"ottawa-{family.Data}", $"gatineau-{family.Data}");
        }

        return pairs;
    }

    [Theory]
    [MemberData(nameof(AllPairs))]
    public async Task Serves_the_line_of_the_benefits_of_each_pair_of_cases_exact_to_the_cent_received_and_added_to_what_is_left(
        string queryString, string ottawaCase, string gatineauCase)
    {
        var ottawa = ServedBenefitsOf(ottawaCase);
        var gatineau = ServedBenefitsOf(gatineauCase);
        await using var app = new AppFactory(database);

        var comparison = await Get(app, queryString);

        var line = BenefitsOf(comparison);
        line.Label.ShouldBe("Allocations et crédits remboursables");
        line.Direction.ShouldBe(ComparisonNames.Received);
        line.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(ottawa);
        line.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(gatineau);
        line.Ottawa.ShouldBe(ServedBenefitsTotal(ottawaCase));
        line.Gatineau.ShouldBe(ServedBenefitsTotal(gatineauCase));
        line.Gap.ShouldBe(line.Gatineau - line.Ottawa);
        line.Sources.ShouldNotBeEmpty();
        // Every value of the benefits is cross-checked since 2026-12-09.
        line.Confidence.Level.ShouldBe(ReferenceNames.Official);
        comparison.Lines.Where(other => other.Id != "benefits").ShouldAllBe(other => other.Direction == ComparisonNames.Paid);
        var paid = comparison.Lines.Where(other => other.Direction == ComparisonNames.Paid).ToArray();
        comparison.Remaining.Ottawa.ShouldBe(comparison.GrossIncome - paid.Sum(other => other.Ottawa) + line.Ottawa);
        comparison.Remaining.Gatineau.ShouldBe(comparison.GrossIncome - paid.Sum(other => other.Gatineau) + line.Gatineau);
        comparison.Remaining.Gap.ShouldBe(comparison.Remaining.Gatineau - comparison.Remaining.Ottawa);
        comparison.Assumptions.Select(assumption => assumption.Id).ShouldContain("benefits.ontario-energy-property-rent");
    }

    [Theory]
    [MemberData(nameof(AllPairs))]
    public async Task Serves_the_line_of_the_sales_taxes_of_each_pair_of_cases_exact_to_the_cent_paid_last_on_the_same_basket(
        string queryString, string ottawaCase, string gatineauCase)
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, queryString);

        var line = comparison.Lines[^1];
        (line.Id, line.Label, line.Direction).ShouldBe(("sales-tax", "Taxes de vente", ComparisonNames.Paid));
        line.Trace.Ottawa.Select(step => (step.LineId, step.Amount)).ShouldBe(SalesTaxLinesOf(ottawaCase));
        line.Trace.Gatineau.Select(step => (step.LineId, step.Amount)).ShouldBe(SalesTaxLinesOf(gatineauCase));
        line.Trace.Ottawa.ShouldAllBe(step => step.Label.Length > 0);
        line.Ottawa.ShouldBe(SalesTaxTotal(ottawaCase));
        line.Gatineau.ShouldBe(SalesTaxTotal(gatineauCase));
        line.Gap.ShouldBe(line.Gatineau - line.Ottawa);
        // The basket is our estimate (D, task 4.0), with the rates and rules of each side (A).
        line.Sources.Where(source => source.Authority != "A").Select(source => (source.Id, source.Authority)).ShouldBe([("estimation-panier", "D")]);
        // Its values are cross-checked, or reviewed for the taxable food, since 2026-12-09: the basket makes it an estimate.
        line.Confidence.Level.ShouldBe(ReferenceNames.Estimate);
        comparison.Assumptions.Select(assumption => assumption.Id).ShouldContain("sales-tax.basket");
        comparison.Assumptions.Select(assumption => assumption.Id).ShouldContain("sales-tax.where-bought");
    }

    [Fact]
    public async Task Says_what_the_benefits_assume_and_what_the_children_add()
    {
        await using var app = new AppFactory(database);

        var single = await Get(app, "?year=2026&income=30000");
        var family = await Get(app, "?year=2026&income=55000&child=3,5&child=8");

        single.Assumptions.Select(assumption => assumption.Id).Where(id => id.StartsWith(BenefitsPrefix, StringComparison.Ordinal)).ShouldBe(
        [
            "benefits.payment-period", "benefits.ontario-energy-property-rent", "benefits.solidarity-housing", "benefits.gatineau-no-workers-benefit",
            "benefits.groceries-2027-supplement",
        ]);
        family.Assumptions.Select(assumption => assumption.Id).Where(id => id.StartsWith(BenefitsPrefix, StringComparison.Ordinal)).TakeLast(2)
            .ShouldBe(["benefits.child-ages", "benefits.family-allowance"]);
        family.Assumptions.Select(assumption => assumption.Id).TakeLast(4).ShouldBe(["sales-tax.basket", "sales-tax.exclusions", "sales-tax.where-bought", "sales-tax.children"]);
        family.Assumptions.Single(assumption => assumption.Id == "benefits.payment-period").Text.ShouldContain("juillet 2026 à juin 2027");
    }

    [Theory]
    [InlineData("?year=2026&income=55000&child=18", "child[0]")]
    [InlineData("?year=2026&income=55000&child=3,5&child=6,5", "child[1]")]
    [InlineData("?year=2026&income=55000&child=3,0", "child[0]")]
    [InlineData("?year=2026&income=55000&child=3,5,0", "child[0]")]
    [InlineData("?year=2026&income=55000&child=abc", "child[0]")]
    [InlineData("?year=2026&income=55000&child=1&child=2&child=3&child=4&child=5&child=6&child=7&child=8&child=9&child=10&child=11", "child")]
    public async Task Rejects_a_child_at_fault_with_a_validation_problem_that_names_it(string queryString, string field)
    {
        await using var app = new AppFactory(database);

        var problem = await Rejected(app, queryString);

        problem.Errors.Keys.ShouldBe([field]);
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
    [InlineData("?year=2026&income=85000&secondWorkplace=gatineau", "secondWorkplace")]
    [InlineData("?year=2026&income=85000&secondIncome=-0.01", "secondIncome")]
    [InlineData("?year=2026&income=85000&secondIncome=1000000.01", "secondIncome")]
    [InlineData("?year=2026&income=85000&secondIncome=55000.005", "secondIncome")]
    [InlineData("?year=2026&income=85000&secondIncome=55000&secondWorkplace=remote", "secondWorkplace")]
    [InlineData("?year=2026&secondIncome=55000", "income")]
    public async Task Rejects_each_invalid_filter_with_a_validation_problem_that_names_it(string queryString, string field)
    {
        await using var app = new AppFactory(database);

        var problem = await Rejected(app, queryString);

        problem.Errors.Keys.ShouldBe([field]);
    }

    // A filter that does not read as its type is answered under its field, as the validator names it, so that the site shows it next
    // to that field (task 4.6a).
    [Theory]
    [InlineData("?year=abc&income=85000", "year", "« abc » n'est pas un nombre entier.")]
    [InlineData("?year=2026&income=abc", "income", "« abc » n'est pas un montant : écrivez des chiffres, avec un point avant les cents, comme 55000 ou 55000.50.")]
    [InlineData("?year=2026&income=85000&secondIncome=abc", "secondIncome", "« abc » n'est pas un montant : écrivez des chiffres, avec un point avant les cents, comme 55000 ou 55000.50.")]
    [InlineData("?year=2026&income=85000&bedrooms=studio&heatingIncluded=oui", "heatingIncluded", "« oui » n'est ni true ni false.")]
    [InlineData("?year=2026&income=85000&workplace=ottawa&transitTeleworkDays=1.5", "transitTeleworkDays", "« 1.5 » n'est pas un nombre entier.")]
    [InlineData("?year=2026&income=85000&secondIncome=", "secondIncome", "Ce champ est vide : écrivez un montant en chiffres, comme 55000 ou 55000.50.")]
    public async Task Rejects_a_filter_that_is_not_a_number_when_it_binds_the_request_under_its_field(string queryString, string field, string message)
    {
        await using var app = new AppFactory(database);

        var problem = await Rejected(app, queryString);

        problem.Errors.Keys.ShouldBe([field]);
        problem.Errors[field].ShouldBe([message]);
    }

    // The messages of the validator are in French, for the person who fills the form of the site (task 4.6a).
    [Fact]
    public async Task Writes_each_validation_message_in_french_under_its_field()
    {
        await using var app = new AppFactory(database);

        var problem = await Rejected(app, "?year=2026&income=1000000.01&child=2,5,0&car=150000&bedrooms=studio&ottawaNeighbourhood=barrhaven");

        problem.Errors["income"].ShouldBe(["Le revenu d'emploi brut doit être un montant de 0 à 1\u00a0000\u00a0000 $ par an."]);
        problem.Errors["child[0]"].ShouldBe(["Le tarif journalier d'une place s'écrit en dollars et en cents, plus de 0 $ et au plus 1\u00a0000 $."]);
        problem.Errors["car[0]"].ShouldBe(["Le kilométrage annuel d'une auto est un nombre entier de kilomètres, de 1 à 100\u00a0000 km."]);
        problem.Errors["ottawaNeighbourhood"].ShouldBe(
            ["La SCHL ne publie aucun loyer de studio pour Barrhaven/Nepean (zones rurales), seulement de trois chambres ou plus : choisissez un autre quartier, ou la moyenne de la ville."]);
    }

    // Each assumption about the household names the lines it concerns, each a line of the response, and each note of a cash flow none
    // (task 4.6a): the site shows an assumption in the detail of each of its lines.
    [Theory]
    [InlineData("?year=2026&income=85000")]
    [InlineData("?year=2026&income=85000&secondIncome=55000&child=1,5&child=3,5,54&bedrooms=three-bedrooms-or-more&heatingIncluded=false&car=15000&car=8000")]
    [InlineData("?year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&heatingIncluded=true&transitTeleworkDays=2")]
    [InlineData("?year=2026&income=55000&child=3,5")]
    public async Task Names_under_each_assumption_the_lines_it_concerns_and_under_no_note_of_the_cash_flow(string queryString)
    {
        await using var app = new AppFactory(database);

        var comparison = await Get(app, queryString);

        var lines = comparison.Lines.Select(line => line.Id).ToArray();
        comparison.Assumptions.ShouldNotBeEmpty();
        comparison.Assumptions.ShouldAllBe(assumption => assumption.Lines != null && assumption.Lines.Count > 0 && assumption.Lines.All(line => lines.Contains(line)));
        comparison.Assumptions.Single(assumption => assumption.Id == "sales-tax.basket").Lines.ShouldBe(["sales-tax"]);
        comparison.CashFlows.SelectMany(cashFlow => cashFlow.Notes).ShouldAllBe(note => note.Lines == null);
    }

    // Each source of a line lists the citations of it that the line reads (task 4.6a): the line shows the weakest of their levels and the
    // oldest of their days, a citation only captured stays to confirm, and with every value cross-checked, each citation says so (a
    // current price past its last day, such as a rent on the day of these tests, stays to confirm).
    [Fact]
    public async Task Lists_under_each_source_of_a_line_the_citations_it_reads_with_their_day_and_their_grid()
    {
        await using var app = new AppFactory(database);
        var queryString = "?year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&heatingIncluded=true&transitTeleworkDays=2&car=15000";

        var captured = await Get(app, queryString);
        var confirmed = await Get(app, queryString, Confirmed());

        foreach (var line in captured.Lines)
        {
            var citations = line.Sources.SelectMany(source => source.Citations).ToArray();
            line.Sources.ShouldAllBe(source => source.Citations.Count > 0);
            citations.ShouldAllBe(citation => citation.Verification != "captured" || citation.Confidence == ReferenceNames.ToConfirm);
            citations.ShouldAllBe(citation => citation.Interpretation >= 1 && citation.Interpretation <= 3 && citation.Quote.Length > 0 && citation.Location.Length > 0);
            line.Confidence.OldestRecordedOn.ShouldBe(citations.Min(citation => citation.RecordedOn));
        }

        foreach (var line in confirmed.Lines)
        {
            var levels = line.Sources.SelectMany(source => source.Citations).Select(citation => citation.Confidence).Distinct().ToArray();
            line.Confidence.Level.ShouldBe(
                levels.Contains(ReferenceNames.ToConfirm) ? ReferenceNames.ToConfirm : levels.Contains(ReferenceNames.Estimate) ? ReferenceNames.Estimate : ReferenceNames.Official);
            line.Sources.SelectMany(source => source.Citations).ShouldAllBe(citation => citation.Verification != "captured");
        }

        captured.CashFlows.ShouldHaveSingleItem().Sources.ShouldAllBe(source => source.Citations.Count > 0);
        captured.Lines.Single(line => line.Id == "rent").Sources.SelectMany(source => source.Citations).ShouldContain(citation => citation.ValidUntil != null);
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

    // The test marks the citation at except as captured and confirms all other citations in memory.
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
                    if (except == (file, path))
                    {
                        citation["verification"] = new JsonObject
                        {
                            ["status"] = "captured",
                            ["by"] = "agent",
                            ["on"] = citation["recordedOn"]!.GetValue<string>(),
                        };
                    }
                    else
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

    private static LineItemDto TaxesOf(ComparisonDto comparison) => comparison.Lines.Single(line => line.Id == "taxes-and-contributions");

    private static LineItemDto BenefitsOf(ComparisonDto comparison) => comparison.Lines.Single(line => line.Id == "benefits");

    // The assumptions of a response but those of its benefits, which Says_what_the_benefits_assume_and_what_the_children_add checks, and
    // those of its sales taxes, which Serves_the_line_of_the_sales_taxes... checks.
    private static AssumptionDto[] WithoutBenefits(IEnumerable<AssumptionDto> assumptions) =>
    [
        .. assumptions.Where(assumption =>
            !assumption.Id.StartsWith(BenefitsPrefix, StringComparison.Ordinal) && !assumption.Id.StartsWith(SalesTaxPrefix, StringComparison.Ordinal)),
    ];

    // The lines sales-tax.* of a case, in the order of the file, and their total (task 3.9).
    private static (string LineId, decimal Amount)[] SalesTaxLinesOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("lines").EnumerateArray()
                .Select(line => (LineId: line.GetProperty("id").GetString()!, Amount: line.GetProperty("amount").GetDecimal()))
                .Where(line => line.LineId.StartsWith(SalesTaxPrefix, StringComparison.Ordinal)),
        ];
    }

    private static decimal SalesTaxTotal(string id) => SalesTaxLinesOf(id).Single(line => line.LineId == SalesTaxTotalLine).Amount;

    // The lines benefits.* of a case as the API serves them, in the order of the file: without the Ontario energy and property tax
    // credit, and its total without that credit.
    private static (string LineId, decimal Amount)[] ServedBenefitsOf(string id)
    {
        var lines = BenefitsLinesOf(id);
        var credit = lines.Where(line => line.LineId == EnergyPropertyCreditLine).Sum(line => line.Amount);
        return
        [
            .. lines
                .Where(line => !line.LineId.StartsWith(EnergyPropertyPrefix, StringComparison.Ordinal))
                .Select(line => line.LineId == BenefitsTotalLine ? (line.LineId, line.Amount - credit) : line),
        ];
    }

    private static decimal ServedBenefitsTotal(string id) => ServedBenefitsOf(id).Single(line => line.LineId == BenefitsTotalLine).Amount;

    private static (string LineId, decimal Amount)[] BenefitsLinesOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("lines").EnumerateArray()
                .Select(line => (LineId: line.GetProperty("id").GetString()!, Amount: line.GetProperty("amount").GetDecimal()))
                .Where(line => line.LineId.StartsWith(BenefitsPrefix, StringComparison.Ordinal)),
        ];
    }

    private static string[] SourceIds(Domain.Sources.CitedValue[] values) =>
        [.. values.Select(value => value.Citation.Source.Id).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    // The employment income of the adult of a reference case, and of its second adult for a couple (null otherwise), and the amount of
    // each of its annual lines, in the order of the file, without the lines of the cash flow of a commuter (withholding.*, settlement.*,
    // instalments.*, under the prefix of its adult in a couple), which CashFlowOf reads, and without its benefits (benefits.*), which
    // BenefitsLinesOf reads, nor its sales taxes (sales-tax.*), which SalesTaxLinesOf reads.
    private static (decimal EmploymentIncome, decimal? SecondEmploymentIncome, IReadOnlyDictionary<string, decimal> Amounts) Case(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        var root = json.RootElement;
        var incomes = root.GetProperty("household").GetProperty("adults").EnumerateArray()
            .Select(adult => adult.GetProperty("employmentIncome").GetDecimal())
            .ToArray();
        var amounts = new OrderedDictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in root.GetProperty("lines").EnumerateArray())
        {
            var lineId = line.GetProperty("id").GetString()!;
            if (!IsCashFlowLine(lineId) && !lineId.StartsWith(BenefitsPrefix, StringComparison.Ordinal) && !lineId.StartsWith(SalesTaxPrefix, StringComparison.Ordinal))
                amounts.Add(lineId, line.GetProperty("amount").GetDecimal());
        }
        return (incomes[0], incomes.Length > 1 ? incomes[1] : null, amounts);
    }

    // The query string of the adults of a case: their incomes, without a workplace.
    private static string QueryOf((decimal EmploymentIncome, decimal? SecondEmploymentIncome, IReadOnlyDictionary<string, decimal> Amounts) reference) =>
        FormattableString.Invariant($"?year=2026&income={reference.EmploymentIncome}")
        + (reference.SecondEmploymentIncome is { } second ? FormattableString.Invariant($"&secondIncome={second}") : "");

    private static (string LineId, decimal Amount)[] TaxLinesOf((decimal, decimal?, IReadOnlyDictionary<string, decimal> Amounts) reference) =>
        [.. reference.Amounts.Where(amount => !amount.Key.StartsWith(ChildcarePrefix, StringComparison.Ordinal)).Select(amount => (amount.Key, amount.Value))];

    private static (string LineId, decimal Amount)[] ChildcareLinesOf((decimal, decimal?, IReadOnlyDictionary<string, decimal> Amounts) reference) =>
        [.. reference.Amounts.Where(amount => amount.Key.StartsWith(ChildcarePrefix, StringComparison.Ordinal)).Select(amount => (amount.Key, amount.Value))];

    // The children of a case, each as the query string gives it (age[,days[,daily rate]]) and as the response serves it.
    private static (string Query, ChildDto Dto)[] ChildrenOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("household").GetProperty("children").EnumerateArray().Select(child =>
            {
                var age = child.GetProperty("age").GetInt32();
                if (!child.TryGetProperty("childcare", out var childcare))
                    return (FormattableString.Invariant($"{age}"), new ChildDto(0, age, null));
                var days = childcare.GetProperty("daysPerWeek").GetInt32();
                decimal? rate = childcare.TryGetProperty("dailyRate", out var value) ? value.GetDecimal() : null;
                var query = FormattableString.Invariant($"{age},{days}") + (rate is { } daily ? FormattableString.Invariant($",{daily}") : "");
                return (query, new ChildDto(0, age, new ChildcareDto(days, rate is null, rate)));
            }),
        ];
    }

    private static bool IsCashFlowLine(string lineId)
    {
        var id = lineId.StartsWith("adult-", StringComparison.Ordinal) ? lineId[(lineId.IndexOf('.', StringComparison.Ordinal) + 1)..] : lineId;
        return CashFlowPrefixes.Any(prefix => id.StartsWith(prefix, StringComparison.Ordinal));
    }

    // The lines of the cash flow of a commuter case, in the order of the file.
    private static (string LineId, decimal Amount)[] CashFlowOf(string id)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "data", "reference-cases", "2026", $"{id}.json")));
        return
        [
            .. json.RootElement.GetProperty("lines").EnumerateArray()
                .Select(line => (LineId: line.GetProperty("id").GetString()!, Amount: line.GetProperty("amount").GetDecimal()))
                .Where(line => IsCashFlowLine(line.LineId)),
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
