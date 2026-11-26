namespace OttawaVsGatineau.Domain.Housing;

// The period of effect of a tariff (data/README.md, "periods"; docs/architecture.md, D6): its first month and its last month, both
// included, which may lie outside the year of its file, such as November to April for the prices of the OEB or April to March for
// rate D of Hydro-Québec. A tariff that changes during a year holds its periods in their order, each starting the month after the end
// of the one before, and a calculation of a year spreads its consumption over the months, or the days, that each period covers.
public sealed record EffectivePeriod
{
    public EffectivePeriod(int fromYear, int fromMonth, int untilYear, int untilMonth)
    {
        if (fromMonth is < 1 or > 12)
            throw new DomainException($"The first month {fromMonth} of a period of effect is not a month from 1 to 12.");
        if (untilMonth is < 1 or > 12)
            throw new DomainException($"The last month {untilMonth} of a period of effect is not a month from 1 to 12.");
        if (fromYear is < 1 or > 9999 || untilYear is < 1 or > 9999)
            throw new DomainException($"The years {fromYear} and {untilYear} of a period of effect are not years of the calendar.");
        if (MonthIndex(untilYear, untilMonth) < MonthIndex(fromYear, fromMonth))
            throw new DomainException($"The period of effect ends in {untilYear}-{untilMonth:00}, before it starts in {fromYear}-{fromMonth:00}.");

        FromYear = fromYear;
        FromMonth = fromMonth;
        UntilYear = untilYear;
        UntilMonth = untilMonth;
    }

    public int FromYear { get; }
    public int FromMonth { get; }
    public int UntilYear { get; }
    public int UntilMonth { get; }

    // Whether the period covers that month of that year.
    public bool Covers(int year, int month) =>
        MonthIndex(year, month) >= MonthIndex(FromYear, FromMonth) && MonthIndex(year, month) <= MonthIndex(UntilYear, UntilMonth);

    // The months of that year that the period covers.
    public int MonthsIn(int year) => Enumerable.Range(1, 12).Count(month => Covers(year, month));

    // The days of that year that the period covers, those of each month it covers.
    public int DaysIn(int year) => Enumerable.Range(1, 12).Where(month => Covers(year, month)).Sum(month => DateTime.DaysInMonth(year, month));

    // Whether the period starts the month after the end of that one.
    public bool Follows(EffectivePeriod previous)
    {
        ArgumentNullException.ThrowIfNull(previous);
        return MonthIndex(FromYear, FromMonth) == MonthIndex(previous.UntilYear, previous.UntilMonth) + 1;
    }

    // Refuses periods of a tariff that are not in their order, each starting the month after the end of the one before.
    public static void CheckSequence(IReadOnlyList<EffectivePeriod> periods, string tariff)
    {
        ArgumentNullException.ThrowIfNull(periods);
        if (periods.Count == 0)
            throw new DomainException($"The {tariff} needs at least one period of effect.");
        for (var index = 1; index < periods.Count; index++)
        {
            if (!periods[index].Follows(periods[index - 1]))
                throw new DomainException(
                    $"The period {index} of the {tariff} starts in {periods[index].FromYear}-{periods[index].FromMonth:00}, not the month after the end of the one before, {periods[index - 1].UntilYear}-{periods[index - 1].UntilMonth:00}.");
        }
    }

    // Whether periods in their order cover every month of that year.
    public static bool CoverYear(IReadOnlyList<EffectivePeriod> periods, int year) =>
        periods is { Count: > 0 } && Enumerable.Range(1, 12).All(month => periods.Any(period => period.Covers(year, month)));

    private static int MonthIndex(int year, int month) => (year * 12) + month - 1;
}
