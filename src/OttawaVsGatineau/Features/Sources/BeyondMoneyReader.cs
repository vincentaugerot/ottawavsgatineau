using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Features.Sources;

// Reads the files of the points beyond money into the domain (data/README.md, "Au-delà de l'argent"): each file is
// data/beyond-money/<year>.json, an object of its year and its points, each point with its id, its title, its date, the rule of each side
// or of both, and what it changes for a newcomer, each rule with its citations, built as the domain builds them (Citation), whose source
// is in the registry of the catalog. Every error names the file and the JSON path at fault, and all the errors of all the files are
// gathered in one ReferenceDataException.
internal sealed partial class BeyondMoneyReader
{
    private static readonly string[] FileFields = ["year", "points"];
    private static readonly string[] PointFields = ["id", "title", "recordedOn", "newcomer"];
    private static readonly string[] PointSides = ["ottawa", "gatineau", "bothSides"];
    private static readonly string[] SideFields = ["rule", "citations"];
    private static readonly string[] CitationFields = ["source", "quote", "location", "capture", "recordedOn", "interpretation", "verification"];
    private static readonly string[] CitationOptionalFields = ["validUntil"];
    private static readonly string[] InterpretationFields = ["level", "justification"];
    private static readonly string[] VerificationFields = ["status", "by", "on"];
    private static readonly string[] VerificationOptionalFields = ["note"];

    private readonly string _file;
    private readonly ReferenceCatalog _catalog;
    private readonly List<string> _errors;
    private readonly HashSet<string> _ids = new(StringComparer.Ordinal);

    private BeyondMoneyReader(string file, ReferenceCatalog catalog, List<string> errors)
    {
        _file = file;
        _catalog = catalog;
        _errors = errors;
    }

    public static BeyondMoneyCatalog Read(IReadOnlyDictionary<string, byte[]> files, ReferenceCatalog catalog)
    {
        var errors = new List<string>();
        var points = new Dictionary<int, IReadOnlyList<BeyondMoneyPoint>>();
        foreach (var (file, bytes) in files.OrderBy(file => file.Key, StringComparer.Ordinal))
        {
            if (new BeyondMoneyReader(file, catalog, errors).File(bytes) is { } year)
                points.Add(year.Year, year.Points);
        }

        return errors.Count == 0 ? new BeyondMoneyCatalog(points) : throw new ReferenceDataException(errors);
    }

    // The year and the points of the file; null after reporting what is wrong.
    private (int Year, IReadOnlyList<BeyondMoneyPoint> Points)? File(byte[] bytes)
    {
        var name = FileName().Match(_file);
        if (!name.Success)
        {
            Error("", $"a file of {BeyondMoneyCatalog.Folder} is {BeyondMoneyCatalog.Folder}<year>.json, its tax year in four digits.");
            return null;
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(bytes);
        }
        catch (JsonException exception)
        {
            Error("", $"invalid JSON: {exception.Message}");
            return null;
        }

        using (document)
        {
            if (Fields(document.RootElement, "$", FileFields, []) is not { } fields)
                return null;

            var year = int.Parse(name.Groups["year"].Value, CultureInfo.InvariantCulture);
            var valid = true;
            if (fields["year"].ValueKind != JsonValueKind.Number || !fields["year"].TryGetInt32(out var written) || written != year)
            {
                Error("$.year", $"the year of the file, {name.Groups["year"].Value}, as a number.");
                valid = false;
            }

            if (NonEmptyArray(fields["points"], "$.points") is not { } elements)
                return null;

            var points = new List<BeyondMoneyPoint>();
            for (var index = 0; index < elements.Count; index++)
            {
                if (Point(elements[index], $"$.points[{index}]") is { } point)
                    points.Add(point);
                else
                    valid = false;
            }

            return valid ? (year, points.AsReadOnly()) : null;
        }
    }

    private BeyondMoneyPoint? Point(JsonElement element, string path)
    {
        if (Fields(element, path, PointFields, PointSides) is not { } fields)
            return null;

        var id = Text(fields["id"], $"{path}.id");
        if (id is not null && !_ids.Add(id))
        {
            Error($"{path}.id", $"'{id}' is already the id of another point of the file.");
            id = null;
        }

        var title = Text(fields["title"], $"{path}.title");
        var recordedOn = Date(fields["recordedOn"], $"{path}.recordedOn");
        var newcomer = Text(fields["newcomer"], $"{path}.newcomer");

        var bothSides = fields.ContainsKey("bothSides");
        var sides = PointSides.Where(fields.ContainsKey).ToList();
        if (bothSides ? sides.Count != 1 : sides.Count != 2)
        {
            Error(path, "a point has the rule of each side, ottawa and gatineau, or a rule alike on both sides, bothSides alone.");
            return null;
        }

        var rules = sides.ToDictionary(side => side, side => Side(fields[side], $"{path}.{side}"), StringComparer.Ordinal);
        if (id is null || title is null || recordedOn is null || newcomer is null || rules.Values.Any(rule => rule is null))
            return null;

        return Build(path, () => new BeyondMoneyPoint(
            id,
            title,
            recordedOn.Value,
            rules.GetValueOrDefault("ottawa"),
            rules.GetValueOrDefault("gatineau"),
            rules.GetValueOrDefault("bothSides"),
            newcomer));
    }

    private BeyondMoneyRule? Side(JsonElement element, string path)
    {
        if (Fields(element, path, SideFields, []) is not { } fields)
            return null;

        var text = Text(fields["rule"], $"{path}.rule");
        if (NonEmptyArray(fields["citations"], $"{path}.citations") is not { } elements)
            return null;

        var citations = new List<Citation>();
        var valid = true;
        for (var index = 0; index < elements.Count; index++)
        {
            if (Citation(elements[index], $"{path}.citations[{index}]") is { } citation)
                citations.Add(citation);
            else
                valid = false;
        }

        return text is null || !valid ? null : Build(path, () => new BeyondMoneyRule(text, citations));
    }

    private Citation? Citation(JsonElement element, string path)
    {
        if (Fields(element, path, CitationFields, CitationOptionalFields) is not { } fields)
            return null;

        var sourceId = Text(fields["source"], $"{path}.source");
        var source = sourceId is null ? null : _catalog.Sources.FirstOrDefault(candidate => candidate.Id == sourceId);
        if (sourceId is not null && source is null)
            Error($"{path}.source", $"unknown source '{sourceId}': declare it in {ReferenceCatalog.SourcesFile}.");

        var quote = Text(fields["quote"], $"{path}.quote");
        var location = Text(fields["location"], $"{path}.location");
        var capture = Text(fields["capture"], $"{path}.capture");
        var recordedOn = Date(fields["recordedOn"], $"{path}.recordedOn");
        var validUntil = fields.TryGetValue("validUntil", out var until) ? Date(until, $"{path}.validUntil") : null;
        var interpretation = Interpretation(fields["interpretation"], $"{path}.interpretation");
        var verification = Verification(fields["verification"], $"{path}.verification");
        if (source is null || quote is null || location is null || capture is null || recordedOn is null || interpretation is null
            || verification is null || (fields.ContainsKey("validUntil") && validUntil is null))
            return null;

        return Build(path, () => new Citation(source, quote, location, capture, recordedOn.Value, interpretation, verification, validUntil));
    }

    private Interpretation? Interpretation(JsonElement element, string path)
    {
        if (Fields(element, path, InterpretationFields, []) is not { } fields)
            return null;

        var justification = Text(fields["justification"], $"{path}.justification");
        if (fields["level"].ValueKind != JsonValueKind.Number || !fields["level"].TryGetInt32(out var level)
            || !Enum.IsDefined((InterpretationLevel)level))
        {
            Error($"{path}.level", "1 (read as is), 2 (derived by a simple, written computation) or 3 (a rule interpreted from a text).");
            return null;
        }

        return justification is null ? null : Build(path, () => new Interpretation((InterpretationLevel)level, justification));
    }

    private Verification? Verification(JsonElement element, string path)
    {
        if (Fields(element, path, VerificationFields, VerificationOptionalFields) is not { } fields)
            return null;

        var statusCode = Text(fields["status"], $"{path}.status");
        var status = statusCode is null ? null : ReferenceDataReader.StatusOf(statusCode);
        if (statusCode is not null && status is null)
            Error($"{path}.status", $"'{statusCode}' is none of {string.Join(", ", ReferenceDataReader.StatusNames)}.");

        var byCode = Text(fields["by"], $"{path}.by");
        var by = Enum.GetValues<Verifier>().Where(verifier => ReferenceDataReader.NameOf(verifier) == byCode).Cast<Verifier?>().SingleOrDefault();
        if (byCode is not null && by is null)
            Error($"{path}.by", $"'{byCode}' is none of {string.Join(", ", Enum.GetValues<Verifier>().Select(ReferenceDataReader.NameOf))}.");

        var on = Date(fields["on"], $"{path}.on");
        var note = fields.TryGetValue("note", out var noted) ? Text(noted, $"{path}.note", allowBlank: true) : null;
        if (status is null || by is null || on is null || (fields.ContainsKey("note") && note is null))
            return null;

        return Build(path, () => new Verification(status.Value, by.Value, on.Value, note));
    }

    // The value that the domain builds, or null after reporting its DomainException at the path.
    private T? Build<T>(string path, Func<T> build)
        where T : class
    {
        try
        {
            return build();
        }
        catch (DomainException exception)
        {
            Error(path, exception.Message);
            return null;
        }
    }

    // The fields of an object, each name once, none unknown, every required one present; null after reporting what is wrong.
    private Dictionary<string, JsonElement>? Fields(JsonElement element, string path, string[] required, string[] optional)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            Error(path, $"an object is expected, not {element.ValueKind}.");
            return null;
        }

        var fields = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        var valid = true;
        foreach (var property in element.EnumerateObject())
        {
            if (!required.Contains(property.Name) && !optional.Contains(property.Name))
            {
                Error($"{path}.{property.Name}", "unknown field.");
                valid = false;
            }
            else if (!fields.TryAdd(property.Name, property.Value))
            {
                Error($"{path}.{property.Name}", "field written twice.");
                valid = false;
            }
        }

        foreach (var name in required.Where(name => !fields.ContainsKey(name)))
        {
            Error($"{path}.{name}", "missing.");
            valid = false;
        }

        return valid ? fields : null;
    }

    private List<JsonElement>? NonEmptyArray(JsonElement element, string path)
    {
        if (element.ValueKind != JsonValueKind.Array || element.GetArrayLength() == 0)
        {
            Error(path, "a list of at least one element is expected.");
            return null;
        }

        return [.. element.EnumerateArray()];
    }

    // A text of the file; never an em dash, which the project writes nowhere (AGENTS.md). Null after reporting a text that is missing
    // or blank; a text with an em dash is reported and returned, so that the other errors of its point are reported too.
    private string? Text(JsonElement element, string path, bool allowBlank = false)
    {
        if (element.ValueKind != JsonValueKind.String || (!allowBlank && string.IsNullOrWhiteSpace(element.GetString())))
        {
            Error(path, "a text that is not blank is expected.");
            return null;
        }

        var text = element.GetString()!;
        if (text.Contains('\u2014', StringComparison.Ordinal))
            Error(path, "no em dash anywhere: write a comma, a colon, parentheses or a full stop instead.");

        return text;
    }

    private DateOnly? Date(JsonElement element, string path)
    {
        if (element.ValueKind == JsonValueKind.String
            && DateOnly.TryParseExact(element.GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;

        Error(path, "a date written yyyy-mm-dd is expected.");
        return null;
    }

    private void Error(string path, string message) =>
        _errors.Add(path.Length == 0 ? $"{_file}: {message}" : $"{_file}: {path}: {message}");

    [GeneratedRegex(@"^data/beyond-money/(?<year>\d{4})\.json$")]
    private static partial Regex FileName();
}
