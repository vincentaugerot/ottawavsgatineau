using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Features.Sources;

// Reads the reference files in the format of data/README.md into the value objects of the domain, and gathers every error of every
// file instead of stopping at the first: "<file>: <JSON path>: <what is wrong>", or "<file>: <what is wrong>" for the file as a whole.
// A DomainException of a constructor is an error of the data, reported at the path of the object it was built from.
internal sealed partial class ReferenceDataReader
{
    private static readonly string[] SourceFields = ["id", "publisher", "title", "url", "authority", "authorityJustification", "language"];
    private static readonly string[] CitedValueFields = ["value", "citation"];
    private static readonly string[] CitationFields = ["source", "quote", "location", "capture", "recordedOn", "interpretation", "verification"];
    private static readonly string[] CitationOptionalFields = ["validUntil"];
    private static readonly string[] InterpretationFields = ["level", "justification"];
    private static readonly string[] VerificationFields = ["status", "by", "on"];
    private static readonly string[] VerificationOptionalFields = ["note"];
    private static readonly string[] DocumentFields = ["year", "jurisdiction", "subject"];

    private static readonly Dictionary<string, Jurisdiction> Jurisdictions = new(StringComparer.Ordinal)
    {
        ["federal"] = Jurisdiction.Federal,
        ["ontario"] = Jurisdiction.Ontario,
        ["quebec"] = Jurisdiction.Quebec,
        ["ottawa"] = Jurisdiction.Ottawa,
        ["gatineau"] = Jurisdiction.Gatineau,
    };

    private static readonly Dictionary<string, SourceAuthority> Authorities = new(StringComparer.Ordinal)
    {
        ["A"] = SourceAuthority.A,
        ["B"] = SourceAuthority.B,
        ["C"] = SourceAuthority.C,
        ["D"] = SourceAuthority.D,
    };

    private static readonly Dictionary<string, VerificationStatus> Statuses = new(StringComparer.Ordinal)
    {
        ["captured"] = VerificationStatus.Captured,
        ["counter-checked"] = VerificationStatus.CounterChecked,
        ["reviewed"] = VerificationStatus.Reviewed,
        ["disputed"] = VerificationStatus.Disputed,
    };

    private static readonly Dictionary<string, Verifier> Verifiers = new(StringComparer.Ordinal)
    {
        ["agent"] = Verifier.Agent,
        ["maintainer"] = Verifier.Maintainer,
    };

    private readonly List<string> _errors = [];
    private readonly List<Source> _sources = [];
    private readonly Dictionary<string, Source> _sourcesById = new(StringComparer.Ordinal);

    // The ids written in the registry, valid or not: a citation of an invalid source is not reported a second time.
    private readonly Dictionary<string, string> _declaredSources = new(StringComparer.Ordinal);

    private string _file = "";

    public static string NameOf(Jurisdiction jurisdiction) =>
        Jurisdictions.Single(entry => entry.Value == jurisdiction).Key;

    // The code of a status, an authority or a verifier in the reference files, such as counter-checked, A or maintainer.
    public static string NameOf(VerificationStatus status) => Statuses.Single(entry => entry.Value == status).Key;

    public static string NameOf(SourceAuthority authority) => Authorities.Single(entry => entry.Value == authority).Key;

    public static string NameOf(Verifier verifier) => Verifiers.Single(entry => entry.Value == verifier).Key;

    // The codes of the verification statuses, in the order of the format: captured, counter-checked, reviewed, disputed.
    public static IReadOnlyCollection<string> StatusNames => Statuses.Keys;

    // The status of that code, or null when it is none of StatusNames.
    public static VerificationStatus? StatusOf(string code) => Statuses.TryGetValue(code, out var status) ? status : null;

    public static ReferenceCatalog Read(IReadOnlyDictionary<string, byte[]> files)
    {
        var reader = new ReferenceDataReader();
        var documents = reader.ReadAll(files);
        if (reader._errors.Count > 0)
            throw new ReferenceDataException(reader._errors.AsReadOnly());

        return new ReferenceCatalog(reader._sources.AsReadOnly(), documents, files);
    }

    private IReadOnlyList<ReferenceDocument> ReadAll(IReadOnlyDictionary<string, byte[]> files)
    {
        _file = ReferenceCatalog.SourcesFile;
        if (files.TryGetValue(ReferenceCatalog.SourcesFile, out var registry))
            ReadSources(registry);
        else
            FileError("missing: the registry of the sources is required, even before the first reference file.");

        var documents = new List<ReferenceDocument>();
        foreach (var (path, bytes) in files.Where(file => file.Key != ReferenceCatalog.SourcesFile).OrderBy(file => file.Key, StringComparer.Ordinal))
        {
            _file = path;
            if (ReadDocument(bytes) is { } document)
                documents.Add(document);
        }

        return documents.AsReadOnly();
    }

    private void ReadSources(byte[] bytes)
    {
        if (Parse(bytes) is not { } root || Fields(root, "$", ["sources"]) is not { } fields)
            return;
        if (Get(fields, "sources") is not { } list)
            return;
        if (list.ValueKind != JsonValueKind.Array)
        {
            Error("$.sources", $"expected a list of sources, found {Describe(list)}.");
            return;
        }

        var index = 0;
        foreach (var item in list.EnumerateArray())
            ReadSource(item, $"$.sources[{index++}]");
    }

    private void ReadSource(JsonElement element, string path)
    {
        if (Fields(element, path, SourceFields) is not { } fields)
            return;

        var id = Text(fields, "id", path);
        if (id is not null && !_declaredSources.TryAdd(id, path))
        {
            Error($"{path}.id", $"the source '{id}' is already declared at {_declaredSources[id]}.");
            id = null;
        }

        var publisher = Text(fields, "publisher", path);
        var title = Text(fields, "title", path);
        var url = Url(fields, path);
        var authority = Code(fields, "authority", path, Authorities);
        var justification = Text(fields, "authorityJustification", path);
        var language = Text(fields, "language", path);
        if (id is null || publisher is null || title is null || url is null || authority is null || justification is null || language is null)
            return;

        if (Build(path, () => new Source(id, publisher, title, url, authority.Value, justification, language)) is { } source)
        {
            _sources.Add(source);
            _sourcesById.Add(id, source);
        }
    }

    private ReferenceDocument? ReadDocument(byte[] bytes)
    {
        var location = ReferenceFilePath().Match(_file);
        if (!location.Success || !Jurisdictions.TryGetValue(location.Groups["jurisdiction"].Value, out var jurisdiction))
        {
            FileError(
                $"not a reference file: a file of {ReferenceCatalog.DataFolder} other than {ReferenceCatalog.SourcesFile} is "
                + $"{ReferenceCatalog.DataFolder}<year>/<jurisdiction>/<subject>.json, with a year of four digits, a jurisdiction among "
                + $"{string.Join(", ", Jurisdictions.Keys)} and a subject in lowercase words separated by hyphens, such as income-tax.");
            return null;
        }

        var year = int.Parse(location.Groups["year"].Value, CultureInfo.InvariantCulture);
        var subject = location.Groups["subject"].Value;
        if (Parse(bytes) is not { } root)
            return null;
        if (root.ValueKind != JsonValueKind.Object)
        {
            Error("$", $"expected an object, found {Describe(root)}.");
            return null;
        }

        var values = new List<ReferenceValue>();
        var lists = new Dictionary<string, int>(StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in root.EnumerateObject())
        {
            var path = Child("$", property.Name);
            if (!seen.Add(property.Name))
                Error(path, "duplicate field.");
            else if (property.Name == "year")
                Header(property.Value, path, year.ToString(CultureInfo.InvariantCulture), element =>
                    element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var value) ? value.ToString(CultureInfo.InvariantCulture) : null);
            else if (property.Name == "jurisdiction")
                Header(property.Value, path, NameOf(jurisdiction), element => element.ValueKind == JsonValueKind.String ? element.GetString() : null);
            else if (property.Name == "subject")
                Header(property.Value, path, subject, element => element.ValueKind == JsonValueKind.String ? element.GetString() : null);
            else if (IsName(property.Name, path))
                Node(property.Value, path, values, lists);
        }

        foreach (var missing in DocumentFields.Where(field => !seen.Contains(field)))
            Error("$", $"{missing} missing.");
        if (seen.Except(DocumentFields).Any() is false)
            Error("$", "no value: a reference file holds at least one cited value besides year, jurisdiction and subject.");

        return new ReferenceDocument(_file, year, jurisdiction, subject, values.AsReadOnly(), lists);
    }

    // The year, jurisdiction or subject of the file, which must repeat its path.
    private void Header(JsonElement element, string path, string expected, Func<JsonElement, string?> read)
    {
        var value = read(element);
        if (value is null)
            Error(path, $"expected {expected}, the {path[2..]} of the path of the file, found {Describe(element)}.");
        else if (value != expected)
            Error(path, $"{value} does not match the path of the file, which gives {expected}.");
    }

    // A named value: a cited value, a group of named values or a list.
    private void Node(JsonElement element, string path, List<ReferenceValue> values, Dictionary<string, int> lists)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object when element.TryGetProperty("value", out _) || element.TryGetProperty("citation", out _):
                if (CitedValue(element, path) is { } cited)
                    values.Add(new ReferenceValue(path, cited));
                break;
            case JsonValueKind.Object:
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var property in element.EnumerateObject())
                {
                    var child = Child(path, property.Name);
                    if (!seen.Add(property.Name))
                        Error(child, "duplicate field.");
                    else if (IsName(property.Name, child))
                        Node(property.Value, child, values, lists);
                }

                if (seen.Count == 0)
                    Error(path, "empty object: a group holds at least one named value.");
                break;
            case JsonValueKind.Array:
                var index = 0;
                foreach (var item in element.EnumerateArray())
                    Node(item, $"{path}[{index++}]", values, lists);
                if (index == 0)
                    Error(path, "empty list: leave the field out instead.");
                lists.Add(path, index);
                break;
            case JsonValueKind.Number:
                Error(path, $"bare number {element.GetRawText()}: write it as a cited value {{ \"value\": {element.GetRawText()}, \"citation\": {{ ... }} }}.");
                break;
            case JsonValueKind.Null:
                Error(path, "null: leave the field out instead, as the ceiling of a bracket that has none.");
                break;
            default:
                Error(path, $"{Describe(element)}: every leaf of a reference file is a cited value {{ \"value\": <number>, \"citation\": {{ ... }} }}.");
                break;
        }
    }

    private CitedValue? CitedValue(JsonElement element, string path)
    {
        if (Fields(element, path, CitedValueFields) is not { } fields)
            return null;

        decimal? value = null;
        if (Get(fields, "value") is { } number)
        {
            if (number.ValueKind != JsonValueKind.Number)
                Error($"{path}.value", $"expected a number, found {Describe(number)}.");
            else if (!number.TryGetDecimal(out var parsed))
                Error($"{path}.value", $"{number.GetRawText()} does not fit a decimal.");
            else
                value = parsed;
        }

        var citation = Get(fields, "citation") is { } quoted ? Citation(quoted, $"{path}.citation") : null;
        return value is { } amount && citation is not null ? new CitedValue(amount, citation) : null;
    }

    private Citation? Citation(JsonElement element, string path)
    {
        if (Fields(element, path, CitationFields, CitationOptionalFields) is not { } fields)
            return null;

        var source = CitedSource(fields, path);
        var quote = Text(fields, "quote", path);
        var location = Text(fields, "location", path);
        var capture = Text(fields, "capture", path);
        var recordedOn = Date(fields, "recordedOn", path);
        var validUntil = fields.ContainsKey("validUntil") ? Date(fields, "validUntil", path) : null;
        var interpretation = Get(fields, "interpretation") is { } i ? Interpretation(i, $"{path}.interpretation") : null;
        var verification = Get(fields, "verification") is { } v ? Verification(v, $"{path}.verification") : null;
        if (source is null || quote is null || location is null || capture is null || recordedOn is null || interpretation is null
            || verification is null || (fields.ContainsKey("validUntil") && validUntil is null))
            return null;

        return Build(path, () => new Citation(source, quote, location, capture, recordedOn.Value, interpretation, verification, validUntil));
    }

    private Source? CitedSource(Dictionary<string, JsonElement> fields, string path)
    {
        if (Text(fields, "source", path) is not { } id)
            return null;
        if (_sourcesById.TryGetValue(id, out var source))
            return source;
        if (!_declaredSources.ContainsKey(id))
            Error($"{path}.source", $"unknown source '{id}': declare it in {ReferenceCatalog.SourcesFile}.");
        return null;
    }

    private Interpretation? Interpretation(JsonElement element, string path)
    {
        if (Fields(element, path, InterpretationFields) is not { } fields)
            return null;

        InterpretationLevel? level = null;
        if (Get(fields, "level") is { } number)
        {
            if (number.ValueKind == JsonValueKind.Number && number.TryGetInt32(out var parsed) && Enum.IsDefined((InterpretationLevel)parsed))
                level = (InterpretationLevel)parsed;
            else
                Error($"{path}.level", $"expected 1, 2 or 3, found {Describe(number)}.");
        }

        var justification = Text(fields, "justification", path);
        return level is null || justification is null ? null : Build(path, () => new Interpretation(level.Value, justification));
    }

    private Verification? Verification(JsonElement element, string path)
    {
        if (Fields(element, path, VerificationFields, VerificationOptionalFields) is not { } fields)
            return null;

        var status = Code(fields, "status", path, Statuses);
        var by = Code(fields, "by", path, Verifiers);
        var on = Date(fields, "on", path);
        var note = fields.ContainsKey("note") ? Text(fields, "note", path) : null;
        if (status is null || by is null || on is null || (fields.ContainsKey("note") && note is null))
            return null;

        return Build(path, () => new Verification(status.Value, by.Value, on.Value, note));
    }

    // The fields of an object, each refused when it is not one of those expected or comes twice, and the missing required ones
    // reported at the path of the object, such as "$.brackets[2].rate: citation missing".
    private Dictionary<string, JsonElement>? Fields(JsonElement element, string path, string[] required, string[]? optional = null)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            Error(path, $"expected an object, found {Describe(element)}.");
            return null;
        }

        var expected = optional is null ? required : [.. required, .. optional];
        var fields = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var property in element.EnumerateObject())
        {
            if (!expected.Contains(property.Name, StringComparer.Ordinal))
                Error(Child(path, property.Name), $"unknown field, expected {string.Join(", ", expected)}.");
            else if (!fields.TryAdd(property.Name, property.Value))
                Error(Child(path, property.Name), "duplicate field.");
        }

        foreach (var missing in required.Where(name => !fields.ContainsKey(name)))
            Error(path, $"{missing} missing.");

        return fields;
    }

    private static JsonElement? Get(Dictionary<string, JsonElement> fields, string name) =>
        fields.TryGetValue(name, out var element) ? element : null;

    private string? Text(Dictionary<string, JsonElement> fields, string name, string path)
    {
        if (Get(fields, name) is not { } element)
            return null;
        if (element.ValueKind == JsonValueKind.String)
            return element.GetString();

        Error($"{path}.{name}", $"expected a string, found {Describe(element)}.");
        return null;
    }

    private Uri? Url(Dictionary<string, JsonElement> fields, string path)
    {
        if (Text(fields, "url", path) is not { } text)
            return null;
        if (Uri.TryCreate(text, UriKind.Absolute, out var url))
            return url;

        Error($"{path}.url", $"'{text}' is not an absolute URL.");
        return null;
    }

    private DateOnly? Date(Dictionary<string, JsonElement> fields, string name, string path)
    {
        if (Text(fields, name, path) is not { } text)
            return null;
        if (DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;

        Error($"{path}.{name}", $"'{text}' is not a date yyyy-mm-dd.");
        return null;
    }

    private T? Code<T>(Dictionary<string, JsonElement> fields, string name, string path, Dictionary<string, T> codes) where T : struct
    {
        if (Text(fields, name, path) is not { } text)
            return null;
        if (codes.TryGetValue(text, out var code))
            return code;

        Error($"{path}.{name}", $"'{text}' is not one of {string.Join(", ", codes.Keys)}.");
        return null;
    }

    private T? Build<T>(string path, Func<T> build) where T : class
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

    private JsonElement? Parse(byte[] bytes)
    {
        try
        {
            using var document = JsonDocument.Parse(bytes);
            return document.RootElement.Clone();
        }
        catch (JsonException exception)
        {
            FileError($"invalid JSON: {exception.Message}");
            return null;
        }
    }

    private bool IsName(string name, string path)
    {
        if (ValueName().IsMatch(name))
            return true;

        Error(path, $"the name '{name}' is not camelCase letters and digits, such as basicPersonalAmount.");
        return false;
    }

    private void Error(string path, string message) => _errors.Add($"{_file}: {path}: {message}");

    private void FileError(string message) => _errors.Add($"{_file}: {message}");

    private static string Child(string path, string name) =>
        ValueName().IsMatch(name) ? $"{path}.{name}" : $"{path}['{name.Replace("'", "\\'")}']";

    private static string Describe(JsonElement element) =>
        element.ValueKind switch
        {
            JsonValueKind.Object => "an object",
            JsonValueKind.Array => "a list",
            JsonValueKind.String => $"the string {element.GetRawText()}",
            JsonValueKind.Number => $"the number {element.GetRawText()}",
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            _ => "null",
        };

    [GeneratedRegex("^data/(?<year>[0-9]{4})/(?<jurisdiction>[a-z]+)/(?<subject>[a-z0-9]+(-[a-z0-9]+)*)\\.json$")]
    private static partial Regex ReferenceFilePath();

    [GeneratedRegex("^[a-z][A-Za-z0-9]*$")]
    private static partial Regex ValueName();
}
