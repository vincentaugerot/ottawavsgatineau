using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// The rates of a credit for childcare expenses by family income, in ascending tiers ($.childcareTaxCredit.rates; task 2.9), which the
// credit of Ontario and that of Quebec both hold: the rate of a family income is that of the first tier whose ceiling it does not
// exceed, the last tier, without ceiling, for every income above.
public sealed record CreditRateSchedule
{
    public CreditRateSchedule(IEnumerable<CreditRateTier> tiers)
    {
        var all = tiers?.ToArray() ?? throw new DomainException("The rates of a credit for childcare expenses need their tiers.");
        if (all.Length == 0)
            throw new DomainException("The rates of a credit for childcare expenses need one tier at least.");
        if (all.Any(tier => tier is null))
            throw new DomainException("A tier of the rates of a credit for childcare expenses is missing.");
        if (all[^1].UpTo is not null)
            throw new DomainException($"The last tier of the rates of a credit for childcare expenses has a ceiling, {all[^1].UpTo}: it must have none, so that every income has its rate.");
        for (var index = 0; index < all.Length - 1; index++)
        {
            if (all[index].UpTo is null)
                throw new DomainException($"The tier {index + 1} of the rates of a credit for childcare expenses has no ceiling: only the last one may have none.");
            if (index > 0 && all[index].UpTo! <= all[index - 1].UpTo!)
                throw new DomainException($"The ceiling of the tier {index + 1} of the rates of a credit for childcare expenses, {all[index].UpTo}, is not above that of the tier below, {all[index - 1].UpTo}.");
        }

        Tiers = Array.AsReadOnly(all);
    }

    public IReadOnlyList<CreditRateTier> Tiers { get; }

    // The rate of that family income: an income equal to a ceiling is in that tier ("jusqu'à").
    public Rate RateFor(Money familyIncome)
    {
        if (familyIncome is null || familyIncome < Money.Zero)
            throw new DomainException($"The family income of a credit for childcare expenses, {familyIncome}, is missing or negative.");

        var floor = Money.Zero;
        foreach (var tier in Tiers)
        {
            if (tier.UpTo is not { } ceiling || familyIncome <= ceiling)
                return tier.RateFor(familyIncome, floor);

            floor = ceiling;
        }

        throw new InvalidOperationException("The last tier has no ceiling: unreachable.");
    }

    public bool Equals(CreditRateSchedule? other) => other is not null && Tiers.SequenceEqual(other.Tiers);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var tier in Tiers)
            hash.Add(tier);
        return hash.ToHashCode();
    }
}
