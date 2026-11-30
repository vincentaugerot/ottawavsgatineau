using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// A bracket of the duties paid on the transfer of a house (data/<year>/ontario/land-transfer-tax.json and
// data/<year>/gatineau/transfer-duties.json, $.brackets[]; task 5.18): the part of the base up to which it applies, null for the last
// bracket, and its rate.
public sealed record TransferTaxBracket
{
    public TransferTaxBracket(Money? upTo, Rate rate)
    {
        if (upTo is not null && upTo <= Money.Zero)
            throw new DomainException($"The ceiling of a bracket of transfer duties, {upTo}, is not above zero.");

        UpTo = upTo;
        Rate = rate ?? throw new DomainException("A bracket of transfer duties needs its rate.");
    }

    public Money? UpTo { get; }
    public Rate Rate { get; }

    // Refuses brackets that are not in their order: at least one, each ceiling above the one before, the last one alone without ceiling.
    public static void CheckSchedule(IReadOnlyList<TransferTaxBracket> brackets, string what)
    {
        if (brackets.Count == 0)
            throw new DomainException($"The {what} need at least one bracket.");
        for (var index = 0; index < brackets.Count; index++)
        {
            var last = index == brackets.Count - 1;
            if (last != (brackets[index].UpTo is null))
                throw new DomainException($"The bracket {index} of the {what} {(last ? "is the last one: it has no ceiling" : "has no ceiling, though it is not the last one")}.");
            if (index > 0 && !last && brackets[index].UpTo! <= brackets[index - 1].UpTo!)
                throw new DomainException($"The ceiling of the bracket {index} of the {what}, {brackets[index].UpTo}, is not above the one before, {brackets[index - 1].UpTo}.");
        }
    }

    // The duties on that base: each part of the base at the rate of its bracket, the exact sum rounded once to the cent, its half up.
    public static Money DutiesOn(IReadOnlyList<TransferTaxBracket> brackets, Money @base)
    {
        if (@base is null || @base < Money.Zero)
            throw new DomainException($"The base of transfer duties, {@base}, is missing or negative.");

        var duties = 0m;
        var floor = 0m;
        foreach (var bracket in brackets)
        {
            var ceiling = bracket.UpTo?.Amount ?? decimal.MaxValue;
            if (@base.Amount > floor)
                duties += (Math.Min(@base.Amount, ceiling) - floor) * bracket.Rate.Fraction;
            floor = ceiling;
        }

        return Money.RoundedToCentHalfUp(duties);
    }
}
