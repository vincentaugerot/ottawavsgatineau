namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario health premium of one year (data/<year>/ontario/income-tax.json, $.healthPremium): tiers with ascending thresholds on
// the taxable income, the premium given by the highest tier whose threshold the income exceeds, zero below the first (ON428, part C,
// line 89 and its grid; T4127, formula V2). Neither the tax reduction nor the low-income tax credit reduces it.
public sealed record OntarioHealthPremium
{
    public OntarioHealthPremium(IEnumerable<HealthPremiumTier> tiers)
    {
        var all = tiers?.ToArray() ?? throw new DomainException("The Ontario health premium needs its tiers.");
        if (all.Length == 0)
            throw new DomainException("The Ontario health premium needs one tier at least.");
        if (all.Any(tier => tier is null))
            throw new DomainException("A tier of the Ontario health premium is missing.");
        for (var index = 1; index < all.Length; index++)
        {
            if (all[index].Threshold <= all[index - 1].Threshold)
                throw new DomainException($"The threshold of the tier {index + 1} of the health premium, {all[index].Threshold}, is not above that of the tier below, {all[index - 1].Threshold}.");
        }

        Tiers = Array.AsReadOnly(all);
    }

    public IReadOnlyList<HealthPremiumTier> Tiers { get; }

    // The tier that gives the premium of this taxable income, null at or below the first threshold.
    public HealthPremiumTier? TierFor(Money taxableIncome)
    {
        if (taxableIncome is null || taxableIncome < Money.Zero)
            throw new DomainException($"The taxable income, {taxableIncome}, is missing or negative.");

        return Tiers.LastOrDefault(tier => tier.AppliesTo(taxableIncome));
    }

    public Money On(Money taxableIncome) => TierFor(taxableIncome)?.On(taxableIncome) ?? Money.Zero;

    public bool Equals(OntarioHealthPremium? other) => other is not null && Tiers.SequenceEqual(other.Tiers);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var tier in Tiers)
            hash.Add(tier);
        return hash.ToHashCode();
    }
}
