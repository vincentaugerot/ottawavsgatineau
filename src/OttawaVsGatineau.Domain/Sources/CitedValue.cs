namespace OttawaVsGatineau.Domain.Sources;

// A number the calculation uses, never bare: its value and the citation it comes from (docs/architecture.md, D1 and D3).
public sealed record CitedValue
{
    public CitedValue(decimal value, Citation citation)
    {
        if (citation is null)
            throw new DomainException($"The value {value} needs its citation.");

        Value = value;
        Citation = citation;
    }

    public decimal Value { get; }

    public Citation Citation { get; }

    public ConfidenceLevel ConfidenceOn(DateOnly today) => Citation.ConfidenceOn(today);
}
