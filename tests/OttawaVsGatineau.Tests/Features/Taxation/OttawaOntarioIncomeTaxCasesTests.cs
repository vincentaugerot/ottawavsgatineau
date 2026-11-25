using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The Ontario income tax and the total "impôts et cotisations" of the five reference cases of a single person in Ottawa
// (docs/architecture.md, D5): the lines ontario.* and total.* of data/reference-cases/2026/ottawa-single-<income>.json, then every
// line of the case, computed from the real data of data/2026/ as the web project embeds them, exact to the cent; then the oracle
// readings of each case, within one dollar, with the explanations of task 1.11 for the gaps above it. The expected amounts are read
// from the cases, never written here.
public sealed class OttawaOntarioIncomeTaxCasesTests
{
    private const string PayrollDeductionsCalculator = "cra-cdrp";

    private const string TaxTipsCalculator = "taxtips-calculateur-impot-canada";

    private static readonly TaxationReference Reference = TaxationReference.From(ReferenceCatalog.LoadEmbedded());

    public static TheoryData<string> OttawaCases() => ReferenceCase.Ottawa();

    [Theory]
    [MemberData(nameof(OttawaCases))]
    public void The_ontario_income_tax_of_the_case_is_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "ontario.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Ontario.Trace);
    }

    [Theory]
    [MemberData(nameof(OttawaCases))]
    public void Every_line_of_the_case_and_its_total_of_taxes_and_contributions_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "cpp.", "ei.", "federal.", "ontario.", "total.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Trace);
    }

    [Theory]
    [MemberData(nameof(OttawaCases))]
    public void Every_oracle_reading_of_the_case_is_within_one_dollar_as_task_1_11_explains_its_gaps(string caseId)
    {
        var reference = ReferenceCase.Read(caseId);
        var taxes = TaxesOn(reference.EmploymentIncome);

        reference.OracleLines.Where(line => !line.ReadsTheBenefits).ShouldNotBeEmpty();
        foreach (var line in reference.OracleLines.Where(line => !line.ReadsTheBenefits))
        {
            var computed = line.In(taxes.Trace);
            computed.ShouldBe(new Money(line.Expected), $"{caseId}: {line.Source}: {line.Label}");

            var asTheOracleComputesIt = line.Explanation is null ? computed : Explained(line, computed, taxes.Ontario, caseId);
            Math.Abs(line.Amount - asTheOracleComputesIt.Amount).ShouldBeLessThanOrEqualTo(1m, $"{caseId}: {line.Source}: {line.Label}");
        }
    }

    [Theory]
    [InlineData(30000)]
    [InlineData(125000)]
    public void Each_step_of_the_ontario_income_tax_and_of_the_total_has_the_label_of_its_line_in_the_README_of_the_cases(decimal income)
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in TaxesOn(new Money(income)).Trace.Steps)
            step.Label.ShouldBe(labels[step.LineId], step.LineId);
    }

    // The gaps above one dollar that task 1.11 explains, all at 30 000 $ and all from the low-income tax credit (LIFT): the payroll
    // deductions calculator of the CRA withholds the Ontario tax without the LIFT (formula T2 of the T4127), and TaxTips.ca shows the
    // credit used, limited to the tax after the reduction, where the case gives the credit computed by the ON428-A.
    private static Money Explained(ReferenceCase.OracleLine line, Money computed, OntarioIncomeTax ontario, string caseId) => line.Source switch
    {
        PayrollDeductionsCalculator => computed + ontario.LowIncomeTaxCreditUsed,
        TaxTipsCalculator when line.Add.SequenceEqual([OntarioIncomeTax.LowIncomeTaxCreditLine]) => ontario.LowIncomeTaxCreditUsed,
        _ => throw new ShouldAssertException($"{caseId}: {line.Source}: {line.Label}: a gap that task 1.11 does not explain."),
    };

    private static OntarioTaxesAndContributions TaxesOn(Money employmentIncome)
    {
        var contributions = Reference.FederalPayroll(2026).ContributionsOn(employmentIncome);
        var federal = Reference.FederalIncomeTax(2026).TaxOn(employmentIncome, contributions);
        return new OntarioTaxesAndContributions(contributions, federal, Reference.OntarioIncomeTax(2026).TaxOn(federal));
    }
}
