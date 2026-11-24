using System.Text.Json;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Tests.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The contributions of the five reference cases of a single person in Ottawa (docs/architecture.md, D5): the lines cpp.* and ei.*
// of data/reference-cases/2026/ottawa-single-<income>.json, computed from the real data of data/2026/federal/payroll.json as the
// web project embeds them, exact to the cent. The expected amounts are read from the cases, never written here.
public sealed partial class OttawaPayrollCasesTests
{
    public static TheoryData<string> OttawaCases() =>
        ["ottawa-single-30000", "ottawa-single-55000", "ottawa-single-85000", "ottawa-single-125000", "ottawa-single-250000"];

    [Theory]
    [MemberData(nameof(OttawaCases))]
    public void The_contributions_of_the_case_are_exact_to_the_cent(string caseId)
    {
        var reference = Case.Read(caseId);

        var trace = Parameters().ContributionsOn(reference.EmploymentIncome).Trace;

        trace.Steps.Select(step => step.LineId).ShouldBe(reference.Lines.Select(line => line.Id));
        foreach (var line in reference.Lines)
        {
            var step = trace.Step(line.Id);
            step.Amount.ShouldBe(new Money(line.Amount), $"{caseId}: {line.Id}");
            step.Form.ShouldBe(line.Form, $"{caseId}: {line.Id}");
            step.FormLine.ShouldBe(line.FormLine, $"{caseId}: {line.Id}");
        }
    }

    [Fact]
    public void Each_step_of_the_contributions_has_the_label_of_its_line_in_the_README_of_the_cases()
    {
        var readme = File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "README.md"));
        var section = readme[readme.IndexOf("\n## Identifiants de ligne\n", StringComparison.Ordinal)..];
        var end = section.IndexOf("\n## ", 1, StringComparison.Ordinal);
        var labels = LineRow().Matches(end < 0 ? section : section[..end]).ToDictionary(row => row.Groups["id"].Value, row => row.Groups["label"].Value.Trim());

        var trace = Parameters().ContributionsOn(new Money(85000m)).Trace;

        foreach (var step in trace.Steps)
            step.Label.ShouldBe(labels[step.LineId], step.LineId);
    }

    private static FederalPayrollParameters Parameters() =>
        TaxationReference.From(ReferenceCatalog.LoadEmbedded()).FederalPayroll(2026);

    [GeneratedRegex(@"^\| `(?<id>[a-z0-9]+(?:[.-][a-z0-9]+)*)` \| (?<label>[^|]+)\|", RegexOptions.Multiline)]
    private static partial Regex LineRow();

    private sealed record CaseLine(string Id, decimal Amount, string? Form, string? FormLine);

    // A reference case of data/reference-cases/2026/: the employment income of its single adult and its lines cpp.* and ei.*, in order.
    private sealed record Case(Money EmploymentIncome, IReadOnlyList<CaseLine> Lines)
    {
        public static Case Read(string id)
        {
            using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
            var root = json.RootElement;
            var adult = root.GetProperty("household").GetProperty("adults").EnumerateArray().Single();
            var lines = root.GetProperty("lines").EnumerateArray()
                .Select(line => new CaseLine(
                    line.GetProperty("id").GetString()!,
                    line.GetProperty("amount").GetDecimal(),
                    line.TryGetProperty("form", out var form) ? form.GetString() : null,
                    line.TryGetProperty("formLine", out var formLine) ? formLine.GetString() : null))
                .Where(line => line.Id.StartsWith("cpp.", StringComparison.Ordinal) || line.Id.StartsWith("ei.", StringComparison.Ordinal))
                .ToArray();

            return new Case(new Money(adult.GetProperty("employmentIncome").GetDecimal()), lines);
        }
    }
}
