using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The federal income tax of the five reference cases of a single person in Ottawa (docs/architecture.md, D5): the lines federal.*
// of data/reference-cases/2026/ottawa-single-<income>.json, computed from the real data of data/2026/federal/income-tax.json and
// payroll.json as the web project embeds them, on the contributions of the case, exact to the cent. The expected amounts are read
// from the cases, never written here.
public sealed class OttawaFederalIncomeTaxCasesTests
{
    private static readonly TaxationReference Reference = TaxationReference.From(ReferenceCatalog.LoadEmbedded());

    public static TheoryData<string> OttawaCases() => ReferenceCase.Ottawa();

    [Theory]
    [MemberData(nameof(OttawaCases))]
    public void The_federal_income_tax_of_the_case_is_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "federal.");

        reference.ShouldMatch(TaxOn(reference.EmploymentIncome).Trace);
    }

    [Theory]
    [InlineData(85000)]
    [InlineData(250000)]
    public void Each_step_of_the_federal_income_tax_has_the_label_of_its_line_in_the_README_of_the_cases(decimal income)
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in TaxOn(new Money(income)).Trace.Steps)
            step.Label.ShouldBe(labels[step.LineId], step.LineId);
    }

    private static FederalIncomeTax TaxOn(Money employmentIncome) =>
        Reference.FederalIncomeTax(2026).TaxOn(employmentIncome, Reference.FederalPayroll(2026).ContributionsOn(employmentIncome));
}
