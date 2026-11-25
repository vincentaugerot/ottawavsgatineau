using System.Text.RegularExpressions;

namespace OttawaVsGatineau.Domain.Comparison;

// An assumption that a comparison makes and its response says (docs/product/spec.md: each line opens on its trace, its
// assumptions and its sources), such as the employer that each side assumes when the household gives no workplace (task 2.4): a
// stable identifier, words of lowercase letters and digits joined by dots or single hyphens like the line identifiers, and the sentence
// the site shows, in French.
public sealed partial record Assumption
{
    // Without a workplace, each side assumes an employer in its own province (decision of the maintainer, task 2.4).
    public static readonly Assumption EmployerOnEachSide = new(
        "workplace.employer-on-each-side",
        "Aucun lieu de travail n'est donné : chaque côté suppose un employeur de sa province, de l'Ontario à Ottawa et du Québec à Gatineau, comme pour le nouvel arrivant qui n'a pas encore d'emploi.");

    public Assumption(string id, string text)
    {
        if (id is null || !IdFormat().IsMatch(id))
            throw new DomainException($"The identifier '{id}' of an assumption is not words of lowercase letters and digits joined by dots or single hyphens, such as workplace.employer-on-each-side.");
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException($"The assumption {id} needs its text.");
        if (text != text.Trim())
            throw new DomainException($"The text of the assumption {id} starts or ends with a space.");

        Id = id;
        Text = text;
    }

    public string Id { get; }

    public string Text { get; }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*(\\.[a-z0-9]+(-[a-z0-9]+)*)*$", RegexOptions.CultureInvariant)]
    private static partial Regex IdFormat();
}
