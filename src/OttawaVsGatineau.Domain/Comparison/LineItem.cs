using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// One line of a comparison (docs/product/spec.md, section 3), such as "Impôts et cotisations": whether the household pays it or
// receives it (task 2.15), what it pays or receives for it in a year on each side, the gap between them, the confidence of the line built from every cited value it uses on either side, its
// sources, and the trace of its calculation on each side, under the line identifiers of the reference cases.
public sealed partial record LineItem
{
    // The line of the income taxes and the payroll contributions.
    public const string TaxesAndContributions = "taxes-and-contributions";

    // The line of the childcare of the children, present only when a child is in care (task 2.14).
    public const string Childcare = "childcare";

    // The line of the benefits and refundable credits that the household receives (task 2.15).
    public const string Benefits = "benefits";

    // The line of the rent of the dwelling, present only with a dwelling (task 3.6).
    public const string Rent = "rent";

    // The line of the electricity and the heating of the dwelling, present only with a dwelling (task 3.6).
    public const string Energy = "electricity-and-heating";

    // The line of the property tax and the municipal services of the house of an owner, in place of the rent (task 5.20).
    public const string PropertyTax = "property-tax";

    // The section of the purchase of the house of an owner, apart from the lines: what it costs once, never in what is left (task 5.20).
    public const string Purchase = "purchase";

    // The line of the sales taxes on the household basket, always present (task 3.9).
    public const string SalesTax = "sales-tax";

    // The line of the cars of the household, present only with a car (task 3.14).
    public const string Car = "car";

    // The line of the public transit of the adults, present only with an adult who goes to work by public transit (task 3.14).
    public const string Transit = "transit";

    public LineItem(
        string id,
        string label,
        LineDirection direction,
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
        if (!Enum.IsDefined(direction))
            throw new DomainException($"The direction {(int)direction} of the line {id} is neither paid nor received.");

        Id = id;
        Label = label;
        Direction = direction;
        Ottawa = ottawa ?? throw new DomainException($"The line {id} needs its amount in Ottawa.");
        Gatineau = gatineau ?? throw new DomainException($"The line {id} needs its amount in Gatineau.");
        if (direction == LineDirection.Received && (ottawa < Money.Zero || gatineau < Money.Zero))
            throw new DomainException($"The line {id} is received: its amounts, {ottawa} in Ottawa and {gatineau} in Gatineau, are never negative.");
        Confidence = confidence ?? throw new DomainException($"The line {id} needs its confidence.");
        OttawaTrace = ottawaTrace ?? throw new DomainException($"The line {id} needs the trace of its calculation in Ottawa.");
        GatineauTrace = gatineauTrace ?? throw new DomainException($"The line {id} needs the trace of its calculation in Gatineau.");
    }

    public string Id { get; }

    // The label the site shows, in French.
    public string Label { get; }

    // Whether the household pays the amounts of the line, such as its taxes, or receives them, such as its benefits.
    public LineDirection Direction { get; }

    // What the household pays or receives for the line in a year in Ottawa, never negative for a line received.
    public Money Ottawa { get; }

    // What the household pays or receives for the line in a year in Gatineau.
    public Money Gatineau { get; }

    // The amount in Gatineau less the amount in Ottawa, whatever the direction (decision of the maintainer, task 2.15): positive when the
    // line costs more in Gatineau for a line paid, when the household receives more in Gatineau for a line received.
    public Money Gap => Gatineau - Ottawa;

    // What the line changes to what is left in Ottawa: less its amount when it is paid, plus its amount when it is received.
    public Money OttawaEffect => Direction == LineDirection.Received ? Ottawa : Money.Zero - Ottawa;

    // What the line changes to what is left in Gatineau.
    public Money GatineauEffect => Direction == LineDirection.Received ? Gatineau : Money.Zero - Gatineau;

    // What the line changes to what is left in Gatineau less what it changes in Ottawa (task 5.26): positive when the line leaves more
    // in Gatineau, its gap for a line received, its gap turned around for a line paid. The effects of the lines add up to the gap of
    // what is left, so that the site draws which side each line favours without turning a sign itself (D7).
    public Money Effect => GatineauEffect - OttawaEffect;

    // The weakest level of the values the line uses on either side, the oldest day one of them was recorded, and their sources.
    public LineConfidence Confidence { get; }

    // Every source the line cites, once each, ordered by id.
    public IReadOnlyList<Source> Sources => Confidence.Sources;

    public ComputationTrace OttawaTrace { get; }

    public ComputationTrace GatineauTrace { get; }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex IdFormat();
}
