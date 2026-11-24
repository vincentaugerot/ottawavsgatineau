namespace OttawaVsGatineau.Domain.Taxation;

// The brackets of a progressive tax, in ascending order (data/<year>/<jurisdiction>/income-tax.json, $.brackets): each one taxes the
// income between the ceiling of the bracket below and its own at its rate, and the last one, without ceiling, every income above.
public sealed record BracketSchedule
{
    public BracketSchedule(IEnumerable<TaxBracket> brackets)
    {
        var all = brackets?.ToArray() ?? throw new DomainException("A schedule of tax brackets needs its brackets.");
        if (all.Length == 0)
            throw new DomainException("A schedule of tax brackets needs one bracket at least.");
        if (all.Any(bracket => bracket is null))
            throw new DomainException("A bracket of a schedule of tax brackets is missing.");
        if (all[^1].HasCeiling)
            throw new DomainException($"The last tax bracket has a ceiling, {all[^1].UpTo}: it must have none, so that every income has its bracket.");
        for (var index = 0; index < all.Length - 1; index++)
        {
            if (!all[index].HasCeiling)
                throw new DomainException($"The tax bracket {index + 1} has no ceiling: only the last one may have none.");
            if (index > 0 && all[index].UpTo! <= all[index - 1].UpTo!)
                throw new DomainException($"The ceiling of the tax bracket {index + 1}, {all[index].UpTo}, is not above that of the bracket below, {all[index - 1].UpTo}.");
        }

        Brackets = Array.AsReadOnly(all);
    }

    public IReadOnlyList<TaxBracket> Brackets { get; }

    // The tax on this taxable income as the column of part A of the T1 and of the ON428 computes it: the constant of the column, the
    // exact tax of the brackets below rounded to the cent, plus the income above the ceiling of the bracket below at the rate of the
    // bracket, rounded to the cent (data/reference-cases/README.md, rounding rules). An income equal to a ceiling is in that bracket.
    public Money TaxOn(Money taxableIncome)
    {
        if (taxableIncome is null || taxableIncome < Money.Zero)
            throw new DomainException($"The taxable income, {taxableIncome}, is missing or negative.");

        var floor = Money.Zero;
        var taxBelow = 0m;
        foreach (var bracket in Brackets)
        {
            if (bracket.UpTo is not { } ceiling || taxableIncome <= ceiling)
                return Money.RoundedToCentHalfUp(taxBelow) + bracket.Rate.Of(taxableIncome - floor);

            taxBelow += (ceiling - floor).Amount * bracket.Rate.Fraction;
            floor = ceiling;
        }

        throw new InvalidOperationException("The last tax bracket has no ceiling: unreachable.");
    }

    public bool Equals(BracketSchedule? other) => other is not null && Brackets.SequenceEqual(other.Brackets);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var bracket in Brackets)
            hash.Add(bracket);
        return hash.ToHashCode();
    }
}
