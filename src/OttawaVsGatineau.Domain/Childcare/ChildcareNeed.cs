using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// The childcare that a child of 0 to 5 years needs for the whole year (docs/product/spec.md, section 3; task 2.14): its days of care per
// week, 1 to 5; whether its place is subsidized, at the reduced contribution in Quebec (a CPE, a subsidized daycare or a recognized home
// childcare) and in Ontario in a program of the Canada-wide system; and, for a place that is not, its daily rate, which the household
// gives, since no public source publishes that price (decision of the maintainer of 2026-11-25, task 2.9). A place in Ottawa is at the
// capped fee of the Canada-wide system whatever the place (docs/product/spec.md, section 3): that rate serves in Gatineau only.
public sealed record ChildcareNeed
{
    // The oldest child in childcare, at December 31: a place in a childcare service before school.
    public const int OldestChild = 5;

    // The most days of care in a week: every weekday.
    public const int MostDaysPerWeek = 5;

    // The highest daily rate of a place that the simulator compares.
    public static readonly Money MaximumDailyRate = new(1_000m);

    public ChildcareNeed(int daysPerWeek, bool subsidized, Money? dailyRate)
    {
        if (daysPerWeek is < 1 or > MostDaysPerWeek)
            throw new DomainException($"The days of childcare per week, {daysPerWeek}, are not between 1 and {MostDaysPerWeek}.");
        if (subsidized && dailyRate is not null)
            throw new DomainException($"A subsidized place has the fee of its side, not a daily rate of its own ({dailyRate}).");
        if (!subsidized && dailyRate is null)
            throw new DomainException("A place that is not subsidized needs the daily rate that the household pays for it.");
        if (dailyRate is not null && (dailyRate <= Money.Zero || dailyRate > MaximumDailyRate))
            throw new DomainException($"The daily rate of a place, {dailyRate}, is not above {Money.Zero} and at most {MaximumDailyRate}.");

        DaysPerWeek = daysPerWeek;
        Subsidized = subsidized;
        DailyRate = dailyRate;
    }

    public int DaysPerWeek { get; }

    public bool Subsidized { get; }

    // The daily rate of a place that is not subsidized; null for a subsidized place.
    public Money? DailyRate { get; }

    // The days of care in that year: in each week, from Monday, the first DaysPerWeek weekdays, every week of the year, without any
    // closure; five days a week are every weekday of the year, 261 in 2026, as the reference cases assume.
    public int DaysIn(int year)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the days of childcare is not between 2000 and 2099.");

        var days = 0;
        for (var day = new DateOnly(year, 1, 1); day.Year == year; day = day.AddDays(1))
        {
            if ((int)day.DayOfWeek >= (int)DayOfWeek.Monday && (int)day.DayOfWeek < (int)DayOfWeek.Monday + DaysPerWeek)
                days++;
        }

        return days;
    }
}
