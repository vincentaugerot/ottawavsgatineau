namespace OttawaVsGatineau.Domain.Taxation;

// One tier of the Ontario health premium (data/<year>/ontario/income-tax.json, $.healthPremium[n]): for a taxable income above its
// threshold, its base plus its rate of the income above the threshold, never above its maximum (ON428, part C, line 89 and its
// grid; T4127, formula V2). The first tier has no base: zero.
public sealed record HealthPremiumTier
{
    public HealthPremiumTier(Money threshold, Money @base, Rate rate, Money maximum)
    {
        if (threshold is null || threshold < Money.Zero)
            throw new DomainException($"The threshold of a tier of the health premium, {threshold}, is missing or negative.");
        if (@base is null || @base < Money.Zero)
            throw new DomainException($"The base of the tier of the health premium above {threshold}, {@base}, is missing or negative.");
        if (maximum is null || maximum < @base)
            throw new DomainException($"The maximum of the tier of the health premium above {threshold}, {maximum}, is missing or below its base, {@base}.");

        Threshold = threshold;
        Base = @base;
        Rate = rate ?? throw new DomainException($"The tier of the health premium above {threshold} needs its rate.");
        Maximum = maximum;
    }

    public Money Threshold { get; }

    public Money Base { get; }

    public Rate Rate { get; }

    public Money Maximum { get; }

    // Whether this tier applies to the taxable income: strictly above its threshold, as the grid of the ON428 reads ("plus de").
    public bool AppliesTo(Money taxableIncome) => taxableIncome > Threshold;

    // The lesser of the maximum and the base plus the rate of the income above the threshold, rounded to the cent.
    public Money On(Money taxableIncome)
    {
        if (taxableIncome is null || !AppliesTo(taxableIncome))
            throw new DomainException($"The tier of the health premium above {Threshold} does not apply to the taxable income {taxableIncome}.");

        return Money.Min(Maximum, Base + Rate.Of(taxableIncome - Threshold));
    }
}
