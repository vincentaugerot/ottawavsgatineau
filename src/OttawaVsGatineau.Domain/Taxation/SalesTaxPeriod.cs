namespace OttawaVsGatineau.Domain.Taxation;

// A rate of a sales tax during its period of effect (data/README.md, "periods", a bound that may name its day; docs/methods/panier.md,
// decision 8): its first and its last day, both included, such as the QST of the other paper articles, at the general rate from January 1
// to July 14, 2026, then nil from July 15.
public sealed record SalesTaxPeriod
{
    public SalesTaxPeriod(DateOnly from, DateOnly until, Rate rate)
    {
        if (until < from)
            throw new DomainException($"The period of a rate of sales tax ends on {until:yyyy-MM-dd}, before it starts on {from:yyyy-MM-dd}.");

        From = from;
        Until = until;
        Rate = rate ?? throw new DomainException($"The period of a rate of sales tax from {from:yyyy-MM-dd} needs its rate.");
    }

    public DateOnly From { get; }
    public DateOnly Until { get; }
    public Rate Rate { get; }

    // The days of that year that the period covers, both bounds included; zero outside it.
    public int DaysIn(int year)
    {
        var first = From > new DateOnly(year, 1, 1) ? From : new DateOnly(year, 1, 1);
        var last = Until < new DateOnly(year, 12, 31) ? Until : new DateOnly(year, 12, 31);
        return last < first ? 0 : last.DayNumber - first.DayNumber + 1;
    }

    // Whether the period starts the day after the end of that one.
    public bool Follows(SalesTaxPeriod previous)
    {
        ArgumentNullException.ThrowIfNull(previous);
        return From.DayNumber == previous.Until.DayNumber + 1;
    }

    // Whether periods in their order, each starting the day after the end of the one before, cover every day of that year.
    public static bool CoverYear(IReadOnlyList<SalesTaxPeriod> periods, int year) =>
        periods is { Count: > 0 }
        && periods.Skip(1).Select((period, index) => period.Follows(periods[index])).All(follows => follows)
        && periods[0].From <= new DateOnly(year, 1, 1)
        && periods[^1].Until >= new DateOnly(year, 12, 31);
}
