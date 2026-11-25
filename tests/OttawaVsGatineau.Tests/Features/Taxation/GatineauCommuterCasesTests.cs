using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The payroll contributions, the federal income tax of a resident of Quebec, the Quebec income tax and the total "impôts et
// cotisations" of the five reference cases of the commuter of Gatineau, a resident of Quebec whose employer is in Ottawa
// (docs/architecture.md, D5; task 2.3): every annual line of data/reference-cases/2026/gatineau-commuter-<income>.json, computed from
// the real data of data/2026/ as the web project embeds them, exact to the cent; then its cash flow (task 2.5), the withholdings of its
// employer in Ontario, the transfer to Quebec, the instalments and the balance of each return, exact to the cent too; and the oracle
// readings of each case, within one dollar, with the explanations of task 2.3 for the gaps above it. The expected amounts are read from
// the cases, never written here.
public sealed class GatineauCommuterCasesTests
{
    private const string DisposableIncomeCalculator = "finances-quebec-calculateur-revenu-disponible";

    private static readonly TaxationReference Reference = TaxationReference.From(ReferenceCatalog.LoadEmbedded());

    // The pays of the cases: ten equal pays (data/reference-cases/README.md, commuter).
    private const int PayPeriods = 10;

    public static TheoryData<string> Cases() => ReferenceCase.GatineauCommuter();

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_payroll_contributions_and_their_overpayment_of_employment_insurance_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "cpp.", "ei.insurable-earnings", "ei.premium", "ei.overpayment");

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
    public void The_quebec_income_tax_with_the_qpip_of_schedule_r_is_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "quebec.", "qpip.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Quebec.Trace);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Every_annual_line_of_the_case_and_its_total_of_taxes_and_contributions_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "cpp.", "ei.", "qpip.", "federal.", "quebec.", "total.");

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

            // Task 2.3: the calculator of the ministère des Finances does not ask the workplace and computes the employee of an employer
            // in Quebec, the case gatineau-single of the same income, whose own explained gap (task 1.11) is the drug insurance premium.
            line.Explanation.ShouldNotBeNull($"{where}: a gap above one dollar without explanation.");
            line.Source.ShouldBe(DisposableIncomeCalculator, $"{where}: a gap that task 2.3 does not explain.");
            line.Explanation.ShouldStartWith("Le calculateur ne demande pas le lieu de travail", Case.Sensitive, where);
            if (line.Add.SequenceEqual([QuebecIncomeTax.DrugInsurancePremiumLine]))
            {
                computed.ShouldBe(Money.Zero, where);
                continue;
            }

            var asTheOracleComputesIt = line.On(SingleLine).In(single.Trace);
            Math.Abs(line.Amount - asTheOracleComputesIt.Amount).ShouldBeLessThanOrEqualTo(1m, where);
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void The_withholdings_of_its_employer_in_Ontario_the_transfer_the_instalments_and_the_balance_of_each_return_are_exact_to_the_cent(string caseId)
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

    // The line of the case gatineau-single that a line of the commuter stands for: the QPP in place of the CPP, the QPIP premium of
    // line 31205 in place of the QPIP payable of line 31210, and the deduction of the QPP in place of that of the CPP.
    private static string SingleLine(string line) => line switch
    {
        _ when line.StartsWith("cpp.", StringComparison.Ordinal) => "qpp." + line["cpp.".Length..],
        FederalIncomeTax.CppEnhancedDeductionLine => QuebecResidentFederalIncomeTax.QppEnhancedDeductionLine,
        FederalIncomeTax.CppBaseAmountLine => QuebecResidentFederalIncomeTax.QppBaseAmountLine,
        FederalIncomeTax.QpipOutsideQuebecAmountLine => QuebecResidentFederalIncomeTax.QpipPremiumAmountLine,
        QuebecIncomeTax.CppDeductionLine => QuebecIncomeTax.QppDeductionLine,
        _ => line,
    };

    private static QuebecCommuterCashFlow CashFlowOn(Money employmentIncome) =>
        Reference.QuebecCommuterCashFlow(2026).CashFlowOf(TaxesOn(employmentIncome), PayPeriods);

    private static QuebecCommuterTaxesAndContributions TaxesOn(Money employmentIncome)
    {
        var contributions = Reference.QuebecCommuterPayroll(2026).ContributionsOn(employmentIncome);
        return new QuebecCommuterTaxesAndContributions(
            contributions,
            Reference.FederalIncomeTax(2026).TaxOnQuebecResident(employmentIncome, contributions.FederalAmounts),
            Reference.QuebecIncomeTax(2026).TaxOn(employmentIncome, contributions.QuebecAmounts));
    }

    private static QuebecTaxesAndContributions SingleTaxesOn(Money employmentIncome)
    {
        var contributions = Reference.QuebecPayroll(2026).ContributionsOn(employmentIncome);
        return new QuebecTaxesAndContributions(
            contributions,
            Reference.FederalIncomeTax(2026).TaxOnQuebecResident(employmentIncome, contributions),
            Reference.QuebecIncomeTax(2026).TaxOn(employmentIncome, contributions));
    }
}
