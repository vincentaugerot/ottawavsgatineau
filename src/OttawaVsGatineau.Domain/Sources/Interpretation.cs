namespace OttawaVsGatineau.Domain.Sources;

// How a cited value was read from its source: its level (1 to 3) and the sentence that justifies it (docs/architecture.md, D3).
public sealed record Interpretation
{
    public Interpretation(InterpretationLevel level, string justification)
    {
        if (!Enum.IsDefined(level))
            throw new DomainException($"The interpretation level {(int)level} is not 1, 2 or 3.");
        if (string.IsNullOrWhiteSpace(justification))
            throw new DomainException("An interpretation needs a justification.");

        Level = level;
        Justification = justification;
    }

    public InterpretationLevel Level { get; }

    public string Justification { get; }
}
