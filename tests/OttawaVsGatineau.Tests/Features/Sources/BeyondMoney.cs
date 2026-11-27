using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The points beyond money of data/beyond-money/<year>.json (data/README.md, "Au-delà de l'argent"; tasks 3.15 and 4.4), checked as the
// application cannot check them: the format of each file is that of BeyondMoneyCatalog, which the application reads at startup, and
// the quote of each citation must be in the text of its capture, which the application never embeds. Every error names the file and the
// JSON path at fault, and all the errors of all the files are gathered at once.
internal static class BeyondMoney
{
    public const string Folder = BeyondMoneyCatalog.Folder;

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

    // The files of data/beyond-money/ under the root of a clone, by their path in it, with their bytes: those the web project embeds.
    public static Dictionary<string, byte[]> FilesOf(string root) =>
        Files(root).ToDictionary(file => file, file => File.ReadAllBytes(Path.Combine(root, file)), StringComparer.Ordinal);

    // The errors of the format, file by file, then those of the captures of the files that the format accepts.
    public static IReadOnlyList<string> ErrorsOf(string root, ReferenceCatalog catalog, string capturesFolder)
    {
        var errors = new List<string>();
        var captures = new Dictionary<string, (string? Text, string? Error)>(StringComparer.Ordinal);
        foreach (var (file, bytes) in FilesOf(root))
        {
            BeyondMoneyCatalog points;
            try
            {
                points = BeyondMoneyCatalog.Load([new(file, bytes)], catalog);
            }
            catch (ReferenceDataException exception)
            {
                errors.AddRange(exception.Errors);
                continue;
            }

            foreach (var year in points.Years)
                CheckCaptures(file, points.Of(year), capturesFolder, captures, errors);
        }

        return errors;
    }

    private static void CheckCaptures(
        string file,
        IReadOnlyList<BeyondMoneyPoint> points,
        string capturesFolder,
        Dictionary<string, (string? Text, string? Error)> captures,
        List<string> errors)
    {
        for (var index = 0; index < points.Count; index++)
        {
            foreach (var (side, rule) in SidesOf(points[index]))
            {
                for (var position = 0; position < rule.Citations.Count; position++)
                {
                    var citation = rule.Citations[position];
                    var path = $"$.points[{index}].{side}.citations[{position}]";
                    if (!captures.TryGetValue(citation.Capture, out var captured))
                        captures[citation.Capture] = captured = CapturedCitations.Read(capturesFolder, citation.Capture);

                    if (captured.Error is not null)
                        errors.Add($"{file}: {path}.capture: {captured.Error}");
                    else if (!citation.IsQuotedIn(captured.Text!))
                        errors.Add(
                            $"{file}: {path}.quote: \"{citation.Quote}\" is not in data/captures/{citation.Capture}/text.txt, even with whitespace normalized: copy the exact text of the capture.");
                }
            }
        }
    }

    // The rules of a point under the field of their side in the file, in its order.
    private static IEnumerable<(string Side, BeyondMoneyRule Rule)> SidesOf(BeyondMoneyPoint point)
    {
        if (point.Ottawa is { } ottawa)
            yield return ("ottawa", ottawa);
        if (point.Gatineau is { } gatineau)
            yield return ("gatineau", gatineau);
        if (point.BothSides is { } bothSides)
            yield return ("bothSides", bothSides);
    }
}
