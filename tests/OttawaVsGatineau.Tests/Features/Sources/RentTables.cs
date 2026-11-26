using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// Checks the rent files of a catalog, data/<year>/<city>/rent.json (data/README.md, "Loyers et quartiers"): the monthly rents of
// the city, cityAverage, and of each neighbourhood, neighbourhoods.<key>, by number of bedrooms, each one a current price with its
// validUntil, quoted from its row of a table of the SCHL: the name of the row, then its cells up to the column of the value, the last
// one being the value and its reliability letter. The values of one row share its name, source and capture, and the key of a
// neighbourhood is derived from the name of its row. Each error names the file and the JSON path of the value, as the catalog does.
internal static partial class RentTables
{
    public const string Subject = "rent";

    // The columns of the tables of the SCHL, in their order: studio, 1 bedroom, 2 bedrooms, 3 bedrooms or more.
    public static readonly string[] Bedrooms = ["studio", "oneBedroom", "twoBedrooms", "threeBedroomsOrMore"];

    private const string Format = "a rent is $.cityAverage.<bedrooms> or $.neighbourhoods.<key>.<bedrooms>, <bedrooms> one of "
        + "studio, oneBedroom, twoBedrooms, threeBedroomsOrMore (data/README.md)";

    public static IReadOnlyList<string> ErrorsOf(ReferenceCatalog catalog)
    {
        var errors = new List<string>();
        foreach (var document in catalog.Documents.Where(document => document.Subject == Subject))
        {
            var rows = new Dictionary<string, (string Path, string? Name, string Source, string Capture)>(StringComparer.Ordinal);
            foreach (var (path, value) in document.Values)
            {
                var match = RentPath().Match(path);
                if (!match.Success || !Bedrooms.Contains(match.Groups["bedrooms"].Value))
                {
                    errors.Add($"{document.File}: {path}: {Format}.");
                    continue;
                }

                var citation = value.Citation;
                if (citation.ValidUntil is null)
                    errors.Add($"{document.File}: {path}.citation.validUntil: missing: a rent is a current price, which holds until a given day.");

                var name = RowName(document.File, path, value.Value, citation.Quote, Array.IndexOf(Bedrooms, match.Groups["bedrooms"].Value), errors);
                var row = match.Groups["key"].Success ? $"$.neighbourhoods.{match.Groups["key"].Value}" : "$.cityAverage";
                if (!rows.TryGetValue(row, out var first))
                {
                    rows[row] = (path, name, citation.Source.Id, citation.Capture);
                    if (name is not null && match.Groups["key"].Success && KeyOf(name) != match.Groups["key"].Value)
                        errors.Add(
                            $"{document.File}: {row}: the key of the neighbourhood '{name}' is '{KeyOf(name)}': the camelCase of its name "
                            + "before the first slash, without accents nor punctuation (data/README.md).");
                }
                else if ((name is not null && first.Name is not null && name != first.Name)
                    || citation.Source.Id != first.Source || citation.Capture != first.Capture)
                {
                    errors.Add(
                        $"{document.File}: {path}.citation: quotes the row '{name}' of {citation.Source.Id} ({citation.Capture}), "
                        + $"where {first.Path} quotes the row '{first.Name}' of {first.Source} ({first.Capture}): the rents of a row share "
                        + "its name, its source and its capture.");
                }
            }

            if (!rows.ContainsKey("$.cityAverage"))
                errors.Add($"{document.File}: $.cityAverage: missing: a rent file gives the average of the whole city.");
        }

        return errors;
    }

    // The key of a neighbourhood in data/: its name before the first slash, without parentheses nor accents, its words in camelCase
    // (Orléans (Es)t/Ottawa (zones rurales Est) gives orleansEst, Côte-de-Sable coteDeSable).
    public static string KeyOf(string name)
    {
        var decomposed = name.Split('/')[0].Replace("(", "", StringComparison.Ordinal).Replace(")", "", StringComparison.Ordinal)
            .Normalize(NormalizationForm.FormD);
        var letters = string.Concat(decomposed.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
        var words = NotAWordCharacter().Split(letters).Where(word => word.Length > 0).Select(word => word.ToLowerInvariant()).ToList();
        return string.Concat(words.Select((word, index) => index == 0 ? word : char.ToUpperInvariant(word[0]) + word[1..]));
    }

    // The name of the row that the quote copies, once its cells up to the column of the value are checked; null when they are not.
    private static string? RowName(string file, string path, decimal value, string quote, int column, List<string> errors)
    {
        var row = Row().Match(Whitespace().Replace(quote, " ").Trim());
        if (!row.Success)
        {
            errors.Add(
                $"{file}: {path}.citation.quote: \"{quote}\" is not a row of a table of the SCHL: the name of the row, then its cells, "
                + "each one an amount and its reliability letter, or ** (data/README.md).");
            return null;
        }

        var cells = row.Groups["cell"].Captures;
        if (cells.Count != column + 1)
        {
            errors.Add(
                $"{file}: {path}.citation.quote: \"{quote}\" stops at the column {cells.Count} of its row, not at the column {column + 1} "
                + "of the value: quote the row up to the column of the value.");
            return null;
        }

        var amount = Amount().Match(cells[column].Value);
        if (!amount.Success || decimal.Parse(amount.Groups["amount"].Value.Replace(" ", "", StringComparison.Ordinal), CultureInfo.InvariantCulture) != value)
        {
            errors.Add($"{file}: {path}: {value.ToString(CultureInfo.InvariantCulture)} is not the cell \"{cells[column].Value}\" of its quote \"{quote}\".");
            return null;
        }

        return row.Groups["name"].Value;
    }

    // $.cityAverage.oneBedroom, $.neighbourhoods.altaVista.oneBedroom.
    [GeneratedRegex(@"^\$\.(cityAverage|neighbourhoods\.(?<key>[a-z][A-Za-z0-9]*))\.(?<bedrooms>[a-z][A-Za-z0-9]*)$")]
    private static partial Regex RentPath();

    // A row of a table of the SCHL: its name, then its cells, each one an amount and its reliability letter, or ** when suppressed.
    [GeneratedRegex(@"^(?<name>\D+?)(?: (?<cell>\d{1,3}(?: \d{3})* [a-d]|\*\*))+$")]
    private static partial Regex Row();

    [GeneratedRegex(@"^(?<amount>\d{1,3}(?: \d{3})*) [a-d]$")]
    private static partial Regex Amount();

    [GeneratedRegex(@"[\s  ]+")]
    private static partial Regex Whitespace();

    [GeneratedRegex(@"[^A-Za-z0-9]+")]
    private static partial Regex NotAWordCharacter();
}
