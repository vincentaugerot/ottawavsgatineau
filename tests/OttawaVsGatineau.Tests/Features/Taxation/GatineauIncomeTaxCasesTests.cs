using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The federal income tax of a resident of Quebec, the Quebec income tax and the total "impôts et cotisations" of the five reference
// cases of a single person in Gatineau (docs/architecture.md, D5): the lines federal.*, quebec.* and total.* of
// data/reference-cases/2026/gatineau-single-<income>.json, then every line of the case, computed from the real data of data/2026/ as
// the web project embeds them, exact to the cent; then the oracle readings of each case, within one dollar, with the explanation of
// task 1.11 for the gaps above it. The expected amounts are read from the cases, never written here.
public sealed class GatineauIncomeTaxCasesTests
{
    private const string DisposableIncomeCalculator = "finances-quebec-calculateur-revenu-disponible";

    private static readonly TaxationReference Reference = TaxationReference.From(ReferenceCatalog.LoadEmbedded());

    public static TheoryData<string> GatineauCases() => ReferenceCase.Gatineau();

    [Theory]
    [MemberData(nameof(GatineauCases))]
    public void The_federal_income_tax_of_the_case_is_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "federal.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Federal.Trace);
    }

    [Theory]
    [MemberData(nameof(GatineauCases))]
    public void The_quebec_income_tax_of_the_case_is_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "quebec.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Quebec.Trace);
    }

    [Theory]
    [MemberData(nameof(GatineauCases))]
    public void Every_line_of_the_case_and_its_total_of_taxes_and_contributions_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "qpp.", "ei.", "qpip.", "federal.", "quebec.", "total.");

        reference.ShouldMatch(TaxesOn(reference.EmploymentIncome).Trace);
    }

    [Theory]
    [MemberData(nameof(GatineauCases))]
    public void Every_oracle_reading_of_the_case_is_within_one_dollar_as_task_1_11_explains_its_gaps(string caseId)
    {
        var reference = ReferenceCase.Read(caseId);
        var taxes = TaxesOn(reference.EmploymentIncome);

        reference.OracleLines.Where(line => !line.ReadsTheBenefits).ShouldNotBeEmpty();
        foreach (var line in reference.OracleLines.Where(line => !line.ReadsTheBenefits))
        {
            var computed = line.In(taxes.Trace);
            computed.ShouldBe(new Money(line.Expected), $"{caseId}: {line.Source}: {line.Label}");

            if (Math.Abs(line.Amount - computed.Amount) > 1m)
                ShouldBeExplained(line, computed, caseId);
        }
    }

    [Theory]
    [InlineData(30000)]
    [InlineData(250000)]
    public void Each_step_of_the_income_taxes_and_of_the_total_has_the_label_of_its_line_in_the_README_of_the_cases(decimal income)
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in TaxesOn(new Money(income)).Trace.Steps)
            step.Label.ShouldBe(labels[step.LineId], step.LineId);
    }

    // The only gap above one dollar that task 1.11 explains: the calculator of the ministère des Finances counts the premium of the
    // public prescription drug insurance plan, where every case assumes the group plan of the employer for the whole year (line 447
    // of the TP-1 nil). The premium of the public plan is outside the cases, and outside data/: the gap stays, explained.
    private static void ShouldBeExplained(ReferenceCase.OracleLine line, Money computed, string caseId)
    {
        var where = $"{caseId}: {line.Source}: {line.Label}";
        line.Explanation.ShouldNotBeNull($"{where}: a gap above one dollar without explanation.");
        line.Source.ShouldBe(DisposableIncomeCalculator, $"{where}: a gap that task 1.11 does not explain.");
        line.Add.ShouldBe([QuebecIncomeTax.DrugInsurancePremiumLine], $"{where}: a gap that task 1.11 does not explain.");
        line.Subtract.ShouldBeEmpty(where);
        computed.ShouldBe(Money.Zero, where);
    }

    private static QuebecTaxesAndContributions TaxesOn(Money employmentIncome)
    {
        var contributions = Reference.QuebecPayroll(2026).ContributionsOn(employmentIncome);
        return new QuebecTaxesAndContributions(
            contributions,
            Reference.FederalIncomeTax(2026).TaxOnQuebecResident(employmentIncome, contributions),
            Reference.QuebecIncomeTax(2026).TaxOn(employmentIncome, contributions));
    }
}
