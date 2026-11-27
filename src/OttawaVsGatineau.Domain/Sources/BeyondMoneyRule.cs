namespace OttawaVsGatineau.Domain.Sources;

// The rule of one side of a point beyond money (data/beyond-money/<year>.json, task 3.15), or of both sides alike: its text, written by
// us in one or two sentences, and the citations that prove it, at least one, each with its source, its quote, its capture and the
// level it shows on a given day (Citation.ConfidenceOn). It never serves the calculation.
public sealed record BeyondMoneyRule
{
    public BeyondMoneyRule(string text, IEnumerable<Citation> citations)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("Text cannot be blank.");
        if (citations is null)
            throw new DomainException("Citations cannot be missing.");
        if (citations.Contains(default!))
            throw new DomainException("Citations cannot hold a missing value.");

        var list = citations.ToList().AsReadOnly();
        if (list.Count == 0)
            throw new DomainException($"The rule \"{text}\" needs at least one citation that proves it.");

        Text = text;
        Citations = list;
    }

    public string Text { get; }
    public IReadOnlyList<Citation> Citations { get; }

    // A record compares a list by reference: BeyondMoneyRule compares the elements of its lists, in their order, so that two
    // BeyondMoneyRule built from equal lists are equal.
    public bool Equals(BeyondMoneyRule? other) =>
        other is not null
        && Equals(Text, other.Text)
        && Citations.SequenceEqual(other.Citations);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Text);
        foreach (var item in Citations)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
