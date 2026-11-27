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

// The eight reference cases of a couple without children (docs/architecture.md, D5; tasks 2.7 and 2.8), compared by the household budget
// of 2026 built from the real data of data/2026/ as the web project embeds them: every line of each adult, under its prefix, and the
// totals of the couple, exact to the cent on the side of the case; the cash flow of each adult who works on the other side of its
// residence, exact to the cent too; and the oracle readings of each case, within one dollar, with the explanations of task 2.7 for the
// gaps above it, but those of the benefits, which BenefitsCasesTests compares with the line of the benefits. The expected amounts are read
// from the cases, never written here.
public sealed class CoupleCasesTests
{
    private const string PayrollCalculator = "cra-cdrp";

    private const string TaxTipsCalculator = "taxtips-calculateur-impot-canada";

    private const string DisposableIncomeCalculator = "finances-quebec-calculateur-revenu-disponible";

    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Taxation = TaxationReference.From(Catalog);

    private static readonly HouseholdBudget Budget = ComparisonReference.From(Taxation, ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), HousingReference.From(Catalog), TransportationReference.From(Catalog), Catalog.Edition).Budget(2026);

    private static readonly string[] Adults = ["adult-1.", "adult-2."];

    public static TheoryData<string> Cases() => ReferenceCase.Couples();

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_line_of_each_adult_and_the_totals_of_the_couple_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, [.. Adults, "total."]).Except(CashFlowPrefixes);

        reference.ShouldMatch(SideTrace(caseId));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_cash_flow_of_each_adult_who_works_on_the_other_side_of_its_residence_is_exact_to_the_cent(string caseId)
    {
        var cashFlows = CashFlowsOnTheSideOf(caseId);

        var adults = ReferenceCase.AdultsOf(caseId);
        cashFlows.Select(cashFlow => cashFlow.Adult).ShouldBe(
            [.. Enumerable.Range(1, adults.Count).Where(adult => adults[adult - 1].Workplace is { } workplace && workplace != City(caseId))]);
        foreach (var cashFlow in cashFlows)
        {
            var prefix = ComputationTrace.AdultPrefix(cashFlow.Adult);
            ReferenceCase.Read(caseId, [.. ReferenceCase.CashFlowPrefixes.Select(cashFlowPrefix => prefix + cashFlowPrefix)]).ShouldMatch(cashFlow.Trace);
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_oracle_reading_is_within_one_dollar_as_task_2_7_explains_its_gaps(string caseId)
    {
        var reference = ReferenceCase.Read(caseId);
        var trace = CashFlowsOnTheSideOf(caseId).Aggregate(SideTrace(caseId), (all, cashFlow) => all.Then(cashFlow.Trace));

        reference.OracleLines.Where(line => !line.ReadsTheBenefits).ShouldNotBeEmpty();
        foreach (var line in reference.OracleLines.Where(line => !line.ReadsTheBenefits))
        {
            var where = $"{caseId}: {line.Source}: {line.Label}";
            var computed = line.In(trace);
            computed.ShouldBe(new Money(line.Expected), where);
            if (Math.Abs(line.Amount - computed.Amount) <= 1m)
                continue;

            line.Explanation.ShouldNotBeNull($"{where}: a gap above one dollar without explanation.");
            ShouldBeExplained(caseId, line, computed, trace, where);
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Each_step_has_the_label_of_its_line_in_the_README_of_the_cases(string caseId)
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in CashFlowsOnTheSideOf(caseId).Aggregate(SideTrace(caseId), (all, cashFlow) => all.Then(cashFlow.Trace)).Steps)
        {
            var id = Adults.FirstOrDefault(prefix => step.LineId.StartsWith(prefix, StringComparison.Ordinal)) is { } prefix
                ? step.LineId[prefix.Length..]
                : step.LineId;
            step.Label.ShouldBe(labels[id].Replace(" (couples)", "", StringComparison.Ordinal), step.LineId);
        }
    }

    [Fact]
    public void Gives_the_line_of_a_couple_the_confidence_of_the_values_of_the_situation_of_each_adult_and_of_the_couple()
    {
        var line = TaxesOf(Compare("ottawa-commuter-couple-85000-55000"));

        line.Confidence.ShouldBe(new LineConfidence(
            [
                .. Taxation.OntarioResidentValues(2026), .. Taxation.OntarioCommuterValues(2026), .. Taxation.OntarioCoupleValues(2026),
                .. Taxation.QuebecCommuterValues(2026), .. Taxation.QuebecResidentValues(2026), .. Taxation.QuebecCoupleValues(2026),
            ],
            SourcesSamples.Today));
        line.Confidence.Sources.Select(source => source.Id).ShouldContain("cra-td1on-ws-2026");
    }

    [Theory]
    [InlineData("ottawa-couple-85000-0")]
    [InlineData("gatineau-couple-125000-12000")]
    public void The_couple_never_changes_the_lines_of_an_adult_alone(string caseId)
    {
        var single = Budget.Compare(new Household(2026, ReferenceCase.AdultsOf(caseId)[0].EmploymentIncome, Workplace.Ottawa), SourcesSamples.Today);

        TaxesOf(single).OttawaTrace.FindStep(FederalIncomeTax.SpouseAmountLine).ShouldBeNull();
        TaxesOf(single).GatineauTrace.FindStep(QuebecIncomeTax.SpouseTransferLine).ShouldBeNull();
        single.Assumptions.ShouldNotContain(assumption =>
            !assumption.Id.StartsWith(ReferenceCase.BenefitsPrefix, StringComparison.Ordinal) && !assumption.Id.StartsWith(ReferenceCase.SalesTaxPrefix, StringComparison.Ordinal));
    }

    // The explanations of task 2.7 for the gaps above one dollar (data/reference-cases/2026/*-couple-*.json, oracles).
    private static void ShouldBeExplained(string caseId, ReferenceCase.OracleLine line, Money computed, ComputationTrace trace, string where)
    {
        var explanation = line.Explanation!;
        if (explanation.StartsWith("Le CDRP retient selon le code de demande 1", StringComparison.Ordinal))
        {
            // The payroll calculator withholds on the basic personal amount alone, as for the adult alone of the same income: the
            // reading is within one dollar of the same line of the adult alone, whose employer is on its side.
            line.Source.ShouldBe(PayrollCalculator, where);
            var alone = TaxesOf(Budget.Compare(new Household(2026, ReferenceCase.AdultsOf(caseId)[0].EmploymentIncome), SourcesSamples.Today));
            var asTheOracleComputesIt = line.On(WithoutPrefix).In(IsOttawa(caseId) ? alone.OttawaTrace : alone.GatineauTrace);
            Math.Abs(line.Amount - asTheOracleComputesIt.Amount).ShouldBeLessThanOrEqualTo(1m, where);
        }
        else if (explanation.StartsWith("Le calculateur compte la prime du régime public d'assurance médicaments", StringComparison.Ordinal))
        {
            // The premium of the public prescription drug insurance plan: every case assumes the group plan (line 447 nil).
            line.Source.ShouldBe(DisposableIncomeCalculator, where);
            line.Add.ShouldBe(["adult-1." + QuebecIncomeTax.DrugInsurancePremiumLine, "adult-2." + QuebecIncomeTax.DrugInsurancePremiumLine], where);
            computed.ShouldBe(Money.Zero, where);
        }
        else if (explanation.StartsWith("Le calculateur affiche le sous-total négatif", StringComparison.Ordinal))
        {
            // TaxTips.ca shows the negative subtotal of line 53 of the ON428 without its sign, where the ON428 keeps 0.
            line.Source.ShouldBe(TaxTipsCalculator, where);
            var adult = line.Add.ShouldHaveSingleItem(where)[..Adults[0].Length];
            line.Add.ShouldBe([adult + OntarioIncomeTax.BasicTaxLine], where);
            computed.ShouldBe(Money.Zero, where);
            var negative = trace.Step(adult + OntarioIncomeTax.TaxOnTaxableIncomeLine).Amount - trace.Step(adult + OntarioIncomeTax.NonRefundableCreditsLine).Amount;
            Math.Abs(line.Amount + negative.Amount).ShouldBeLessThanOrEqualTo(1m, where);
        }
        else
        {
            // The calculator does not ask the workplace: it computes the couple whose adults both work on its side, the gap of the
            // total being the sum of those of each adult.
            (explanation.StartsWith("Le calculateur ne demande pas le lieu de travail", StringComparison.Ordinal)
                || explanation.StartsWith("La somme des écarts des deux totaux", StringComparison.Ordinal))
                .ShouldBeTrue($"{where}: a gap that task 2.7 does not explain.");
            line.Source.ShouldBe(IsOttawa(caseId) ? TaxTipsCalculator : DisposableIncomeCalculator, where);
            var onItsSide = Budget.Compare(
                new Household(2026, [.. ReferenceCase.AdultsOf(caseId).Select(adult => new Adult(adult.EmploymentIncome, IsOttawa(caseId) ? Workplace.Ottawa : Workplace.Gatineau))]),
                SourcesSamples.Today).Lines.Single(line => line.Id == LineItem.TaxesAndContributions);
            var asTheOracleComputesIt = IsOttawa(caseId)
                ? line.On(OntarioEmployeeLine).In(onItsSide.OttawaTrace)
                : line.On(QuebecEmployeeLine).In(onItsSide.GatineauTrace);
            Math.Abs(line.Amount - asTheOracleComputesIt.Amount).ShouldBeLessThanOrEqualTo(1m, where);
        }
    }

    // The line of an employee of an employer in Ontario that a line of the reverse case stands for: the CPP in place of the QPP.
    private static string OntarioEmployeeLine(string line) => Prefixed(line, id => id switch
    {
        _ when id.StartsWith("qpp.", StringComparison.Ordinal) => "cpp." + id["qpp.".Length..],
        QuebecResidentFederalIncomeTax.QppEnhancedDeductionLine => FederalIncomeTax.CppEnhancedDeductionLine,
        QuebecResidentFederalIncomeTax.QppBaseAmountLine => FederalIncomeTax.CppBaseAmountLine,
        OntarioIncomeTax.QppBaseAmountLine => OntarioIncomeTax.CppBaseAmountLine,
        _ => id,
    });

    // The line of an employee of an employer in Quebec that a line of the commuter stands for: the QPP in place of the CPP.
    private static string QuebecEmployeeLine(string line) => Prefixed(line, id => id switch
    {
        _ when id.StartsWith("cpp.", StringComparison.Ordinal) => "qpp." + id["cpp.".Length..],
        FederalIncomeTax.CppEnhancedDeductionLine => QuebecResidentFederalIncomeTax.QppEnhancedDeductionLine,
        FederalIncomeTax.CppBaseAmountLine => QuebecResidentFederalIncomeTax.QppBaseAmountLine,
        FederalIncomeTax.QpipOutsideQuebecAmountLine => QuebecResidentFederalIncomeTax.QpipPremiumAmountLine,
        QuebecIncomeTax.CppDeductionLine => QuebecIncomeTax.QppDeductionLine,
        _ => id,
    });

    private static string Prefixed(string line, Func<string, string> map) =>
        Adults.FirstOrDefault(prefix => line.StartsWith(prefix, StringComparison.Ordinal)) is { } prefix
            ? prefix + map(line[prefix.Length..])
            : map(line);

    private static string WithoutPrefix(string line) =>
        Adults.FirstOrDefault(prefix => line.StartsWith(prefix, StringComparison.Ordinal)) is { } prefix ? line[prefix.Length..] : line;

    // The prefixes of the cash flow of each adult (adult-1.withholding.*, adult-2.settlement.* ...).
    private static string[] CashFlowPrefixes => [.. Adults.SelectMany(adult => ReferenceCase.CashFlowPrefixes.Select(prefix => adult + prefix))];

    private static bool IsOttawa(string caseId) => caseId.StartsWith("ottawa-", StringComparison.Ordinal);

    private static string City(string caseId) => IsOttawa(caseId) ? ComparisonNames.Ottawa : ComparisonNames.Gatineau;

    // The trace of the taxes and contributions on the side of the case.
    private static ComputationTrace SideTrace(string caseId)
    {
        var line = TaxesOf(Compare(caseId));
        return IsOttawa(caseId) ? line.OttawaTrace : line.GatineauTrace;
    }

    private static LineItem TaxesOf(ComparisonResult result) => result.Lines.Single(line => line.Id == LineItem.TaxesAndContributions);

    // The cash flows of the side of the case: those of the adults who live there and work across the river.
    private static IReadOnlyList<CashFlow> CashFlowsOnTheSideOf(string caseId) =>
        [.. Compare(caseId).CashFlows.Where(cashFlow => cashFlow.Residence == (IsOttawa(caseId) ? Province.Ontario : Province.Quebec))];

    private static ComparisonResult Compare(string caseId) => Budget.Compare(
        new Household(2026, [.. ReferenceCase.AdultsOf(caseId).Select(adult => new Adult(adult.EmploymentIncome, ComparisonNames.WorkplaceOf(adult.Workplace)))]),
        SourcesSamples.Today);
}
