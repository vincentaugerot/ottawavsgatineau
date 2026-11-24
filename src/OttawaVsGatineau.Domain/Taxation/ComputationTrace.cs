namespace OttawaVsGatineau.Domain.Taxation;

// The trace of a calculation (docs/architecture.md, D5): its steps in the order they are computed, each line identifier once, which
// the tests compare line by line with the reference cases and the site shows in "Détail du calcul".
public sealed record ComputationTrace
{
    public static readonly ComputationTrace Empty = new([]);

    private readonly Dictionary<string, ComputationStep> _byLine;

    public ComputationTrace(IEnumerable<ComputationStep> steps)
    {
        var all = steps?.ToArray() ?? throw new DomainException("A trace needs its steps, even none.");
        if (all.Any(step => step is null))
            throw new DomainException("A step of a trace is missing.");
        if (all.GroupBy(step => step.LineId, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } repeated)
            throw new DomainException($"The line {repeated.Key} appears twice in a trace.");

        Steps = Array.AsReadOnly(all);
        _byLine = all.ToDictionary(step => step.LineId, StringComparer.Ordinal);
    }

    public IReadOnlyList<ComputationStep> Steps { get; }

    // The step of that line; a KeyNotFoundException that names the line when the trace has none.
    public ComputationStep Step(string lineId) =>
        FindStep(lineId) ?? throw new KeyNotFoundException($"The trace has no line {lineId}.");

    public ComputationStep? FindStep(string lineId) => _byLine.GetValueOrDefault(lineId);

    // This trace followed by the steps of another, such as the contributions to the CPP then the premium of EI.
    public ComputationTrace Then(ComputationTrace next)
    {
        ArgumentNullException.ThrowIfNull(next);
        return new ComputationTrace(Steps.Concat(next.Steps));
    }

    public bool Equals(ComputationTrace? other) => other is not null && Steps.SequenceEqual(other.Steps);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var step in Steps)
            hash.Add(step);
        return hash.ToHashCode();
    }
}
