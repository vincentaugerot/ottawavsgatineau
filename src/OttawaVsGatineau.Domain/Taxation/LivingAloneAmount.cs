namespace OttawaVsGatineau.Domain.Taxation;

// The amount for a person living alone of the Quebec income tax (data/<year>/quebec/income-tax.json, $.livingAloneAmount): its base
// amount, reduced by a rate of the family income above a threshold (schedule B of the TP-1, part B, then line 361).
public sealed record LivingAloneAmount
{
    public LivingAloneAmount(Money amount, Money reductionThreshold, Rate reductionRate)
    {
        if (amount is null || amount < Money.Zero)
            throw new DomainException($"The amount for a person living alone, {amount}, is missing or negative.");
        if (reductionThreshold is null || reductionThreshold < Money.Zero)
            throw new DomainException($"The reduction threshold of the amount for a person living alone, {reductionThreshold}, is missing or negative.");

        Amount = amount;
        ReductionThreshold = reductionThreshold;
        ReductionRate = reductionRate ?? throw new DomainException("The amount for a person living alone needs the rate of its reduction.");
    }

    public Money Amount { get; }

    public Money ReductionThreshold { get; }

    public Rate ReductionRate { get; }

    // The reduction for this family income, the net income of a person without spouse (schedule B, part B, line 31): the rate of the
    // income above the threshold, never negative. It may exceed the amount.
    public Money ReductionFor(Money familyIncome)
    {
        ArgumentNullException.ThrowIfNull(familyIncome);
        return ReductionRate.Of((familyIncome - ReductionThreshold).AtLeastZero());
    }

    // The amount for this family income (schedule B, part B, line 32): the amount less the reduction, never negative.
    public Money For(Money familyIncome) => (Amount - ReductionFor(familyIncome)).AtLeastZero();
}
