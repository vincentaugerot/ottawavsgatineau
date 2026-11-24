using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Features.Sources;

// One reference file, data/<year>/<jurisdiction>/<subject>.json, read by ReferenceCatalog: its cited values by their JSON path,
// such as $.brackets[2].rate, in the order of the file. Each module translates the documents it reads into the value objects of its
// domain, in its own public contract.
public sealed class ReferenceDocument
{
    private readonly Dictionary<string, CitedValue> _values;
    private readonly Dictionary<string, int> _lists;

    internal ReferenceDocument(
        string file,
        int year,
        Jurisdiction jurisdiction,
        string subject,
        IReadOnlyList<ReferenceValue> values,
        IReadOnlyDictionary<string, int> lists)
    {
        File = file;
        Year = year;
        Jurisdiction = jurisdiction;
        Subject = subject;
        Values = values;
        _values = values.ToDictionary(value => value.Path, value => value.Value, StringComparer.Ordinal);
        _lists = new Dictionary<string, int>(lists, StringComparer.Ordinal);
    }

    // The path of the file in the repository, such as data/2026/federal/income-tax.json.
    public string File { get; }

    public int Year { get; }

    public Jurisdiction Jurisdiction { get; }

    // The name of the file without its extension, such as income-tax.
    public string Subject { get; }

    // Every cited value of the file, in its order.
    public IReadOnlyList<ReferenceValue> Values { get; }

    // The cited value at that path, such as $.brackets[2].rate; a KeyNotFoundException that names the file and the path when the
    // file has none there.
    public CitedValue Value(string path) =>
        FindValue(path) ?? throw new KeyNotFoundException($"{File}: {path}: no cited value at this path.");

    // The cited value at that path, or null when the file has none there, such as the ceiling of a bracket that has none.
    public CitedValue? FindValue(string path) => _values.GetValueOrDefault(path);

    // The number of items of the list at that path, such as $.brackets; a KeyNotFoundException that names the file and the path when
    // the file has no list there.
    public int Count(string path) =>
        _lists.TryGetValue(path, out var count) ? count : throw new KeyNotFoundException($"{File}: {path}: no list at this path.");
}
