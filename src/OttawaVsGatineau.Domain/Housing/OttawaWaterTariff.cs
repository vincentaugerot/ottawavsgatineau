using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The water bill of a house of Ottawa (data/<year>/ottawa/water.json; docs/methods/eau-ottawa.md; task 5.18): its periods of effect in
// their order, and the residential consumption of one person a day, in litres, an estimate (decision of the maintainer of 2026-11-30,
// task 5.17). A bill of a year counts each day at the fixed charges of its period, and each month of the consumption of its household at
// the blocks of its period, the consumption spread evenly over the days (interpretation 3, the period of the blocks being the month).
public sealed record OttawaWaterTariff
{
    public OttawaWaterTariff(IEnumerable<OttawaWaterPeriod> periods, decimal dailyUsePerPerson)
    {
        if (periods is null)
            throw new DomainException("Periods cannot be missing.");
        if (periods.Contains(default!))
            throw new DomainException("Periods cannot hold a missing value.");
        if (dailyUsePerPerson <= 0m)
            throw new DomainException($"The daily use of water of a person, {dailyUsePerPerson} litres, is not above zero.");

        Periods = periods.ToList().AsReadOnly();
        EffectivePeriod.CheckSequence([.. Periods.Select(period => period.Period)], "water rates of Ottawa");
        DailyUsePerPerson = dailyUsePerPerson;
    }

    public IReadOnlyList<OttawaWaterPeriod> Periods { get; }
    public decimal DailyUsePerPerson { get; }

    // Whether the periods cover every month of that year.
    public bool Covers(int year) => EffectivePeriod.CoverYear([.. Periods.Select(period => period.Period)], year);

    // The bill of a year of a household of that many persons: the fixed charges and the consumption charges, each the sum of the exact
    // amounts of the year rounded once to the cent, its half up.
    public OttawaWaterBill BillOn(int year, int persons)
    {
        if (persons < 1)
            throw new DomainException($"A water bill is for a household of at least one person, not {persons}.");
        if (!Covers(year))
            throw new DomainException($"The water rates of Ottawa do not cover every month of {year}.");

        var daysInYear = new DateOnly(year, 12, 31).DayOfYear;
        var dailyCubicMetres = DailyUsePerPerson * persons / 1000m;
        var fixedCharges = 0m;
        var consumption = 0m;
        for (var month = 1; month <= 12; month++)
        {
            var period = Periods.First(period => period.Period.Covers(year, month));
            var days = DateTime.DaysInMonth(year, month);
            fixedCharges += period.FixedChargesOf(days, daysInYear);
            consumption += period.ConsumptionChargesOf(dailyCubicMetres * days);
        }

        return new OttawaWaterBill(Money.RoundedToCentHalfUp(fixedCharges), Money.RoundedToCentHalfUp(consumption));
    }

    // A record compares a list by reference: OttawaWaterTariff compares the elements of its lists, in their order, so that two
    // OttawaWaterTariff built from equal lists are equal.
    public bool Equals(OttawaWaterTariff? other) =>
        other is not null
        && Periods.SequenceEqual(other.Periods)
        && Equals(DailyUsePerPerson, other.DailyUsePerPerson);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in Periods)
            hash.Add(item);
        hash.Add(DailyUsePerPerson);
        return hash.ToHashCode();
    }
}
