using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// The adult fares of a transit network, OC Transpo or the STO, by period of effect in their order, each starting the month after the end
// of the one before (docs/architecture.md, D6): a year reads, each month, the fares of the period that covers it.
public sealed record TransitNetwork
{
    public TransitNetwork(IEnumerable<TransitPeriod> periods)
    {
        if (periods is null)
            throw new DomainException("Periods cannot be missing.");
        if (periods.Contains(default!))
            throw new DomainException("Periods cannot hold a missing value.");
        Housing.EffectivePeriod.CheckSequence([.. periods.Select(period => period.Period)], "fares of a transit network");

        Periods = periods.ToList().AsReadOnly();
    }

    public IReadOnlyList<TransitPeriod> Periods { get; }

    // Whether the periods of effect cover every month of that year.
    public bool Covers(int year) => Housing.EffectivePeriod.CoverYear([.. Periods.Select(period => period.Period)], year);

    // Twelve monthly passes of that year (transit.passes), each at the price of the period of its month.
    public Money PassesIn(int year) =>
        Enumerable.Range(1, 12).Aggregate(Money.Zero, (total, month) => total + Of(year, month).AdultMonthlyPass);

    // Those fares of a year at the adult single fare, spread evenly over its months, each at the fare of its period, not rounded.
    public decimal FaresIn(int year, int fares)
    {
        if (fares < 0)
            throw new DomainException($"The fares of a year, {fares}, are negative.");
        return Enumerable.Range(1, 12).Sum(month => Of(year, month).AdultSingleFare.Amount) * fares / 12m;
    }

    private TransitPeriod Of(int year, int month) =>
        Periods.FirstOrDefault(period => period.Period.Covers(year, month))
        ?? throw new DomainException($"No period of the fares of a transit network covers {year}-{month:00}.");

    // A record compares a list by reference: TransitNetwork compares the elements of its lists, in their order, so that two
    // TransitNetwork built from equal lists are equal.
    public bool Equals(TransitNetwork? other) =>
        other is not null
        && Periods.SequenceEqual(other.Periods);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in Periods)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
