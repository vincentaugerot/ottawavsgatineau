using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// Rate 1 of Enbridge Gas in the EGD zone (data/<year>/ottawa/natural-gas.json): its quarters in their order and the heating value of
// one m³ that the OEB takes, in MJ. Its bill of a year passes the energy in GJ into m³, never rounded, and spreads them evenly over the
// twelve months (interpretation 3, task 3.4): each month, the customer charge, the delivery by blocks of the month and the charges per
// m³ of its quarter; then each line rounded once, and the HST on their sum.
public sealed record EnbridgeTariff
{
    public EnbridgeTariff(IEnumerable<EnbridgePeriod> periods, decimal heatingValueMegajoulesPerCubicMetre)
    {
        if (periods is null)
            throw new DomainException("Periods cannot be missing.");
        if (periods.Contains(default!))
            throw new DomainException("Periods cannot hold a missing value.");
        if (heatingValueMegajoulesPerCubicMetre <= 0m)
            throw new DomainException($"The heating value of natural gas, {heatingValueMegajoulesPerCubicMetre} MJ per m³, is not above zero.");
        EffectivePeriod.CheckSequence([.. periods.Select(period => period.Period)], "rate 1 of Enbridge Gas");

        Periods = periods.ToList().AsReadOnly();
        HeatingValueMegajoulesPerCubicMetre = heatingValueMegajoulesPerCubicMetre;
    }

    public IReadOnlyList<EnbridgePeriod> Periods { get; }
    public decimal HeatingValueMegajoulesPerCubicMetre { get; }

    // Whether the periods of effect cover every month of that year.
    public bool Covers(int year) => EffectivePeriod.CoverYear([.. Periods.Select(period => period.Period)], year);

    // The m³ of that many gigajoules: 1 000 MJ each, at the heating value of one m³.
    public decimal CubicMetresOf(decimal gigajoules) => gigajoules * 1000m / HeatingValueMegajoulesPerCubicMetre;

    // The bills of that year for that energy, in GJ, spread evenly over its months, with that rate of HST.
    public NaturalGasBill BillOn(int year, decimal gigajoules, Rate hst)
    {
        ArgumentNullException.ThrowIfNull(hst);
        if (gigajoules < 0m)
            throw new DomainException($"The energy of a dwelling, {gigajoules} GJ, is negative.");
        if (!Covers(year))
            throw new DomainException($"The periods of rate 1 of Enbridge Gas do not cover every month of {year}.");

        var monthly = CubicMetresOf(gigajoules) / 12m;
        var (customer, delivery, transportation, commodity, adjustment) = (0m, 0m, 0m, 0m, 0m);
        for (var month = 1; month <= 12; month++)
        {
            var rate = Periods.First(period => period.Period.Covers(year, month));
            customer += rate.MonthlyCustomerCharge.Amount;
            delivery += rate.DeliveryOn(monthly);
            transportation += monthly * rate.TransportationCharge;
            commodity += monthly * rate.CommodityCharge;
            adjustment += monthly * rate.CostAdjustment;
        }

        var lines = new[] { customer, delivery, transportation, commodity, adjustment }.Select(Money.RoundedToCentHalfUp).ToArray();
        return new NaturalGasBill(lines[0], lines[1], lines[2], lines[3], lines[4], hst.Of(lines.Aggregate(Money.Zero, (sum, line) => sum + line)));
    }

    // A record compares a list by reference: EnbridgeTariff compares the elements of its lists, in their order, so that two
    // EnbridgeTariff built from equal lists are equal.
    public bool Equals(EnbridgeTariff? other) =>
        other is not null
        && Periods.SequenceEqual(other.Periods)
        && Equals(HeatingValueMegajoulesPerCubicMetre, other.HeatingValueMegajoulesPerCubicMetre);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in Periods)
            hash.Add(item);
        hash.Add(HeatingValueMegajoulesPerCubicMetre);
        return hash.ToHashCode();
    }
}
