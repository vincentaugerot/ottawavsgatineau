using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The refundable tax credit of Quebec for the access to property of a first home, announced by the information bulletin 2026-2 and not
// yet law (data/<year>/quebec/home-buyers.json, $.propertyAccessCredit; task 5.18): all of the transfer duties up to a first amount, a
// share of the next ones up to a second amount, less a rate of the base of the duties above a threshold.
public sealed record PropertyAccessCredit
{
    public PropertyAccessCredit(Money fullRefundUpTo, Money partialRefundAmount, Rate partialRefundRate, Money reductionThreshold, Rate reductionRate)
    {
        foreach (var (amount, what) in new[] { (fullRefundUpTo, "amount of the duties refunded in full"), (partialRefundAmount, "amount of the duties refunded in part"), (reductionThreshold, "threshold of the reduction") })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {what} of the credit for the access to property, {amount}, is missing or negative.");
        }

        FullRefundUpTo = fullRefundUpTo;
        PartialRefundAmount = partialRefundAmount;
        PartialRefundRate = partialRefundRate ?? throw new DomainException("The credit for the access to property needs the rate of the duties refunded in part.");
        ReductionThreshold = reductionThreshold;
        ReductionRate = reductionRate ?? throw new DomainException("The credit for the access to property needs its reduction rate.");
    }

    public Money FullRefundUpTo { get; }
    public Money PartialRefundAmount { get; }
    public Rate PartialRefundRate { get; }
    public Money ReductionThreshold { get; }
    public Rate ReductionRate { get; }

    // The credit of a first home whose transfer duties on that base are those: the exact amount, never negative, rounded once to the
    // cent, its half up.
    public Money For(Money duties, Money @base)
    {
        if (duties is null || duties < Money.Zero || @base is null || @base < Money.Zero)
            throw new DomainException($"The duties, {duties}, and their base, {@base}, of the credit for the access to property are missing or negative.");

        var full = Math.Min(duties.Amount, FullRefundUpTo.Amount);
        var partial = Math.Min(Math.Max(duties.Amount - FullRefundUpTo.Amount, 0m), PartialRefundAmount.Amount) * PartialRefundRate.Fraction;
        var reduction = Math.Max(@base.Amount - ReductionThreshold.Amount, 0m) * ReductionRate.Fraction;
        return Money.RoundedToCentHalfUp(Math.Max(full + partial - reduction, 0m));
    }
}
