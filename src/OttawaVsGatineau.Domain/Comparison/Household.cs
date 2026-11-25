using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// The household the simulator compares on both sides of the river (docs/product/spec.md, section 3): one or two adults (task 2.8),
// under 65, without children, each with the gross annual employment income it earns for the whole tax year and the city of its
// employer, Ottawa or Gatineau, or none known yet (task 2.4). One adult lives alone; two adults are a couple, married or common-law
// partners who live together the whole year, each filing its own return. The other fields of the spec (the children, the housing, the
// cars) come with the lines that need them.
public sealed record Household
{
    // The most adults of a household: a couple.
    public const int MaximumAdults = 2;

    // A household of one adult, who lives alone.
    public Household(int year, Money employmentIncome, Workplace? workplace = null)
        : this(year, [new Adult(employmentIncome, workplace)])
    {
    }

    // A household of one adult, or of two adults who are a couple, adult 1 first.
    public Household(int year, IEnumerable<Adult> adults)
    {
        if (year is < ReferenceEdition.FirstYear or > ReferenceEdition.LastYear)
            throw new DomainException($"The year {year} of a household is not between {ReferenceEdition.FirstYear} and {ReferenceEdition.LastYear}.");
        var all = adults?.ToArray() ?? throw new DomainException("A household needs its adults.");
        if (all.Length is 0 or > MaximumAdults)
            throw new DomainException($"A household has one or two adults, not {all.Length}.");
        if (all.Any(adult => adult is null))
            throw new DomainException("An adult of a household is missing.");

        Year = year;
        Adults = Array.AsReadOnly(all);
    }

    // The tax year of the comparison: a whole year of residence (docs/architecture.md, D6).
    public int Year { get; }

    // The adults of the household, adult 1 first.
    public IReadOnlyList<Adult> Adults { get; }

    // Whether the household is a couple, two adults.
    public bool IsCouple => Adults.Count == MaximumAdults;

    // The gross annual employment income of the household, that of every adult, before any contribution or tax.
    public Money EmploymentIncome => Adults.Aggregate(Money.Zero, (total, adult) => total + adult.EmploymentIncome);

    public bool Equals(Household? other) => other is not null && Year == other.Year && Adults.SequenceEqual(other.Adults);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Year);
        foreach (var adult in Adults)
            hash.Add(adult);
        return hash.ToHashCode();
    }
}
