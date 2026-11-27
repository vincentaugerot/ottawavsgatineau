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

// The eight reference cases of a family (docs/architecture.md, D5; tasks 2.13 and 2.14), compared by the household budget of 2026 built
// from the real data of data/2026/ as the web project embeds them: every tax line of each adult, under its prefix in a couple, and the
// totals, exact to the cent on the side of the case; the lines of the childcare, exact to the cent, or none when no child is in care;
// what is left once the benefits are added (task 2.15); and the oracle readings of each case but those of the benefits, which
// BenefitsCasesTests compares, within one dollar, with the explanations of task 2.13 for the gaps above it. Each household pays the rent
// of its case. The expected amounts are read from the cases, never written here.
public sealed class FamilyCasesTests
{
    private const string TaxTipsCalculator = "taxtips-calculateur-impot-canada";

    private const string DisposableIncomeCalculator = "finances-quebec-calculateur-revenu-disponible";

    // The most childcare expenses per child that the calculator of the ministère des Finances takes (explanation of task 2.13).
    private const decimal DisposableIncomeCalculatorFeesPerChild = 15000m;

    private const string ChildcarePrefix = "childcare.";

    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Taxation = TaxationReference.From(Catalog);

    private static readonly ChildcareReference Childcare = ChildcareReference.From(Catalog);

    private static readonly HouseholdBudget Budget = ComparisonReference.From(Taxation, Childcare, BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), Catalog.Edition).Budget(2026);

    private static readonly string[] Adults = ["adult-1.", "adult-2."];

    public static TheoryData<string> Cases() => ReferenceCase.Families();

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_tax_line_of_each_adult_and_the_totals_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, TaxPrefixes(caseId));

        reference.ShouldMatch(Side(caseId, LineItem.TaxesAndContributions));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_lines_of_the_childcare_are_exact_to_the_cent_and_absent_without_a_child_in_care(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, ChildcarePrefix);
        var line = Compare(caseId).Lines.SingleOrDefault(line => line.Id == LineItem.Childcare);

        if (reference.Lines.Count == 0)
        {
            line.ShouldBeNull(caseId);
            return;
        }

        line.ShouldNotBeNull(caseId);
        line.Label.ShouldBe(HouseholdBudget.ChildcareLabel);
        reference.ShouldMatch(Side(caseId, LineItem.Childcare));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void What_is_left_is_the_employment_income_less_the_taxes_the_childcare_and_the_sales_taxes_plus_the_benefits(string caseId)
    {
        var result = Compare(caseId);
        var reference = ReferenceCase.Read(caseId, "total.taxes-and-contributions", "childcare.total", "benefits.total", OttawaSalesTax.TotalLine);
        var left = reference.Lines.Aggregate(
            result.GrossIncome.Amount, (remaining, line) => line.Id == OttawaBenefitsTotal ? remaining + line.Amount : remaining - line.Amount);

        (IsOttawa(caseId) ? result.OttawaRemaining : result.GatineauRemaining).ShouldBe(new Money(left), caseId);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_oracle_reading_but_the_benefits_is_within_one_dollar_as_task_2_13_explains_its_gaps(string caseId)
    {
        var reference = ReferenceCase.Read(caseId);
        var trace = SideTrace(caseId);

        reference.OracleLines.Where(line => !line.ReadsTheBenefits).ShouldNotBeEmpty();
        foreach (var line in reference.OracleLines.Where(line => !line.ReadsTheBenefits))
        {
            var where = $"{caseId}: {line.Source}: {line.Label}";
            var computed = line.In(trace);
            computed.ShouldBe(new Money(line.Expected), where);
            if (Math.Abs(line.Amount - computed.Amount) <= 1m)
                continue;

            line.Explanation.ShouldNotBeNull($"{where}: a gap above one dollar without explanation.");
            ShouldBeExplained(caseId, reference, line, computed, trace, where);
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Each_step_has_the_label_of_its_line_in_the_README_of_the_cases(string caseId)
    {
        var labels = ReferenceCase.Labels();

        // The labels of the sales taxes, which the README follows with their explanation, are checked by SalesTaxCasesTests.
        foreach (var step in SideTrace(caseId).Steps.Where(step => !step.LineId.StartsWith(ReferenceCase.SalesTaxPrefix, StringComparison.Ordinal)))
        {
            var id = Adults.FirstOrDefault(prefix => step.LineId.StartsWith(prefix, StringComparison.Ordinal)) is { } prefix
                ? step.LineId[prefix.Length..]
                : step.LineId;
            step.Label.ShouldBe(WithoutQualifier(labels[id]), step.LineId);
        }
    }

    [Fact]
    public void Gives_each_line_the_confidence_of_the_values_that_the_children_add()
    {
        // The parent of the case works in Ottawa: in Gatineau, it is the commuter.
        var result = Compare("ottawa-single-parent-55000");
        var taxes = result.Lines.Single(line => line.Id == LineItem.TaxesAndContributions);
        var childcare = result.Lines.Single(line => line.Id == LineItem.Childcare);

        taxes.Confidence.ShouldBe(new LineConfidence(
            [
                .. Taxation.OntarioResidentValues(2026), .. Taxation.OntarioSingleParentValues(2026), .. Taxation.OntarioChildrenValues(2026),
                .. Childcare.FederalValues(2026), .. Taxation.QuebecCommuterValues(2026), .. Taxation.QuebecSingleParentValues(2026),
            ],
            SourcesSamples.Today));
        childcare.Confidence.ShouldBe(new LineConfidence([.. Childcare.OttawaValues(2026), .. Childcare.GatineauValues(2026)], SourcesSamples.Today));
    }

    [Fact]
    public void Says_what_the_childcare_and_the_claims_of_the_children_assume()
    {
        Compare("gatineau-family-unsubsidized-85000-55000").Assumptions.Select(assumption => assumption.Id).ShouldBe(
            [
                Assumption.CoupleClaims.Id, Assumption.CoupleChildrenClaims.Id, "childcare.days", "childcare.ottawa-capped-fee", Assumption.GatineauDailyRate.Id,
                .. ChildrenBenefitsAssumptions, .. ChildrenSalesTaxAssumptions,
            ]);
        Compare("ottawa-single-parent-55000").Assumptions.Select(assumption => assumption.Id).ShouldBe(
            [Assumption.SingleParentClaims.Id, "childcare.days", "childcare.ottawa-capped-fee", .. ChildrenBenefitsAssumptions, .. ChildrenSalesTaxAssumptions]);
        Compare("ottawa-family-school-age-125000-0").Assumptions.Select(assumption => assumption.Id).ShouldBe(
            [Assumption.CoupleClaims.Id, Assumption.CoupleChildrenClaims.Id, .. ChildrenBenefitsAssumptions, .. ChildrenSalesTaxAssumptions]);
    }

    [Fact]
    public void Children_never_change_the_lines_of_a_household_without_them()
    {
        var adults = ReferenceCase.AdultsOf("ottawa-family-subsidized-85000-55000")
            .Select(adult => new Adult(adult.EmploymentIncome, ComparisonNames.WorkplaceOf(adult.Workplace)))
            .ToArray();
        var without = Budget.Compare(new Household(2026, adults), SourcesSamples.Today);

        without.Lines.Select(line => line.Id).ShouldBe([LineItem.TaxesAndContributions, LineItem.Benefits, LineItem.SalesTax]);
        without.Lines[2].OttawaTrace.Step(SalesTaxBasket.ChildrensClothingLine).Amount.ShouldBe(Money.Zero);
        without.Lines[0].OttawaTrace.FindStep("adult-2." + FederalIncomeTax.ChildcareExpenseDeductionLine).ShouldBeNull();
        without.Lines[1].OttawaTrace.Steps.ShouldNotContain(step => step.LineId.StartsWith("benefits.canada-child.", StringComparison.Ordinal));
        without.Assumptions.Select(assumption => assumption.Id).ShouldNotContain("benefits.child-ages");
        without.Assumptions.Select(assumption => assumption.Id).ShouldNotContain("sales-tax.children");
        without.Assumptions[0].Id.ShouldBe(Assumption.CoupleClaims.Id);
    }

    // The explanations of task 2.13 for the gaps above one dollar (data/reference-cases/2026/*-family-* and *-single-parent-*, oracles).
    private static void ShouldBeExplained(
        string caseId, ReferenceCase reference, ReferenceCase.OracleLine line, Money computed, ComputationTrace trace, string where)
    {
        var explanation = line.Explanation!;
        if (explanation.StartsWith("Le calculateur compte la prime du régime public d'assurance médicaments", StringComparison.Ordinal))
        {
            // The premium of the public prescription drug insurance plan: every case assumes the group plan (line 447 nil).
            line.Source.ShouldBe(DisposableIncomeCalculator, where);
            line.Add.ShouldBe(AdultLines(caseId, QuebecIncomeTax.DrugInsurancePremiumLine), where);
            computed.ShouldBe(Money.Zero, where);
        }
        else if (explanation.StartsWith("Le calculateur réduit l'impôt fédéral du couple de plus que la déduction pour frais de garde", StringComparison.Ordinal))
        {
            // The calculator lowers the federal tax by more than the deduction for child care expenses does on the worksheet: the reading
            // is below the computed tax, by less than 1 % of the deduction.
            line.Source.ShouldBe(DisposableIncomeCalculator, where);
            var deduction = Deduction(trace);
            deduction.ShouldBeGreaterThan(0m, where);
            (computed.Amount - line.Amount).ShouldBeInRange(0m, deduction / 100m, where);
        }
        else if (explanation.StartsWith("L'écart de l'impôt fédéral", StringComparison.Ordinal))
        {
            // The gap of the total income tax is that of the federal income tax, plus the rounding of the Quebec tax to the dollar.
            line.Source.ShouldBe(DisposableIncomeCalculator, where);
            line.Add.ShouldBe([OntarioTaxesAndContributions.IncomeTaxLine], where);
            var federal = reference.OracleLines.Single(other => other.Source == line.Source && other.Explanation is { } text
                && text.StartsWith("Le calculateur réduit l'impôt fédéral", StringComparison.Ordinal));
            var federalGap = federal.Amount - federal.In(trace).Amount;
            Math.Abs(line.Amount - computed.Amount - federalGap).ShouldBeLessThanOrEqualTo(1m, where);
        }
        else if (explanation.StartsWith("Le calculateur prend au plus 15 000 $ de frais de garde par enfant", StringComparison.Ordinal))
        {
            // The calculator takes at most 15 000 $ of fees per child: the reading is the sum of the fees of each place, each capped.
            line.Source.ShouldBe(DisposableIncomeCalculator, where);
            line.Add.ShouldBe([OntarioChildcareCost.FeesLine], where);
            var capped = ReferenceCase.ChildrenOf(caseId)
                .Where(child => child.Childcare is not null)
                .Sum(child => Math.Min(GatineauFeesOf(child.Childcare!.Value), DisposableIncomeCalculatorFeesPerChild));
            Math.Abs(line.Amount - capped).ShouldBeLessThanOrEqualTo(1m, where);
        }
        else
        {
            // TaxTips.ca shows the negative subtotal of line 53 of the ON428 without its sign, where the ON428 keeps 0.
            explanation.StartsWith("Le calculateur affiche le sous-total négatif", StringComparison.Ordinal).ShouldBeTrue($"{where}: a gap that task 2.13 does not explain.");
            line.Source.ShouldBe(TaxTipsCalculator, where);
            var adult = line.Add.ShouldHaveSingleItem(where)[..Adults[0].Length];
            line.Add.ShouldBe([adult + OntarioIncomeTax.BasicTaxLine], where);
            computed.ShouldBe(Money.Zero, where);
            var negative = trace.Step(adult + OntarioIncomeTax.TaxOnTaxableIncomeLine).Amount - trace.Step(adult + OntarioIncomeTax.NonRefundableCreditsLine).Amount;
            Math.Abs(line.Amount + negative.Amount).ShouldBeLessThanOrEqualTo(1m, where);
        }
    }

    // The deduction for child care expenses of the household, that of its claimant.
    private static decimal Deduction(ComputationTrace trace) =>
        ((string[])["", .. Adults]).Sum(prefix => trace.FindStep(prefix + FederalIncomeTax.ChildcareExpenseDeductionLine)?.Amount.Amount ?? 0m);

    // The fees of the year in Gatineau of a place, as the case gives it.
    private static decimal GatineauFeesOf((int DaysPerWeek, bool Subsidized, decimal? DailyRate) childcare) =>
        Childcare.Parameters(2026).GatineauFees([new ChildcareNeed(childcare.DaysPerWeek, childcare.Subsidized, childcare.DailyRate is { } rate ? new Money(rate) : null)]).Amount;

    // A line of each adult of the case: without prefix for a parent alone, under the prefix of each adult in a couple.
    private static string[] AdultLines(string caseId, string line) =>
        ReferenceCase.AdultsOf(caseId).Count == 1 ? [line] : [.. Adults.Select(prefix => prefix + line)];

    private const string OttawaBenefitsTotal = "benefits.total";

    // What the benefits of a family with the rent of its case assume (task 2.15).
    private static readonly string[] ChildrenBenefitsAssumptions =
    [
        "benefits.payment-period", "benefits.solidarity-housing", "benefits.gatineau-no-workers-benefit", "benefits.groceries-2027-supplement",
        "benefits.child-ages", "benefits.family-allowance",
    ];

    // What the sales taxes of a household with children assume (task 3.9).
    private static readonly string[] ChildrenSalesTaxAssumptions = ["sales-tax.basket", "sales-tax.exclusions", "sales-tax.where-bought", "sales-tax.children"];

    // The label of the README without the qualifier that says which households have the line.
    private static string WithoutQualifier(string label) =>
        label.Split(" (familles", 2)[0].Replace(" (couples)", "", StringComparison.Ordinal);

    // The prefixes of the tax lines of the case: those of each adult and the totals of a couple, those of the adult alone otherwise.
    private static string[] TaxPrefixes(string caseId) =>
        ReferenceCase.AdultsOf(caseId).Count == 1
            ? (IsOttawa(caseId) ? ["cpp.", "ei.", "federal.", "ontario.", "total."] : ["qpp.", "ei.", "qpip.", "federal.", "quebec.", "total."])
            : [.. Adults, "total."];

    private static bool IsOttawa(string caseId) => caseId.StartsWith("ottawa-", StringComparison.Ordinal);

    // The trace of the line on the side of the case.
    private static ComputationTrace Side(string caseId, string lineId)
    {
        var line = Compare(caseId).Lines.Single(line => line.Id == lineId);
        return IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace;
    }

    // Every line of the side of the case, the taxes, the childcare, then the benefits.
    private static ComputationTrace SideTrace(string caseId) =>
        Compare(caseId).Lines.Aggregate(ComputationTrace.Empty, (all, line) => all.Then(IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace));

    private static ComparisonResult Compare(string caseId) => Budget.Compare(
        new Household(
            2026,
            [.. ReferenceCase.AdultsOf(caseId).Select(adult => new Adult(adult.EmploymentIncome, ComparisonNames.WorkplaceOf(adult.Workplace)))],
            [
                .. ReferenceCase.ChildrenOf(caseId).Select(child => new Child(
                    child.Age,
                    child.Childcare is { } childcare
                        ? new ChildcareNeed(childcare.DaysPerWeek, childcare.Subsidized, childcare.DailyRate is { } rate ? new Money(rate) : null)
                        : null)),
            ],
            ReferenceCase.AnnualRentOf(caseId)),
        SourcesSamples.Today);
}
