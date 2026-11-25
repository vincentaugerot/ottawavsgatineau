using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// One line of a comparison (docs/product/spec.md, section 3), such as "Impôts et cotisations": what the household pays for it in a
// year on each side, the gap between them, the confidence of the line built from every cited value it uses on either side, its
// sources, and the trace of its calculation on each side, under the line identifiers of the reference cases.
public sealed partial record LineItem
{
    // The line of the income taxes and the payroll contributions.
    public const string TaxesAndContributions = "taxes-and-contributions";

    // The line of the childcare of the children, present only when a child is in care (task 2.14).
    public const string Childcare = "childcare";

    public LineItem(
        string id,
        string label,
        Money ottawa,
        Money gatineau,
        LineConfidence confidence,
        ComputationTrace ottawaTrace,
        ComputationTrace gatineauTrace)
    {
        if (id is null || !IdFormat().IsMatch(id))
            throw new DomainException($"The identifier '{id}' of a line is not words of lowercase letters and digits joined by single hyphens, such as {TaxesAndContributions}.");
        if (string.IsNullOrWhiteSpace(label))
            throw new DomainException($"The line {id} needs its label.");

        Id = id;
        Label = label;
        Ottawa = ottawa ?? throw new DomainException($"The line {id} needs its amount in Ottawa.");
        Gatineau = gatineau ?? throw new DomainException($"The line {id} needs its amount in Gatineau.");
        Confidence = confidence ?? throw new DomainException($"The line {id} needs its confidence.");
        OttawaTrace = ottawaTrace ?? throw new DomainException($"The line {id} needs the trace of its calculation in Ottawa.");
        GatineauTrace = gatineauTrace ?? throw new DomainException($"The line {id} needs the trace of its calculation in Gatineau.");
    }

    public string Id { get; }

    // The label the site shows, in French.
    public string Label { get; }

    // What the household pays for the line in a year in Ottawa.
    public Money Ottawa { get; }

    // What the household pays for the line in a year in Gatineau.
    public Money Gatineau { get; }

    // The amount in Gatineau less the amount in Ottawa: positive when the line costs more in Gatineau.
    public Money Gap => Gatineau - Ottawa;

    // The weakest level of the values the line uses on either side, the oldest day one of them was recorded, and their sources.
    public LineConfidence Confidence { get; }

    // Every source the line cites, once each, ordered by id.
    public IReadOnlyList<Source> Sources => Confidence.Sources;

    public ComputationTrace OttawaTrace { get; }

    public ComputationTrace GatineauTrace { get; }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex IdFormat();
}
