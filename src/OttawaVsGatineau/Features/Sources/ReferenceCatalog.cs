using System.Reflection;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Features.Sources;

// The reference data of the application (docs/architecture.md, D1 and D6): the registry data/sources.json and the files
// data/<year>/<jurisdiction>/<subject>.json, embedded in this assembly, read and validated once at startup, then kept in memory as
// value objects of the domain. Every module reads its figures here, through its own public contract, and never from the database.
// The format is that of data/README.md. Load refuses data that break it with a ReferenceDataException that lists every error with
// its file and JSON path: AddSourcesModule loads it when the application starts (AddSingletonBuiltAtStart), so that it never starts
// with invalid data.
public sealed class ReferenceCatalog
{
    // The registry of the sources, which every citation names by its id.
    public const string SourcesFile = "data/sources.json";

    // The folder of the reference data in the repository, and the prefix of the name of each embedded resource.
    public const string DataFolder = "data/";

    private readonly Dictionary<string, Source> _sources;
    private readonly Dictionary<(int Year, Jurisdiction Jurisdiction, string Subject), ReferenceDocument> _documents;

    internal ReferenceCatalog(IReadOnlyList<Source> sources, IReadOnlyList<ReferenceDocument> documents, IReadOnlyDictionary<string, byte[]> files)
    {
        Sources = sources;
        Documents = documents;
        Files = Array.AsReadOnly(files.Keys.Order(StringComparer.Ordinal).ToArray());
        Edition = new ReferenceEdition(documents.Select(document => document.Year).Distinct(), ReferenceEdition.FingerprintOf(files));
        _sources = sources.ToDictionary(source => source.Id, StringComparer.Ordinal);
        _documents = documents.ToDictionary(document => (document.Year, document.Jurisdiction, document.Subject));
    }

    // The sources of the registry, in its order.
    public IReadOnlyList<Source> Sources { get; }

    // Every reference file other than the registry, in the ordinal order of their paths.
    public IReadOnlyList<ReferenceDocument> Documents { get; }

    // The path of every file read, the registry included, in ordinal order, such as data/2026/federal/income-tax.json.
    public IReadOnlyList<string> Files { get; }

    // The years present and the fingerprint of every file read.
    public ReferenceEdition Edition { get; }

    // The tax years that have at least one reference file, ascending.
    public IReadOnlyList<int> Years => Edition.Years;

    // The source of the registry with that id; a KeyNotFoundException when the registry has none.
    public Source Source(string id) =>
        _sources.GetValueOrDefault(id) ?? throw new KeyNotFoundException($"{SourcesFile}: no source '{id}'.");

    // The reference file of that year, jurisdiction and subject, such as (2026, Jurisdiction.Federal, "income-tax"); a
    // KeyNotFoundException that names the file when the data have none.
    public ReferenceDocument Document(int year, Jurisdiction jurisdiction, string subject) =>
        FindDocument(year, jurisdiction, subject)
        ?? throw new KeyNotFoundException(
            $"{PathOf(year, jurisdiction, subject)}: no such reference file (years present: {(Years.Count == 0 ? "none" : string.Join(", ", Years))}).");

    // The reference file of that year, jurisdiction and subject, or null when the data have none.
    public ReferenceDocument? FindDocument(int year, Jurisdiction jurisdiction, string subject) =>
        _documents.GetValueOrDefault((year, jurisdiction, subject));

    // The cited value at that JSON path of the reference file of that year, jurisdiction and subject, such as $.brackets[2].rate; a
    // KeyNotFoundException that names the file and the path when it is missing.
    public CitedValue Value(int year, Jurisdiction jurisdiction, string subject, string path) =>
        Document(year, jurisdiction, subject).Value(path);

    // The path of the reference file of that year, jurisdiction and subject: data/<year>/<jurisdiction>/<subject>.json.
    public static string PathOf(int year, Jurisdiction jurisdiction, string subject) =>
        $"{DataFolder}{year}/{ReferenceDataReader.NameOf(jurisdiction)}/{subject}.json";

    // Reads and validates the files, given by their path in the repository (data/sources.json, data/2026/federal/income-tax.json)
    // and their bytes. Throws a ReferenceDataException that lists every error of every file when one breaks the format.
    public static ReferenceCatalog Load(IEnumerable<KeyValuePair<string, byte[]>> files) =>
        ReferenceDataReader.Read(files.ToDictionary(file => file.Key, file => file.Value, StringComparer.Ordinal));

    // Reads and validates the reference data embedded in the web project (data/**/*.json, captures and reference cases left out).
    public static ReferenceCatalog LoadEmbedded() => Load(EmbeddedFiles(typeof(ReferenceCatalog).Assembly));

    // The embedded resources of the assembly under data/, by their path in the repository. The project names each one after its
    // path (LogicalName); MSBuild writes the folders with the separator of the machine that builds, so a backslash becomes a slash.
    internal static IReadOnlyDictionary<string, byte[]> EmbeddedFiles(Assembly assembly)
    {
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var name in assembly.GetManifestResourceNames())
        {
            var path = name.Replace('\\', '/');
            if (!path.StartsWith(DataFolder, StringComparison.Ordinal))
                continue;

            using var stream = assembly.GetManifestResourceStream(name)!;
            using var bytes = new MemoryStream();
            stream.CopyTo(bytes);
            files.Add(path, bytes.ToArray());
        }

        return files;
    }
}
