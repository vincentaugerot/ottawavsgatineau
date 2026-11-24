namespace OttawaVsGatineau.Domain.Taxation;

// One bracket of a progressive tax (data/<year>/<jurisdiction>/income-tax.json, $.brackets[n]): the rate of the income up to its
// ceiling, from the ceiling of the bracket below, or from zero for the first; the last bracket has no ceiling ("illimité").
public sealed record TaxBracket
{
    public TaxBracket(Money? upTo, Rate rate)
    {
        if (upTo is not null && upTo <= Money.Zero)
            throw new DomainException($"The ceiling of a tax bracket, {upTo}, is not positive.");

        UpTo = upTo;
        Rate = rate ?? throw new DomainException("A tax bracket needs its rate.");
    }

    // The highest income of the bracket, taxed at its rate; null for the last bracket, which has no ceiling.
    public Money? UpTo { get; }

    public Rate Rate { get; }

    public bool HasCeiling => UpTo is not null;
}
