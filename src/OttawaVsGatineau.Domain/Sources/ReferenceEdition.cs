using System.Security.Cryptography;
using System.Text;

namespace OttawaVsGatineau.Domain.Sources;

// The edition of the reference data the application serves (docs/architecture.md, D6 and D7): the tax years present, in ascending
// order, and the SHA-256 fingerprint of every embedded file of data/, which changes as soon as one byte of one file does.
public sealed record ReferenceEdition
{
    public const int FirstYear = 2000;

    public const int LastYear = 2099;

    public ReferenceEdition(IEnumerable<int> years, string fingerprint)
    {
        var present = years?.ToArray() ?? throw new DomainException("A reference edition needs its years, even none.");
        foreach (var year in present.Where(year => year is < FirstYear or > LastYear))
            throw new DomainException($"The year {year} of a reference edition is not between {FirstYear} and {LastYear}.");
        if (present.GroupBy(year => year).FirstOrDefault(group => group.Count() > 1) is { } repeated)
            throw new DomainException($"The year {repeated.Key} appears twice in a reference edition.");
        if (fingerprint is null || fingerprint.Length != 64 || !fingerprint.All(char.IsAsciiHexDigitLower))
            throw new DomainException($"The fingerprint '{fingerprint}' of a reference edition is not a SHA-256 in 64 lowercase hexadecimal digits.");

        Years = Array.AsReadOnly(present.Order().ToArray());
        Fingerprint = fingerprint;
    }

    // The tax years present, ascending.
    public IReadOnlyList<int> Years { get; }

    // The SHA-256 of the files of the edition, from FingerprintOf.
    public string Fingerprint { get; }

    // The SHA-256 of a set of files, given by their path relative to the repository, such as data/sources.json, and their bytes.
    // It hashes the manifest that sha256sum writes for them in the ordinal order of their paths, one line
    // "<sha256 of the file>  <path>\n" per file, so that the same command recomputes it from a clone (data/README.md):
    // find data -name '*.json' -not -path 'data/captures/*' -not -path 'data/reference-cases/*' | LC_ALL=C sort | xargs sha256sum | sha256sum
    public static string FingerprintOf(IEnumerable<KeyValuePair<string, byte[]>> files)
    {
        var entries = files?.ToArray() ?? throw new DomainException("The fingerprint of a reference edition needs its files.");
        if (entries.Length == 0)
            throw new DomainException("The fingerprint of a reference edition needs at least one file.");
        foreach (var file in entries)
        {
            if (string.IsNullOrWhiteSpace(file.Key) || file.Key.StartsWith('/') || file.Key.Contains('\\') || file.Key.Contains('\n'))
                throw new DomainException($"The path '{file.Key}' of a file of a reference edition is not a relative path with forward slashes.");
            if (file.Value is null)
                throw new DomainException($"The file '{file.Key}' of a reference edition needs its bytes.");
        }

        if (entries.GroupBy(file => file.Key, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } repeated)
            throw new DomainException($"The file '{repeated.Key}' appears twice in a reference edition.");

        var manifest = new StringBuilder();
        foreach (var file in entries.OrderBy(file => file.Key, StringComparer.Ordinal))
            manifest.Append(Hex(SHA256.HashData(file.Value))).Append("  ").Append(file.Key).Append('\n');

        return Hex(SHA256.HashData(Encoding.UTF8.GetBytes(manifest.ToString())));
    }

    public bool Equals(ReferenceEdition? other) =>
        other is not null && Fingerprint == other.Fingerprint && Years.SequenceEqual(other.Years);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Fingerprint);
        foreach (var year in Years)
            hash.Add(year);
        return hash.ToHashCode();
    }

    private static string Hex(byte[] bytes) => Convert.ToHexStringLower(bytes);
}
