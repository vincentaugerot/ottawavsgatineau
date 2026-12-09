using System.Globalization;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Childcare;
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
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The line "Allocations et crédits remboursables" of the 36 reference cases (docs/architecture.md, D5; tasks 2.12, 2.13 and 2.15),
// compared by the household budget of 2026 built from the real data of data/2026/ as the web project embeds them, each household with
// the rent of its case: every line benefits.* exact to the cent on the side of the case, with the label of the README; what is left, the
// employment income less the lines paid plus the line received; and every oracle reading of a benefit within one dollar, with the
// explanations of tasks 2.12 and 2.13 for the gaps above it. The expected amounts are read from the cases, never written here.
public sealed partial class BenefitsCasesTests
{
    private const string BenefitsCalculator = "cra-calculateur-prestations-enfants-familles";

    private const string DisposableIncomeCalculator = "finances-quebec-calculateur-revenu-disponible";

    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly BenefitsReference Benefits = BenefitsReference.From(Catalog);

    private static readonly HouseholdBudget Budget =
        ComparisonReference.From(TaxationReference.From(Catalog), ChildcareReference.From(Catalog), Benefits, HousingReference.From(Catalog), TransportationReference.From(Catalog), Catalog.Edition).Budget(2026);

    public static TheoryData<string> Cases()
    {
        var cases = new TheoryData<string>();
        foreach (var group in new[]
                 {
                     ReferenceCase.Ottawa(), ReferenceCase.Gatineau(), ReferenceCase.GatineauCommuter(), ReferenceCase.OttawaCommuter(),
                     ReferenceCase.Couples(), ReferenceCase.Families(),
                 })
        {
            foreach (var row in group)
                cases.Add(row.Data);
        }

        return cases;
    }

    [Fact]
    public void Covers_the_36_cases()
    {
        Cases().Count.ShouldBe(36);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_line_of_the_benefits_is_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, ReferenceCase.BenefitsPrefix);

        reference.Lines.ShouldNotBeEmpty(caseId);
        reference.ShouldMatch(Side(Compare(caseId), caseId));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_line_of_the_benefits_is_received_and_its_gap_is_Gatineau_less_Ottawa(string caseId)
    {
        var line = BenefitsOf(Compare(caseId));

        line.Label.ShouldBe(HouseholdBudget.BenefitsLabel);
        line.Direction.ShouldBe(LineDirection.Received);
        line.Gap.ShouldBe(line.Gatineau - line.Ottawa);
        (IsOttawa(caseId) ? line.Ottawa : line.Gatineau).ShouldBe(new Money(ReferenceCase.Read(caseId, OttawaBenefits.TotalLine).Lines.Single().Amount));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void What_is_left_is_the_employment_income_less_the_lines_paid_plus_the_line_received(string caseId)
    {
        var result = Compare(caseId);
        var paid = ReferenceCase.Read(caseId, "total.taxes-and-contributions", "childcare.total", OttawaSalesTax.TotalLine).Lines.Sum(line => line.Amount);
        var received = ReferenceCase.Read(caseId, OttawaBenefits.TotalLine).Lines.Single().Amount;

        (IsOttawa(caseId) ? result.OttawaRemaining : result.GatineauRemaining).ShouldBe(new Money(result.GrossIncome.Amount - paid + received), caseId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Each_step_has_the_label_of_its_line_in_the_README_of_the_cases(string caseId)
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in Side(Compare(caseId), caseId).Steps)
            step.Label.ShouldBe(labels[step.LineId].Split(" (familles", 2)[0], step.LineId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_oracle_reading_of_a_benefit_is_within_one_dollar_as_tasks_2_12_and_2_13_explain_its_gaps(string caseId)
    {
        var reference = ReferenceCase.Read(caseId);
        var result = Compare(caseId);
        var trace = result.Lines
            .Select(line => IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace)
            .Concat(result.CashFlows.Where(cashFlow => cashFlow.Residence == (IsOttawa(caseId) ? Province.Ontario : Province.Quebec)).Select(cashFlow => cashFlow.Trace))
            .Aggregate(ComputationTrace.Empty, (all, next) => all.Then(next));

        reference.OracleLines.Where(line => line.ReadsTheBenefits).ShouldNotBeEmpty(caseId);
        foreach (var line in reference.OracleLines.Where(line => line.ReadsTheBenefits))
        {
            var where = $"{caseId}: {line.Source}: {line.Label}";
            var computed = line.In(trace);
            computed.ShouldBe(new Money(line.Expected), where);
            if (Math.Abs(line.Amount - computed.Amount) <= 1m)
                continue;

            line.Explanation.ShouldNotBeNull($"{where}: a gap above one dollar without explanation.");
            ShouldBeExplained(line, computed, trace, where);
        }
    }

    [Fact]
    public void Gives_the_line_the_confidence_of_the_values_that_each_side_reads_for_the_household()
    {
        var single = BenefitsOf(Compare("ottawa-single-30000"));
        var parent = BenefitsOf(Compare("ottawa-single-parent-55000"));

        single.Confidence.ShouldBe(new LineConfidence(
            [.. Benefits.OttawaValues(2026), .. Benefits.OttawaRentValues(2026), .. Benefits.GatineauValues(2026)], SourcesSamples.Today));
        parent.Confidence.ShouldBe(new LineConfidence(
            [
                .. Benefits.OttawaValues(2026), .. Benefits.OttawaChildrenValues(2026), .. Benefits.OttawaRentValues(2026),
                .. Benefits.GatineauValues(2026), .. Benefits.GatineauChildrenValues(2026),
            ],
            SourcesSamples.Today));
        // Every value of the benefits is cross-checked since 2026-12-09.
        parent.Confidence.Level.ShouldBe(ConfidenceLevel.Official);
    }

    [Theory]
    [InlineData("ottawa-single-30000")]
    [InlineData("ottawa-single-parent-55000")]
    [InlineData("ottawa-couple-55000-55000")]
    public void Without_a_rent_Ottawa_has_no_energy_and_property_tax_credit_and_says_so(string caseId)
    {
        var withRent = BenefitsOf(Compare(caseId));
        var withoutRent = Budget.Compare(HouseholdOf(caseId, annualRent: null), SourcesSamples.Today);

        var line = BenefitsOf(withoutRent);
        var credit = withRent.OttawaTrace.Step(OntarioEnergyAndPropertyTaxCreditAmount.CreditLine).Amount;
        line.OttawaTrace.Steps.ShouldNotContain(step => step.LineId.StartsWith("benefits.ontario-energy-property.", StringComparison.Ordinal));
        line.Ottawa.ShouldBe(withRent.Ottawa - credit);
        line.Gatineau.ShouldBe(withRent.Gatineau);
        line.Confidence.Sources.Count.ShouldBeLessThan(withRent.Confidence.Sources.Count);
        withoutRent.Assumptions.Select(assumption => assumption.Id).ShouldContain("benefits.ontario-energy-property-rent");
    }

    // The explanations of tasks 2.12 and 2.13 for the gaps above one dollar of a benefit (data/reference-cases/2026/*.json, oracles).
    private static void ShouldBeExplained(ReferenceCase.OracleLine line, Money computed, ComputationTrace trace, string where)
    {
        var explanation = line.Explanation!;
        if (explanation.StartsWith("Le calculateur donne l'avance de l'ACT (AACT)", StringComparison.Ordinal))
        {
            // The calculator gives the advance of the Canada workers benefit, half of the benefit on the amounts of 2025: the formula of
            // the explanation, on the adjusted net income that the case computes, gives the reading to the cent.
            line.Source.ShouldBe(BenefitsCalculator, where);
            line.Add.ShouldBe([CanadaWorkersBenefitAmount.BenefitLine], where);
            var formula = AdvanceFormula().Match(explanation);
            formula.Success.ShouldBeTrue($"{where}: no formula of the advance in the explanation.");
            var (maximum, income, threshold, rate) = (Number(formula, "maximum"), Number(formula, "income"), Number(formula, "threshold"), Number(formula, "rate"));
            income.ShouldBe(trace.Step(CanadaWorkersBenefitAmount.AdjustedNetIncomeLine).Amount.Amount, where);
            Money.RoundedToCentHalfUp((maximum - ((income - threshold) * rate / 100m)) / 2m).Amount.ShouldBe(line.Amount, where);
        }
        else
        {
            // The calculator of the ministère des Finances counts in its year 2026 the payment of June 2026 of the GST/HST credit of
            // July 2025 to June 2026, before the period of the case: the benefit of the case plus that payment is the reading, within a
            // dollar of its rounding.
            explanation.StartsWith("Le calculateur compte dans son année 2026, en plus de l'ACEBE", StringComparison.Ordinal)
                .ShouldBeTrue($"{where}: a gap that tasks 2.12 and 2.13 do not explain.");
            line.Source.ShouldBe(DisposableIncomeCalculator, where);
            line.Add.ShouldBe([GroceriesBenefitAmount.BenefitLine], where);
            var sum = PreviousPaymentSum().Match(explanation);
            sum.Success.ShouldBeTrue($"{where}: no sum of the payment of June 2026 in the explanation.");
            Number(sum, "benefit").ShouldBe(computed.Amount, where);
            (Number(sum, "benefit") + Number(sum, "payment")).ShouldBe(Number(sum, "sum"), where);
            Math.Abs(line.Amount - Number(sum, "sum")).ShouldBeLessThanOrEqualTo(1m, where);
        }
    }

    // An amount of an explanation in French, such as "1 633,00" or "15" (a percentage), its thousands apart by a space.
    private static decimal Number(Match match, string group) =>
        decimal.Parse(Regex.Replace(match.Groups[group].Value, @"[\s  ]", "").Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture);

    private const string Amount = @"\d{1,3}(?:[   ]\d{3})*(?:,\d{2})?";

    // "(1 633,00 $ − (29 735,00 $ − 26 855,00 $) × 15 %) ÷ 2"
    [GeneratedRegex(@"\((?<maximum>" + Amount + @") \$ − \((?<income>" + Amount + @") \$ − (?<threshold>" + Amount + @") \$\) × (?<rate>\d+) %\) ÷ 2")]
    private static partial Regex AdvanceFormula();

    // ": 679,00 $ + 266,50 $ = 945,50 $"
    [GeneratedRegex(@": (?<benefit>" + Amount + @") \$ \+ (?<payment>" + Amount + @") \$ = (?<sum>" + Amount + @") \$")]
    private static partial Regex PreviousPaymentSum();

    private static bool IsOttawa(string caseId) => caseId.StartsWith("ottawa-", StringComparison.Ordinal);

    private static LineItem BenefitsOf(ComparisonResult result) => result.Lines.Single(line => line.Id == LineItem.Benefits);

    // The trace of the benefits on the side of the case.
    private static ComputationTrace Side(ComparisonResult result, string caseId)
    {
        var line = BenefitsOf(result);
        return IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace;
    }

    private static ComparisonResult Compare(string caseId) => Budget.Compare(HouseholdOf(caseId, ReferenceCase.AnnualRentOf(caseId)), SourcesSamples.Today);

    // The household of the case: its adults with their workplace, its children with their childcare, and that rent.
    private static Household HouseholdOf(string caseId, Money? annualRent) => new(
        2026,
        [.. ReferenceCase.AdultsOf(caseId).Select(adult => new Adult(adult.EmploymentIncome, ComparisonNames.WorkplaceOf(adult.Workplace)))],
        [
            .. ReferenceCase.ChildrenOf(caseId).Select(child => new Child(
                child.Age,
                child.Childcare is { } childcare
                    ? new ChildcareNeed(childcare.DaysPerWeek, childcare.Subsidized, childcare.DailyRate is { } rate ? new Money(rate) : null)
                    : null)),
        ],
        annualRent);
}
