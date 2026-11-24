using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The contributions of the five reference cases of a single person in Ottawa (docs/architecture.md, D5): the lines cpp.* and ei.*
// of data/reference-cases/2026/ottawa-single-<income>.json, computed from the real data of data/2026/federal/payroll.json as the
// web project embeds them, exact to the cent. The expected amounts are read from the cases, never written here.
public sealed class OttawaPayrollCasesTests
{
    public static TheoryData<string> OttawaCases() => ReferenceCase.Ottawa();

    [Theory]
    [MemberData(nameof(OttawaCases))]
    public void The_contributions_of_the_case_are_exact_to_the_cent(string caseId)
    {
        var reference = ReferenceCase.Read(caseId, "cpp.", "ei.");

        reference.ShouldMatch(Parameters().ContributionsOn(reference.EmploymentIncome).Trace);
    }

    [Fact]
    public void Each_step_of_the_contributions_has_the_label_of_its_line_in_the_README_of_the_cases()
    {
        var labels = ReferenceCase.Labels();

        foreach (var step in Parameters().ContributionsOn(new Money(85000m)).Trace.Steps)
            step.Label.ShouldBe(labels[step.LineId], step.LineId);
    }

    private static FederalPayrollParameters Parameters() =>
        TaxationReference.From(ReferenceCatalog.LoadEmbedded()).FederalPayroll(2026);
}
