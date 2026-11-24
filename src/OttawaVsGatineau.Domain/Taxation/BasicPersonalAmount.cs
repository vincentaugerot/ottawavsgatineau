namespace OttawaVsGatineau.Domain.Taxation;

// The federal basic personal amount of one year (data/<year>/federal/income-tax.json, $.basicPersonalAmount): its maximum up to a
// net income, its minimum from a higher one, and the straight line between both (T4127, page 9, formula of the BPAF; federal
// worksheet of the T1, line 30000).
public sealed record BasicPersonalAmount
{
    public BasicPersonalAmount(Money maximum, Money minimum, Money reductionStartsAbove, Money reductionEndsAt)
    {
        if (maximum is null || minimum is null || reductionStartsAbove is null || reductionEndsAt is null)
            throw new DomainException("The basic personal amount needs its maximum, its minimum and both thresholds of its reduction.");
        if (minimum < Money.Zero)
            throw new DomainException($"The minimum of the basic personal amount, {minimum}, is negative.");
        if (minimum > maximum)
            throw new DomainException($"The minimum of the basic personal amount, {minimum}, is above its maximum, {maximum}.");
        if (reductionStartsAbove < Money.Zero)
            throw new DomainException($"The net income above which the basic personal amount is reduced, {reductionStartsAbove}, is negative.");
        if (reductionEndsAt <= reductionStartsAbove)
            throw new DomainException($"The net income at which the reduction of the basic personal amount ends, {reductionEndsAt}, is not above the one where it starts, {reductionStartsAbove}.");

        Maximum = maximum;
        Minimum = minimum;
        ReductionStartsAbove = reductionStartsAbove;
        ReductionEndsAt = reductionEndsAt;
    }

    public Money Maximum { get; }

    public Money Minimum { get; }

    public Money ReductionStartsAbove { get; }

    public Money ReductionEndsAt { get; }

    // Whether the amount is reduced for this net income, which the federal worksheet of the T1 then computes.
    public bool IsReducedFor(Money netIncome) => netIncome > ReductionStartsAbove;

    // The amount for this net income: the maximum up to the start of the reduction, the minimum from its end, and between both the
    // maximum less the share of the gap between maximum and minimum that the income above the start is of the width of the reduction,
    // the division never rounded, the result rounded to the cent (T4127, page 9).
    public Money For(Money netIncome)
    {
        if (netIncome is null)
            throw new DomainException("The basic personal amount needs the net income.");
        if (!IsReducedFor(netIncome))
            return Maximum;
        if (netIncome >= ReductionEndsAt)
            return Minimum;

        var share = (netIncome - ReductionStartsAbove).Amount / (ReductionEndsAt - ReductionStartsAbove).Amount;
        return Money.RoundedToCentHalfUp(Maximum.Amount - share * (Maximum - Minimum).Amount);
    }
}
