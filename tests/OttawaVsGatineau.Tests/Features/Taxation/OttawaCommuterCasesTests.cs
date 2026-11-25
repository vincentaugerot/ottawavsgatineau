using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The payroll contributions, the federal income tax, the Ontario income tax and the total "impôts et cotisations" of the five reference
// cases of the reverse case, a resident of Ottawa whose employer is in Gatineau (docs/architecture.md, D5; task 2.3): every annual line
// of data/reference-cases/2026/ottawa-commuter-<income>.json, computed from the real data of data/2026/ as the web project embeds them,
// exact to the cent; then its cash flow (task 2.5), the withholdings of its employer in Quebec, the instalments and the balance of its
// T1, exact to the cent too; and the oracle readings of each case, within one dollar, with the explanations of task 2.3 for the gaps
// above it. The expected amounts are read from the cases, never written here.
public sealed class OttawaCommuterCasesTests
{
    private const string TaxTipsCalculator = "taxtips-calculateur-impot-canada";

    private static readonly TaxationReference Reference = TaxationReference.From(ReferenceCatalog.LoadEmbedded());

    // The pays of the cases: ten equal pays (data/reference-cases/README.md, commuter).
    private const int PayPeriods = 10;

    public static TheoryData<string> Cases() => ReferenceCase.OttawaCommuter();

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_payroll_contributions_and_their_overpayment_of_the_t2204_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "qpp.", "ei.", "qpip.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Contributions.Trace);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_federal_income_tax_of_the_case_is_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "federal.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Federal.Trace);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_ontario_income_tax_of_the_case_is_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "ontario.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Ontario.Trace);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_annual_line_of_the_case_and_its_total_of_taxes_and_contributions_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "qpp.", "ei.", "qpip.", "federal.", "ontario.", "total.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Trace);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_oracle_reading_of_the_annual_lines_is_within_one_dollar_as_task_2_3_explains_its_gaps(string caseId)
    {
        var reference = ReferenceCase.Read(caseId);
        var taxes = TaxesOn(reference.EmploymentIncome);
        var single = SingleTaxesOn(reference.EmploymentIncome);

        reference.OracleLines.Where(line => !line.ReadsTheCashFlow && !line.ReadsTheBenefits).ShouldNotBeEmpty();
        foreach (var line in reference.OracleLines.Where(line => !line.ReadsTheCashFlow && !line.ReadsTheBenefits))
        {
            var where = $"{caseId}: {line.Source}: {line.Label}";
            var computed = line.In(taxes.Trace);
            computed.ShouldBe(new Money(line.Expected), where);
            if (Math.Abs(line.Amount - computed.Amount) <= 1m)
                continue;

            // Task 2.3: TaxTips.ca does not ask the workplace and computes the employee of an employer in Ontario, the case
            // ottawa-single of the same income, whose own explained gap (task 1.11) is the low-income tax credit it shows, the credit used.
            line.Explanation.ShouldNotBeNull($"{where}: a gap above one dollar without explanation.");
            line.Source.ShouldBe(TaxTipsCalculator, $"{where}: a gap that task 2.3 does not explain.");
            line.Explanation.ShouldStartWith("Le calculateur ne demande pas le lieu de travail", Case.Sensitive, where);
            var asTheOracleComputesIt = line.Add.SequenceEqual([OntarioIncomeTax.LowIncomeTaxCreditLine])
                ? single.Ontario.LowIncomeTaxCreditUsed
                : line.On(SingleLine).In(single.Trace);
            Math.Abs(line.Amount - asTheOracleComputesIt.Amount).ShouldBeLessThanOrEqualTo(1m, where);
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_withholdings_of_its_employer_in_Quebec_the_instalments_and_the_balance_of_the_t1_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, ReferenceCase.CashFlowPrefixes);

        reference.ShouldMatch(CashFlowOn(reference.EmploymentIncome).Trace);
    }

    // The Payroll Deductions Online Calculator of the CRA replays the ten pays of the case: its withholdings are within one dollar, the
    // gaps of a few cents coming from its floating-point rounding (data/reference-cases/README.md, oracles).
    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_oracle_reading_of_the_cash_flow_is_within_one_dollar(string caseId)
    {
        var reference = ReferenceCase.Read(caseId);
        var cashFlow = CashFlowOn(reference.EmploymentIncome);
        var trace = cashFlow.Taxes.Trace.Then(cashFlow.Trace);

        reference.OracleLines.Where(line => line.ReadsTheCashFlow).ShouldNotBeEmpty();
        foreach (var line in reference.OracleLines.Where(line => line.ReadsTheCashFlow))
        {
            var where = $"{caseId}: {line.Source}: {line.Label}";
            var computed = line.In(trace);
            computed.ShouldBe(new Money(line.Expected), where);
            Math.Abs(line.Amount - computed.Amount).ShouldBeLessThanOrEqualTo(1m, where);
        }
    }

    [Theory]
    [InlineData(30000)]
    [InlineData(250000)]
    public void Each_step_of_the_cash_flow_has_the_label_of_its_line_in_the_README_of_the_cases(decimal income)
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in CashFlowOn(new Money(income)).Trace.Steps)
            step.Label.ShouldBe(labels[step.LineId], step.LineId);
    }

    [Theory]
    [InlineData(30000)]
    [InlineData(250000)]
    public void Each_step_of_the_taxes_and_contributions_has_the_label_of_its_line_in_the_README_of_the_cases(decimal income)
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in TaxesOn(new Money(income)).Trace.Steps)
            step.Label.ShouldBe(labels[step.LineId], step.LineId);
    }

    // The line of the case ottawa-single that a line of the reverse case stands for: the CPP in place of the QPP.
    private static string SingleLine(string line) => line switch
    {
        _ when line.StartsWith("qpp.", StringComparison.Ordinal) => "cpp." + line["qpp.".Length..],
        QuebecResidentFederalIncomeTax.QppEnhancedDeductionLine => FederalIncomeTax.CppEnhancedDeductionLine,
        QuebecResidentFederalIncomeTax.QppBaseAmountLine => FederalIncomeTax.CppBaseAmountLine,
        OntarioIncomeTax.QppBaseAmountLine => OntarioIncomeTax.CppBaseAmountLine,
        _ => line,
    };

    private static OntarioCommuterCashFlow CashFlowOn(Money employmentIncome) =>
        Reference.OntarioCommuterCashFlow(2026).CashFlowOf(TaxesOn(employmentIncome), PayPeriods);

    private static OntarioCommuterTaxesAndContributions TaxesOn(Money employmentIncome)
    {
        var contributions = Reference.OntarioCommuterPayroll(2026).ContributionsOn(employmentIncome);
        var federal = Reference.FederalIncomeTax(2026).TaxOn(employmentIncome, contributions.FederalAmounts);
        return new OntarioCommuterTaxesAndContributions(contributions, federal, Reference.OntarioIncomeTax(2026).TaxOn(federal));
    }

    private static OntarioTaxesAndContributions SingleTaxesOn(Money employmentIncome)
    {
        var contributions = Reference.FederalPayroll(2026).ContributionsOn(employmentIncome);
        var federal = Reference.FederalIncomeTax(2026).TaxOn(employmentIncome, contributions);
        return new OntarioTaxesAndContributions(contributions, federal, Reference.OntarioIncomeTax(2026).TaxOn(federal));
    }
}
