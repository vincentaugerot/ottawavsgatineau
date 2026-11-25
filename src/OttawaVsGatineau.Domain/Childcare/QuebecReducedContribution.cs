using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// The reduced contribution of a subsidized place in Quebec for one year (data/<year>/quebec/childcare.json, $.reducedContribution;
// task 2.9): its daily rate, indexed on January 1, for at most its days of a year per child. It gives no right to the Quebec credit for
// childcare expenses (guide of the TP-1, line 455), but it is deductible on the federal return (T778).
public sealed record QuebecReducedContribution
{
    public QuebecReducedContribution(Money dailyRate, int maximumDaysPerYear)
    {
        if (dailyRate is null || dailyRate <= Money.Zero)
            throw new DomainException($"The daily rate of the reduced contribution, {dailyRate}, is missing or not positive.");
        if (maximumDaysPerYear is < 1 or > 366)
            throw new DomainException($"The days of a year of the reduced contribution, {maximumDaysPerYear}, are not between 1 and 366.");

        DailyRate = dailyRate;
        MaximumDaysPerYear = maximumDaysPerYear;
    }

    public Money DailyRate { get; }

    public int MaximumDaysPerYear { get; }

    // The contribution of the year of a place: the daily rate for each day of care, up to the days of a year.
    public Money FeesFor(int days)
    {
        if (days < 0)
            throw new DomainException($"The days of care of a subsidized place, {days}, are negative.");

        return new Money(DailyRate.Amount * Math.Min(days, MaximumDaysPerYear));
    }
}
