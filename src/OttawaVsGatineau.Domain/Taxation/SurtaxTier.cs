namespace OttawaVsGatineau.Domain.Taxation;

// One tier of the Ontario surtax (data/<year>/ontario/income-tax.json, $.surtax[n]): the rate of the part of the basic Ontario tax
// above its threshold (ON428, part C, lines 66 and 67; T4127, formula V1).
public sealed record SurtaxTier
{
    public SurtaxTier(Money threshold, Rate rate)
    {
        if (threshold is null || threshold < Money.Zero)
            throw new DomainException($"The threshold of a tier of the surtax, {threshold}, is missing or negative.");

        Threshold = threshold;
        Rate = rate ?? throw new DomainException("A tier of the surtax needs its rate.");
    }

    public Money Threshold { get; }

    public Rate Rate { get; }

    // The rate of the part of the tax above the threshold, never negative, rounded to the cent.
    public Money On(Money tax)
    {
        ArgumentNullException.ThrowIfNull(tax);
        return Rate.Of((tax - Threshold).AtLeastZero());
    }
}
