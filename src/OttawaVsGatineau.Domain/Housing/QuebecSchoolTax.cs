using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The school tax of Quebec (data/<year>/quebec/school-tax.json; task 5.18): the exemption of the first dollars of the standardized value,
// and the rate of each school year in their order. A calendar year pays each month at the rate of its school year.
public sealed record QuebecSchoolTax
{
    public QuebecSchoolTax(Money exemption, IEnumerable<SchoolTaxPeriod> periods)
    {
        if (periods is null)
            throw new DomainException("Periods cannot be missing.");
        if (periods.Contains(default!))
            throw new DomainException("Periods cannot hold a missing value.");
        if (exemption is null || exemption < Money.Zero)
            throw new DomainException($"The exemption of the school tax, {exemption}, is missing or negative.");

        Exemption = exemption;
        Periods = periods.ToList().AsReadOnly();
        EffectivePeriod.CheckSequence([.. Periods.Select(period => period.Period)], "school tax of Quebec");
    }

    public Money Exemption { get; }
    public IReadOnlyList<SchoolTaxPeriod> Periods { get; }

    // Whether the school years cover every month of that year.
    public bool Covers(int year) => EffectivePeriod.CoverYear([.. Periods.Select(period => period.Period)], year);

    // The school tax of that calendar year on that standardized value: the value less the exemption, never negative, at the rate of each
    // school year for the twelfths of the year it covers, the exact sum rounded once to the cent, its half up.
    public Money TaxOn(int year, Money uniformValue)
    {
        if (uniformValue is null || uniformValue < Money.Zero)
            throw new DomainException($"The standardized value of the school tax, {uniformValue}, is missing or negative.");
        if (!Covers(year))
            throw new DomainException($"The school years of the school tax of Quebec do not cover every month of {year}.");

        var taxable = (uniformValue - Exemption).AtLeastZero().Amount;
        return Money.RoundedToCentHalfUp(Periods.Sum(period => taxable * period.Rate.Fraction * period.Period.MonthsIn(year) / 12m));
    }

    // A record compares a list by reference: QuebecSchoolTax compares the elements of its lists, in their order, so that two
    // QuebecSchoolTax built from equal lists are equal.
    public bool Equals(QuebecSchoolTax? other) =>
        other is not null
        && Equals(Exemption, other.Exemption)
        && Periods.SequenceEqual(other.Periods);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Exemption);
        foreach (var item in Periods)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
