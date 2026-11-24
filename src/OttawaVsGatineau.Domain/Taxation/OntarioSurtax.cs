namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario surtax of one year (data/<year>/ontario/income-tax.json, $.surtax): tiers with ascending thresholds, cumulative, each
// taxing at its rate the part of the basic Ontario tax above its threshold (ON428, part C, lines 66 to 68; T4127, formula V1).
public sealed record OntarioSurtax
{
    public OntarioSurtax(IEnumerable<SurtaxTier> tiers)
    {
        var all = tiers?.ToArray() ?? throw new DomainException("The Ontario surtax needs its tiers.");
        if (all.Length == 0)
            throw new DomainException("The Ontario surtax needs one tier at least.");
        if (all.Any(tier => tier is null))
            throw new DomainException("A tier of the Ontario surtax is missing.");
        for (var index = 1; index < all.Length; index++)
        {
            if (all[index].Threshold <= all[index - 1].Threshold)
                throw new DomainException($"The threshold of the tier {index + 1} of the surtax, {all[index].Threshold}, is not above that of the tier below, {all[index - 1].Threshold}.");
        }

        Tiers = Array.AsReadOnly(all);
    }

    public IReadOnlyList<SurtaxTier> Tiers { get; }

    // The surtax on the basic Ontario tax after the non-refundable credits (line 65): the sum of each tier, each rounded to the cent
    // as each line of the ON428 is.
    public Money On(Money basicTax)
    {
        if (basicTax is null || basicTax < Money.Zero)
            throw new DomainException($"The basic Ontario tax, {basicTax}, is missing or negative.");

        return Tiers.Aggregate(Money.Zero, (surtax, tier) => surtax + tier.On(basicTax));
    }

    public bool Equals(OntarioSurtax? other) => other is not null && Tiers.SequenceEqual(other.Tiers);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var tier in Tiers)
            hash.Add(tier);
        return hash.ToHashCode();
    }
}
