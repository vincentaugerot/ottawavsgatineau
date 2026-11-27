using System.Security.Cryptography;
using System.Text.Json;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// Checks every citation of a catalog against the captures of tools/capture (docs/architecture.md, D4): the capture it names exists,
// its text.txt still matches the textSha256 of its meta.json (a committed capture is never edited), and the quote is in that text
// once whitespace is normalized (Citation.IsQuotedIn). Each error names the file and the JSON path of the value, as the catalog does.
internal static class CapturedCitations
{
    public static IReadOnlyList<string> ErrorsOf(ReferenceCatalog catalog, string capturesFolder)
    {
        var texts = new Dictionary<string, (string? Text, string? Error)>(StringComparer.Ordinal);
        var errors = new List<string>();
        foreach (var document in catalog.Documents)
        {
            foreach (var (path, value) in document.Values)
            {
                var citation = value.Citation;
                if (!texts.TryGetValue(citation.Capture, out var capture))
                    texts[citation.Capture] = capture = Read(capturesFolder, citation.Capture);

                if (capture.Error is not null)
                    errors.Add($"{document.File}: {path}.citation.capture: {capture.Error}");
                else if (!citation.IsQuotedIn(capture.Text!))
                    errors.Add(
                        $"{document.File}: {path}.citation.quote: \"{citation.Quote}\" is not in data/captures/{citation.Capture}/text.txt, "
                        + "even with whitespace normalized: copy the exact text of the capture.");
            }
        }

        return errors;
    }

    // The text of a capture of data/captures/, or why it cannot prove a quote: no capture of that id, a meta.json that names
    // another one, or a text.txt edited since its capture (the points beyond money read their captures here too, BeyondMoney).
    public static (string? Text, string? Error) Read(string capturesFolder, string id)
    {
        var folder = Path.Combine(capturesFolder, id);
        var textFile = Path.Combine(folder, "text.txt");
        var metaFile = Path.Combine(folder, "meta.json");
        if (!File.Exists(textFile) || !File.Exists(metaFile))
            return (null, $"no capture '{id}' in data/captures/ (text.txt and meta.json): capture the source with tools/capture under this id.");

        var bytes = File.ReadAllBytes(textFile);
        using var meta = JsonDocument.Parse(File.ReadAllBytes(metaFile));
        var recordedId = meta.RootElement.TryGetProperty("id", out var idElement) ? idElement.GetString() : null;
        var recordedHash = meta.RootElement.TryGetProperty("textSha256", out var hashElement) ? hashElement.GetString() : null;
        if (recordedId != id)
            return (null, $"the meta.json of data/captures/{id}/ names the capture '{recordedId}': a capture is never moved nor renamed.");
        if (recordedHash != Convert.ToHexStringLower(SHA256.HashData(bytes)))
            return (null, $"the text.txt of data/captures/{id}/ no longer matches the textSha256 of its meta.json: a capture is never edited, capture the source again under a new id.");

        return (new System.Text.UTF8Encoding(false, true).GetString(bytes), null);
    }
}
