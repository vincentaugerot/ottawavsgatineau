using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Tests.Domain.Sources;
using OttawaVsGatineau.Tests.Features.Housing;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The household budgets built from the real data of data/2026/ as the web project embeds them: each pair of reference cases of a
// single person, in Ottawa and in Gatineau, compared exact to the cent, line by line (docs/architecture.md, D5), without a workplace
// as in phase 1 and with each workplace as the README of the cases pairs them (task 2.4), with the cash flow of the commuter case
// when the adult works on the other side (task 2.5). The line of the benefits, which every comparison has since task 2.15, is compared
// by BenefitsCasesTests. The expected amounts are read from the cases, never written here.
public sealed class ComparisonReferenceTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Taxation = TaxationReference.From(Catalog);

    private static readonly ComparisonReference Reference = ComparisonReference.From(Taxation, ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), Catalog.Edition);

    [Fact]
    public void Covers_the_years_whose_seven_files_of_the_taxes_and_contributions_exist()
    {
        Reference.Years.ShouldBe([2026]);
        Reference.Budget(2026).Year.ShouldBe(2026);
        Reference.Budget(2026).Edition.ShouldBe(Catalog.Edition);
    }

    [Fact]
    public void Has_no_budget_for_a_year_it_does_not_cover()
    {
        Should.Throw<KeyNotFoundException>(() => Reference.Budget(2025)).Message.ShouldContain("2025");
    }

    [Fact]
    public void Covers_no_year_whose_reference_data_miss_a_file_of_its_lines()
    {
        var catalog = TaxationFiles.Catalog(
            (TaxationFiles.PayrollFile, TaxationFiles.Payroll()),
            (TaxationFiles.QuebecPayrollFile, TaxationFiles.QuebecPayroll()),
            (TaxationFiles.IncomeTaxFile, TaxationFiles.IncomeTax()),
            (TaxationFiles.OntarioIncomeTaxFile, TaxationFiles.OntarioIncomeTax()));

        ComparisonReference.From(TaxationReference.From(catalog), ChildcareReference.From(catalog), BenefitsReference.From(catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), catalog.Edition).Years.ShouldBeEmpty();

        var all = TaxationFiles.AllFiles();
        ComparisonReference.From(TaxationReference.From(all), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), all.Edition).Years.ShouldBe([2026]);

        // Without the withholding files of its cash flow, a year has no budget either: a comparison with a workplace needs them.
        var withoutWithholding = TaxationFiles.Catalog(
            (TaxationFiles.PayrollFile, TaxationFiles.Payroll()),
            (TaxationFiles.QuebecPayrollFile, TaxationFiles.QuebecPayroll()),
            (TaxationFiles.IncomeTaxFile, TaxationFiles.IncomeTax()),
            (TaxationFiles.OntarioIncomeTaxFile, TaxationFiles.OntarioIncomeTax()),
            (TaxationFiles.QuebecIncomeTaxFile, TaxationFiles.QuebecIncomeTax()),
            (TaxationFiles.FederalSettlementFile, TaxationFiles.FederalSettlement()),
            (TaxationFiles.QuebecSettlementFile, TaxationFiles.QuebecSettlement()));
        ComparisonReference.From(TaxationReference.From(withoutWithholding), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), withoutWithholding.Edition).Years.ShouldBeEmpty();
    }

    // Without one of the eight files of the transportation, a year has no budget either: a comparison with a car or public transit
    // needs them.
    [Theory]
    [InlineData("data/2026/quebec/vehicle.json")]
    [InlineData("data/2026/ottawa/transit.json")]
    public void Covers_no_year_whose_reference_data_miss_a_file_of_the_transportation(string file)
    {
        var without = HousingData.Without(file);

        ComparisonReference.From(Taxation, ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(without), Catalog.Edition)
            .Years.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(30000)]
    [InlineData(55000)]
    [InlineData(85000)]
    [InlineData(125000)]
    [InlineData(250000)]
    public void Compares_the_reference_cases_of_the_income_exact_to_the_cent_line_by_line(int income)
    {
        var ottawa = ReferenceCase.Read($"ottawa-single-{income}", "cpp.", "ei.", "federal.", "ontario.", "total.");
        var gatineau = ReferenceCase.Read($"gatineau-single-{income}", "qpp.", "ei.", "qpip.", "federal.", "quebec.", "total.");

        var result = Reference.Budget(2026).Compare(new Household(2026, ottawa.EmploymentIncome), SourcesSamples.Today);

        gatineau.EmploymentIncome.ShouldBe(ottawa.EmploymentIncome);
        result.Lines.Select(line => line.Id).ShouldBe([LineItem.TaxesAndContributions, LineItem.Benefits, LineItem.SalesTax]);
        var line = TaxesOf(result);
        ottawa.ShouldMatch(line.OttawaTrace);
        gatineau.ShouldMatch(line.GatineauTrace);
        line.Ottawa.ShouldBe(Total(ottawa));
        line.Gatineau.ShouldBe(Total(gatineau));
        line.Gap.ShouldBe(Total(gatineau) - Total(ottawa));
        result.OttawaRemaining.ShouldBe(ottawa.EmploymentIncome - Total(ottawa) + BenefitsOf(result).Ottawa - SalesTaxOf($"ottawa-single-{income}"));
        result.GatineauRemaining.ShouldBe(gatineau.EmploymentIncome - Total(gatineau) + BenefitsOf(result).Gatineau - SalesTaxOf($"gatineau-single-{income}"));
        WithoutBenefits(result.Assumptions).ShouldBe([Assumption.EmployerOnEachSide]);
    }

    // The pairs of the README of the cases (task 2.3): an employer in Ottawa puts the commuter of Gatineau in face of the employee of
    // Ottawa, an employer in Gatineau the reverse case in face of the employee of Gatineau.
    public static TheoryData<Workplace, string, string> WorkplacePairs()
    {
        var pairs = new TheoryData<Workplace, string, string>();
        foreach (var income in new[] { 30000, 55000, 85000, 125000, 250000 })
        {
            pairs.Add(Workplace.Ottawa, $"ottawa-single-{income}", $"gatineau-commuter-{income}");
            pairs.Add(Workplace.Gatineau, $"ottawa-commuter-{income}", $"gatineau-single-{income}");
        }

        return pairs;
    }

    [Theory]
    [MemberData(nameof(WorkplacePairs))]
    public void Compares_with_a_workplace_the_pair_of_cases_of_the_README_exact_to_the_cent_line_by_line(Workplace workplace, string ottawaCase, string gatineauCase)
    {
        var ottawa = ReferenceCase.Read(ottawaCase, "cpp.", "qpp.", "ei.", "qpip.", "federal.", "ontario.", "total.");
        var gatineau = ReferenceCase.Read(gatineauCase, "cpp.", "qpp.", "ei.", "qpip.", "federal.", "quebec.", "total.");

        var result = Reference.Budget(2026).Compare(new Household(2026, ottawa.EmploymentIncome, workplace), SourcesSamples.Today);

        gatineau.EmploymentIncome.ShouldBe(ottawa.EmploymentIncome);
        var line = TaxesOf(result);
        ottawa.ShouldMatch(line.OttawaTrace);
        gatineau.ShouldMatch(line.GatineauTrace);
        line.Ottawa.ShouldBe(Total(ottawa));
        line.Gatineau.ShouldBe(Total(gatineau));
        WithoutBenefits(result.Assumptions).ShouldBeEmpty();
    }

    // The cash flow of the adult who works on the other side, read from its commuter case (task 2.5): that of gatineau-commuter-<income>
    // with workplace=ottawa, of ottawa-commuter-<income> with workplace=gatineau.
    [Theory]
    [MemberData(nameof(WorkplacePairs))]
    public void Adds_with_a_workplace_the_cash_flow_of_the_commuter_case_exact_to_the_cent_without_changing_what_is_left(Workplace workplace, string ottawaCase, string gatineauCase)
    {
        var commuterCase = workplace == Workplace.Ottawa ? gatineauCase : ottawaCase;
        var cashFlow = ReferenceCase.Read(commuterCase, ReferenceCase.CashFlowPrefixes);
        var budget = Reference.Budget(2026);

        var result = budget.Compare(new Household(2026, cashFlow.EmploymentIncome, workplace), SourcesSamples.Today);

        var section = result.CashFlows.ShouldHaveSingleItem();
        section.Adult.ShouldBe(1);
        cashFlow.ShouldMatch(section.Trace);
        section.Residence.ShouldBe(workplace == Workplace.Ottawa ? Province.Quebec : Province.Ontario);
        section.Confidence.ShouldBe(new LineConfidence(
            workplace == Workplace.Ottawa ? Taxation.QuebecCommuterCashFlowValues(2026) : Taxation.OntarioCommuterCashFlowValues(2026),
            SourcesSamples.Today));
        // Every value of the cash flow is cross-checked, or reviewed for an interpretation 3, since 2026-12-09.
        section.Confidence.Level.ShouldBe(ConfidenceLevel.Official);
        result.GatineauRemaining.ShouldBe(cashFlow.EmploymentIncome - TaxesOf(result).Gatineau + BenefitsOf(result).Gatineau - SalesTaxOf(gatineauCase));
        result.OttawaRemaining.ShouldBe(cashFlow.EmploymentIncome - TaxesOf(result).Ottawa + BenefitsOf(result).Ottawa - SalesTaxOf(ottawaCase));
    }

    [Theory]
    [InlineData(30000)]
    [InlineData(85000)]
    [InlineData(250000)]
    public void Has_no_cash_flow_without_a_workplace_as_in_phase_1(int income)
    {
        Reference.Budget(2026).Compare(new Household(2026, new Money(income)), SourcesSamples.Today).CashFlows.ShouldBeEmpty();
    }

    [Fact]
    public void Gives_the_line_with_a_workplace_the_confidence_of_the_values_that_each_side_reads_for_that_employer()
    {
        var budget = Reference.Budget(2026);
        var income = new Money(85000m);

        TaxesOf(budget.Compare(new Household(2026, income, Workplace.Ottawa), SourcesSamples.Today)).Confidence
            .ShouldBe(new LineConfidence([.. Taxation.OntarioResidentValues(2026), .. Taxation.QuebecCommuterValues(2026)], SourcesSamples.Today));
        TaxesOf(budget.Compare(new Household(2026, income, Workplace.Gatineau), SourcesSamples.Today)).Confidence
            .ShouldBe(new LineConfidence([.. Taxation.OntarioCommuterValues(2026), .. Taxation.QuebecResidentValues(2026)], SourcesSamples.Today));
    }

    [Fact]
    public void Gives_the_line_the_confidence_of_every_value_the_taxes_and_contributions_read_on_either_side()
    {
        var line = TaxesOf(Reference.Budget(2026).Compare(new Household(2026, new Money(85000m)), SourcesSamples.Today));

        line.Confidence.ShouldBe(new LineConfidence([.. Taxation.OntarioResidentValues(2026), .. Taxation.QuebecResidentValues(2026)], SourcesSamples.Today));
        // Every value that a resident of each side reads is cross-checked, or reviewed for an interpretation 3, since 2026-12-09.
        line.Confidence.Level.ShouldBe(ConfidenceLevel.Official);
    }

    private static LineItem TaxesOf(ComparisonResult result) => result.Lines.Single(line => line.Id == LineItem.TaxesAndContributions);

    // The sales taxes of the case, on the side of the case (task 3.9).
    private static Money SalesTaxOf(string caseId) => new(ReferenceCase.Read(caseId, OttawaSalesTax.TotalLine).Lines.Single().Amount);

    private static LineItem BenefitsOf(ComparisonResult result) => result.Lines.Single(line => line.Id == LineItem.Benefits);

    // The assumptions of a result but those of its benefits and of its sales taxes, which BenefitsCasesTests and SalesTaxCasesTests check.
    private static Assumption[] WithoutBenefits(IEnumerable<Assumption> assumptions) =>
    [
        .. assumptions.Where(assumption =>
            !assumption.Id.StartsWith(ReferenceCase.BenefitsPrefix, StringComparison.Ordinal) && !assumption.Id.StartsWith(ReferenceCase.SalesTaxPrefix, StringComparison.Ordinal)),
    ];

    private static Money Total(ReferenceCase reference) =>
        new(reference.Lines.Single(line => line.Id == OntarioTaxesAndContributions.TaxesAndContributionsLine).Amount);
}
