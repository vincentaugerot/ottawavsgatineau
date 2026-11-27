using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The points beyond money of data/beyond-money/<year>.json (data/README.md, "Au-delà de l'argent"; task 3.15): what changes from one
// side of the river to the other without being an amount, for the site to show, outside the calculation and outside the catalog. Each
// point says the rule of each side, or of both, in a text of ours, and proves it with citations of the format of data/README.md, built
// as the domain builds them (Citation), whose quote must be in the text of its capture. Every error names the file and the JSON path at
// fault, and all the errors of all the files are gathered at once.
internal static partial class BeyondMoney
{
    public const string Folder = "data/beyond-money/";

    private static readonly string[] FileFields = ["year", "points"];
    private static readonly string[] PointFields = ["id", "title", "recordedOn", "newcomer"];
    private static readonly string[] PointSides = ["ottawa", "gatineau", "bothSides"];
    private static readonly string[] SideFields = ["rule", "citations"];
    private static readonly string[] CitationFields = ["source", "quote", "location", "capture", "recordedOn", "interpretation", "verification"];
    private static readonly string[] CitationOptionalFields = ["validUntil"];
    private static readonly string[] InterpretationFields = ["level", "justification"];
    private static readonly string[] VerificationFields = ["status", "by", "on"];
    private static readonly string[] VerificationOptionalFields = ["note"];

    // The files of data/beyond-money/ under the root of a clone, by their path in it.
    public static IReadOnlyList<string> Files(string root)
    {
        var folder = Path.Combine(root, Folder);
        return Directory.Exists(folder)
            ? [.. Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Select(file => Path.GetRelativePath(root, file).Replace('\\', '/'))
                .Order(StringComparer.Ordinal)]
            : [];
    }

    public static IReadOnlyList<string> ErrorsOf(string root, ReferenceCatalog catalog, string capturesFolder)
    {
        var errors = new List<string>();
        foreach (var file in Files(root))
            new Checker(file, catalog, capturesFolder, errors).Check(File.ReadAllBytes(Path.Combine(root, file)));

        return errors;
    }

    private sealed class Checker(string file, ReferenceCatalog catalog, string capturesFolder, List<string> errors)
    {
        private readonly HashSet<string> _ids = new(StringComparer.Ordinal);

        private readonly Dictionary<string, (string? Text, string? Error)> _captures = new(StringComparer.Ordinal);

        public void Check(byte[] bytes)
        {
            var name = FileName().Match(file);
            if (!name.Success)
            {
                Error("", $"a file of {Folder} is {Folder}<year>.json, its tax year in four digits.");
                return;
            }

            JsonDocument document;
            try
            {
                document = JsonDocument.Parse(bytes);
            }
            catch (JsonException exception)
            {
                Error("", $"invalid JSON: {exception.Message}");
                return;
            }

            using (document)
            {
                if (Fields(document.RootElement, "$", FileFields, []) is not { } fields)
                    return;

                if (fields["year"].ValueKind != JsonValueKind.Number || !fields["year"].TryGetInt32(out var year)
                    || year.ToString(CultureInfo.InvariantCulture) != name.Groups["year"].Value)
                    Error("$.year", $"the year of the file, {name.Groups["year"].Value}, as a number.");

                if (NonEmptyArray(fields["points"], "$.points") is { } points)
                {
                    for (var index = 0; index < points.Count; index++)
                        Point(points[index], $"$.points[{index}]");
                }
            }
        }

        private void Point(JsonElement element, string path)
        {
            if (Fields(element, path, PointFields, PointSides) is not { } fields)
                return;

            if (Text(fields["id"], $"{path}.id") is { } id)
            {
                if (!PointId().IsMatch(id))
                    Error($"{path}.id", $"'{id}' is not words in lowercase letters and digits separated by a hyphen.");
                else if (!_ids.Add(id))
                    Error($"{path}.id", $"'{id}' is already the id of another point of the file.");
            }

            Text(fields["title"], $"{path}.title");
            Date(fields["recordedOn"], $"{path}.recordedOn");
            Text(fields["newcomer"], $"{path}.newcomer");

            var bothSides = fields.ContainsKey("bothSides");
            var sides = PointSides.Where(fields.ContainsKey).ToList();
            if (bothSides ? sides.Count != 1 : sides.Count != 2)
            {
                Error(path, "a point has the rule of each side, ottawa and gatineau, or a rule alike on both sides, bothSides alone.");
                return;
            }

            foreach (var side in sides)
                Side(fields[side], $"{path}.{side}");
        }

        private void Side(JsonElement element, string path)
        {
            if (Fields(element, path, SideFields, []) is not { } fields)
                return;

            Text(fields["rule"], $"{path}.rule");
            if (NonEmptyArray(fields["citations"], $"{path}.citations") is { } citations)
            {
                for (var index = 0; index < citations.Count; index++)
                    Citation(citations[index], $"{path}.citations[{index}]");
            }
        }

        private void Citation(JsonElement element, string path)
        {
            if (Fields(element, path, CitationFields, CitationOptionalFields) is not { } fields)
                return;

            var sourceId = Text(fields["source"], $"{path}.source");
            var source = sourceId is null ? null : catalog.Sources.FirstOrDefault(candidate => candidate.Id == sourceId);
            if (sourceId is not null && source is null)
                Error($"{path}.source", $"unknown source '{sourceId}': declare it in data/sources.json.");

            var quote = Text(fields["quote"], $"{path}.quote");
            var location = Text(fields["location"], $"{path}.location");
            var capture = Text(fields["capture"], $"{path}.capture");
            var recordedOn = Date(fields["recordedOn"], $"{path}.recordedOn");
            var validUntil = fields.TryGetValue("validUntil", out var until) ? Date(until, $"{path}.validUntil") : null;
            var interpretation = Interpretation(fields["interpretation"], $"{path}.interpretation");
            var verification = Verification(fields["verification"], $"{path}.verification");
            if (source is null || quote is null || location is null || capture is null || recordedOn is null || interpretation is null
                || verification is null || (fields.ContainsKey("validUntil") && validUntil is null))
                return;

            Citation citation;
            try
            {
                citation = new Citation(source, quote, location, capture, recordedOn.Value, interpretation, verification, validUntil);
            }
            catch (DomainException exception)
            {
                Error(path, exception.Message);
                return;
            }

            if (!_captures.TryGetValue(capture, out var captured))
                _captures[capture] = captured = CapturedCitations.Read(capturesFolder, capture);

            if (captured.Error is not null)
                Error($"{path}.capture", captured.Error);
            else if (!citation.IsQuotedIn(captured.Text!))
                Error($"{path}.quote", $"\"{quote}\" is not in data/captures/{capture}/text.txt, even with whitespace normalized: copy the exact text of the capture.");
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
                Error($"{path}.by", $"'{byCode}' is none of agent, maintainer.");

            var on = Date(fields["on"], $"{path}.on");
            var note = fields.TryGetValue("note", out var noted) ? Text(noted, $"{path}.note", allowBlank: true) : null;
            if (status is null || by is null || on is null || (fields.ContainsKey("note") && note is null))
                return null;

            return Build(path, () => new Verification(status.Value, by.Value, on.Value, note));
        }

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
                    Error(Child(path, property.Name), "unknown field.");
                    valid = false;
                }
                else if (!fields.TryAdd(property.Name, property.Value))
                {
                    Error(Child(path, property.Name), "field written twice.");
                    valid = false;
                }
            }

            foreach (var name in required.Where(name => !fields.ContainsKey(name)))
            {
                Error(Child(path, name), "missing.");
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

        // A text of the file; never an em dash, which the project writes nowhere (AGENTS.md).
        private string? Text(JsonElement element, string path, bool allowBlank = false)
        {
            if (element.ValueKind != JsonValueKind.String || (!allowBlank && string.IsNullOrWhiteSpace(element.GetString())))
            {
                Error(path, "a text that is not blank is expected.");
                return null;
            }

            var text = element.GetString()!;
            if (text.Contains('—', StringComparison.Ordinal))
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
            errors.Add(path.Length == 0 ? $"{file}: {message}" : $"{file}: {path}: {message}");

        private static string Child(string path, string name) => $"{path}.{name}";
    }

    [GeneratedRegex(@"^data/beyond-money/(?<year>\d{4})\.json$")]
    private static partial Regex FileName();

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex PointId();
}
