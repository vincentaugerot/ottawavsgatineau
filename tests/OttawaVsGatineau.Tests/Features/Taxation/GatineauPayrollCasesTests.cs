using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The contributions of the five reference cases of a single person in Gatineau (docs/architecture.md, D5): the lines qpp.*, ei.* and
// qpip.* of data/reference-cases/2026/gatineau-single-<income>.json, computed from the real data of data/2026/quebec/payroll.json and
// of the rate in Quebec of data/2026/federal/payroll.json as the web project embeds them, exact to the cent. The expected amounts are
// read from the cases, never written here.
public sealed class GatineauPayrollCasesTests
{
    public static TheoryData<string> GatineauCases() => ReferenceCase.Gatineau();

    [Theory]
    [MemberData(nameof(GatineauCases))]
    public void The_contributions_of_the_case_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "qpp.", "ei.", "qpip.");

        reference.ShouldMatch(Parameters().ContributionsOn(reference.EmploymentIncome).Trace);
    }

    [Fact]
    public void Each_step_of_the_contributions_has_the_label_of_its_line_in_the_README_of_the_cases()
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in Parameters().ContributionsOn(new Money(85000m)).Trace.Steps)
            step.Label.ShouldBe(labels[step.LineId], step.LineId);
    }

    private static QuebecPayrollParameters Parameters() =>
        TaxationReference.From(ReferenceCatalog.LoadEmbedded()).QuebecPayroll(2026);
}
