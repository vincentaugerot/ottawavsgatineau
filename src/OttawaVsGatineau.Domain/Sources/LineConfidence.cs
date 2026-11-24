namespace OttawaVsGatineau.Domain.Sources;

// The confidence of a line of the result, built from the cited values it uses (docs/architecture.md, D3): the weakest level of
// those values on the given day, the oldest day one of them was recorded, and every source they cite, once each, by id.
public sealed record LineConfidence
{
    public LineConfidence(IEnumerable<CitedValue> values, DateOnly today)
    {
        var cited = values?.ToArray() ?? throw new DomainException("The confidence of a line needs the values it uses.");
        if (cited.Length == 0)
            throw new DomainException("The confidence of a line needs at least one cited value.");
        if (cited.Any(value => value is null))
            throw new DomainException("The confidence of a line cannot be built from a missing value.");

        var sources = cited
            .Select(value => value.Citation.Source)
            .GroupBy(source => source.Id, StringComparer.Ordinal)
            .Select(group => group.Distinct().Count() == 1
                ? group.First()
                : throw new DomainException($"Two different sources share the id '{group.Key}'."))
            .OrderBy(source => source.Id, StringComparer.Ordinal)
            .ToArray();

        // ConfidenceLevel is ordered from the strongest to the weakest: the weakest level is the greatest.
        Level = cited.Max(value => value.ConfidenceOn(today));
        OldestRecordedOn = cited.Min(value => value.Citation.RecordedOn);
        Sources = Array.AsReadOnly(sources);
    }

    public ConfidenceLevel Level { get; }

    public DateOnly OldestRecordedOn { get; }

    // The sources of the line, each once, ordered by id.
    public IReadOnlyList<Source> Sources { get; }

    public bool Equals(LineConfidence? other) =>
        other is not null
        && Level == other.Level
        && OldestRecordedOn == other.OldestRecordedOn
        && Sources.SequenceEqual(other.Sources);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Level);
        hash.Add(OldestRecordedOn);
        foreach (var source in Sources)
            hash.Add(source);
        return hash.ToHashCode();
    }
}
