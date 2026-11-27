using System.Globalization;

namespace OttawaVsGatineau.Domain.Taxation;

// The consumer price index of a year (docs/methods/panier.md, section 4): the all-items CPI of Canada, annual average, of Statistics
// Canada (table 18-10-0005-01), which brings an amount of one year into the dollars of another.
public sealed record PriceIndex
{
    public PriceIndex(int year, decimal index)
    {
        if (year is < 1 or > 9999)
            throw new DomainException($"The year {year} of a price index is not a year of the calendar.");
        if (index <= 0m)
            throw new DomainException($"The price index {index.ToString(CultureInfo.InvariantCulture)} of {year} is not positive.");

        Year = year;
        Index = index;
    }

    public int Year { get; }
    public decimal Index { get; }
}
