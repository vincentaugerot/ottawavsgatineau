using System.Reflection;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Features.Sources;

// The points beyond money of data/beyond-money/<year>.json (data/README.md, "Au-delà de l'argent"; tasks 3.15 and 4.4): what changes
// from one side of the river to the other without being an amount, for the site to show with the level of each citation, which only
// the domain computes (Citation.ConfidenceOn, D3). A store apart from the reference catalog: the files are embedded under a logical
// name of their own, beyond-money/<year>.json, that ReferenceCatalog never reads, so that they stay out of the calculation and out of
// the fingerprint of the edition. Their citations name the sources of the registry of the catalog. Load refuses files that break the
// format with a ReferenceDataException that lists every error with its file and JSON path: AddSourcesModule loads them when the
// application starts (AddSingletonBuiltAtStart), so that it never starts with invalid points. Whether each quote is in its capture is
// checked by the tests, since the captures are never embedded.
public sealed class BeyondMoneyCatalog
{
    // The folder of the points in the repository: each file is data/beyond-money/<year>.json.
    public const string Folder = "data/beyond-money/";

    // The prefix of the logical name of each embedded file, beyond-money/<year>.json, outside the prefix data/ of the catalog.
    public const string ResourcePrefix = "beyond-money/";

    private readonly Dictionary<int, IReadOnlyList<BeyondMoneyPoint>> _points;

    internal BeyondMoneyCatalog(IReadOnlyDictionary<int, IReadOnlyList<BeyondMoneyPoint>> points)
    {
        _points = points.ToDictionary(entry => entry.Key, entry => entry.Value);
        Years = Array.AsReadOnly(points.Keys.Order().ToArray());
    }

    // The years that have a file of points, ascending.
    public IReadOnlyList<int> Years { get; }

    // The points of the year, in the order of their file; a KeyNotFoundException that names the file when the year has none.
    public IReadOnlyList<BeyondMoneyPoint> Of(int year) =>
        _points.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException(
            $"{PathOf(year)}: no such file of points beyond money (years present: {(Years.Count == 0 ? "none" : string.Join(", ", Years))}).");

    // The path of the file of the year in the repository: data/beyond-money/<year>.json.
    public static string PathOf(int year) => $"{Folder}{year}.json";

    // Reads and validates the files, given by their path in the repository (data/beyond-money/2026.json) and their bytes, whose
    // citations name the sources of the catalog. Throws a ReferenceDataException that lists every error of every file when one breaks
    // the format.
    public static BeyondMoneyCatalog Load(IEnumerable<KeyValuePair<string, byte[]>> files, ReferenceCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(catalog);
        return BeyondMoneyReader.Read(files.ToDictionary(file => file.Key, file => file.Value, StringComparer.Ordinal), catalog);
    }

    // Reads and validates the points embedded in the web project, whose citations name the sources of the catalog.
    public static BeyondMoneyCatalog LoadEmbedded(ReferenceCatalog catalog) => Load(EmbeddedFiles(typeof(BeyondMoneyCatalog).Assembly), catalog);

    // The embedded resources of the assembly under beyond-money/, by their path in the repository (data/beyond-money/<year>.json).
    // MSBuild writes the folders with the separator of the machine that builds, so a backslash becomes a slash.
    internal static IReadOnlyDictionary<string, byte[]> EmbeddedFiles(Assembly assembly)
    {
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var name in assembly.GetManifestResourceNames())
        {
            var path = name.Replace('\\', '/');
            if (!path.StartsWith(ResourcePrefix, StringComparison.Ordinal))
                continue;

            using var stream = assembly.GetManifestResourceStream(name)!;
            using var bytes = new MemoryStream();
            stream.CopyTo(bytes);
            files.Add($"{ReferenceCatalog.DataFolder}{path}", bytes.ToArray());
        }

        return files;
    }
}
