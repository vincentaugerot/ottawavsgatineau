using System.Text.Json;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Tests.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// A reference case of data/reference-cases/2026/ (docs/architecture.md, D5), as the tests of the calculations read it: the employment
// income of its single adult and its lines whose identifier starts with one of the prefixes, in the order of the file. The expected
// amounts are read from the case, never written in a test.
internal sealed partial record ReferenceCase(string Id, Money EmploymentIncome, IReadOnlyList<ReferenceCase.Line> Lines)
{
    public static TheoryData<string> Ottawa() =>
        ["ottawa-single-30000", "ottawa-single-55000", "ottawa-single-85000", "ottawa-single-125000", "ottawa-single-250000"];

    public static ReferenceCase Read(string id, params string[] prefixes)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "2026", $"{id}.json")));
        var root = json.RootElement;
        var adult = root.GetProperty("household").GetProperty("adults").EnumerateArray().Single();
        var lines = root.GetProperty("lines").EnumerateArray()
            .Select(line => new Line(
                line.GetProperty("id").GetString()!,
                line.GetProperty("amount").GetDecimal(),
                line.TryGetProperty("form", out var form) ? form.GetString() : null,
                line.TryGetProperty("formLine", out var formLine) ? formLine.GetString() : null))
            .Where(line => prefixes.Any(prefix => line.Id.StartsWith(prefix, StringComparison.Ordinal)))
            .ToArray();

        return new ReferenceCase(id, new Money(adult.GetProperty("employmentIncome").GetDecimal()), lines);
    }

    // The label of each line identifier, from the table of data/reference-cases/README.md.
    public static IReadOnlyDictionary<string, string> Labels()
    {
        var readme = File.ReadAllText(Path.Combine(Repository.Root, "data", "reference-cases", "README.md"));
        var section = readme[readme.IndexOf("\n## Identifiants de ligne\n", StringComparison.Ordinal)..];
        var end = section.IndexOf("\n## ", 1, StringComparison.Ordinal);
        return LineRow().Matches(end < 0 ? section : section[..end])
            .ToDictionary(row => row.Groups["id"].Value, row => row.Groups["label"].Value.Trim());
    }

    // The trace has exactly the lines of the case, in its order, each with the amount, the form and the line of the form of the case.
    public void ShouldMatch(ComputationTrace trace)
    {
        trace.Steps.Select(step => step.LineId).ShouldBe(Lines.Select(line => line.Id), Id);
        foreach (var line in Lines)
        {
            var step = trace.Step(line.Id);
            step.Amount.ShouldBe(new Money(line.Amount), $"{Id}: {line.Id}");
            step.Form.ShouldBe(line.Form, $"{Id}: {line.Id}");
            step.FormLine.ShouldBe(line.FormLine, $"{Id}: {line.Id}");
        }
    }

    [GeneratedRegex(@"^\| `(?<id>[a-z0-9]+(?:[.-][a-z0-9]+)*)` \| (?<label>[^|]+)\|", RegexOptions.Multiline)]
    private static partial Regex LineRow();

    public sealed record Line(string Id, decimal Amount, string? Form, string? FormLine);
}
