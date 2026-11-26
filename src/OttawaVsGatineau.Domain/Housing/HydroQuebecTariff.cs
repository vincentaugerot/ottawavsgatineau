using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// Rate D of Hydro-Québec (data/<year>/gatineau/electricity.json): the first block, in kWh per day, and the prices by period of effect,
// in their order. Its bill of a year spreads the consumption evenly over the days of the year (interpretation 3, task 3.4): each day,
// the access charge, the first block at the first price and the rest at the second, at the prices of its period; then each line rounded
// once, and the GST and the QST each on the bill before the taxes.
public sealed record HydroQuebecTariff
{
    public HydroQuebecTariff(decimal firstBlockDailyKwh, IEnumerable<HydroQuebecPeriod> periods)
    {
        if (periods is null)
            throw new DomainException("Periods cannot be missing.");
        if (periods.Contains(default!))
            throw new DomainException("Periods cannot hold a missing value.");
        if (firstBlockDailyKwh <= 0m)
            throw new DomainException($"The first block of rate D, {firstBlockDailyKwh} kWh a day, is not above zero.");
        EffectivePeriod.CheckSequence([.. periods.Select(period => period.Period)], "rate D of Hydro-Québec");

        FirstBlockDailyKwh = firstBlockDailyKwh;
        Periods = periods.ToList().AsReadOnly();
    }

    public decimal FirstBlockDailyKwh { get; }
    public IReadOnlyList<HydroQuebecPeriod> Periods { get; }

    // Whether the periods of effect cover every month of that year.
    public bool Covers(int year) => EffectivePeriod.CoverYear([.. Periods.Select(period => period.Period)], year);

    // The bills of that year for that consumption, in kWh, spread evenly over its days, with those rates of GST and QST.
    public HydroQuebecBill BillOn(int year, decimal kilowattHours, Rate gst, Rate qst)
    {
        ArgumentNullException.ThrowIfNull(gst);
        ArgumentNullException.ThrowIfNull(qst);
        if (kilowattHours < 0m)
            throw new DomainException($"The consumption of a dwelling, {kilowattHours} kWh, is negative.");
        if (!Covers(year))
            throw new DomainException($"The periods of rate D of Hydro-Québec do not cover every month of {year}.");

        var daily = kilowattHours / (DateTime.IsLeapYear(year) ? 366m : 365m);
        var (access, first, remaining) = (0m, 0m, 0m);
        foreach (var prices in Periods)
        {
            var days = prices.Period.DaysIn(year);
            access += days * prices.DailyAccessFee;
            first += days * Math.Min(daily, FirstBlockDailyKwh) * prices.FirstBlockPrice;
            remaining += days * Math.Max(0m, daily - FirstBlockDailyKwh) * prices.RemainingPrice;
        }

        var (accessLine, firstLine, remainingLine) = (Money.RoundedToCentHalfUp(access), Money.RoundedToCentHalfUp(first), Money.RoundedToCentHalfUp(remaining));
        var beforeTax = accessLine + firstLine + remainingLine;
        return new HydroQuebecBill(accessLine, firstLine, remainingLine, gst.Of(beforeTax), qst.Of(beforeTax));
    }

    // A record compares a list by reference: HydroQuebecTariff compares the elements of its lists, in their order, so that two
    // HydroQuebecTariff built from equal lists are equal.
    public bool Equals(HydroQuebecTariff? other) =>
        other is not null
        && Equals(FirstBlockDailyKwh, other.FirstBlockDailyKwh)
        && Periods.SequenceEqual(other.Periods);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(FirstBlockDailyKwh);
        foreach (var item in Periods)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
