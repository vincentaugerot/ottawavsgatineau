using System.Text.RegularExpressions;

namespace OttawaVsGatineau.Domain.Taxation;

// One line of the trace of a calculation (docs/architecture.md, D5): the stable identifier of the line in the reference cases, such
// as cpp.base (data/reference-cases/README.md), its label, the form and the line of the form it follows, when it follows one, such
// as t1-schedule-8 and "partie 3, ligne 11", and its amount.
public sealed partial record ComputationStep
{
    public ComputationStep(string lineId, string label, string? form, string? formLine, Money amount)
    {
        if (lineId is null || !LineIdFormat().IsMatch(lineId))
            throw new DomainException($"The line identifier '{lineId}' is not words of lowercase letters and digits joined by dots or single hyphens, such as cpp.base.");
        if (string.IsNullOrWhiteSpace(label))
            throw new DomainException($"The line {lineId} needs its label.");
        if (form is not null && !FormFormat().IsMatch(form))
            throw new DomainException($"The form '{form}' of the line {lineId} is not words of lowercase letters and digits joined by single hyphens, such as t1-schedule-8.");
        if (formLine is not null && string.IsNullOrWhiteSpace(formLine))
            throw new DomainException($"The line of the form of the line {lineId} is empty: omit it instead.");
        if (formLine is not null && form is null)
            throw new DomainException($"The line {lineId} gives a line of a form, '{formLine}', without its form.");

        LineId = lineId;
        Label = label;
        Form = form;
        FormLine = formLine;
        Amount = amount ?? throw new DomainException($"The line {lineId} needs its amount.");
    }

    public string LineId { get; }

    public string Label { get; }

    // The identifier of the form in the forms of a reference case, such as t1 or t1-schedule-8; null for a line that follows none.
    public string? Form { get; }

    // The line of that form, such as "partie 3, ligne 11" or "31200 (case 18 du T4)"; null when the form alone is named.
    public string? FormLine { get; }

    public Money Amount { get; }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*(?:\\.[a-z0-9]+(?:-[a-z0-9]+)*)+$")]
    private static partial Regex LineIdFormat();

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex FormFormat();
}
