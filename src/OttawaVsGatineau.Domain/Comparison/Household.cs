using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Comparison;

// The household the simulator compares on both sides of the river (docs/product/spec.md, section 3), as phase 1 knows it: one adult,
// under 65, who lives alone without children, and earns this gross annual employment income for the whole tax year, from an employer
// in Ottawa or in Gatineau, or from none known yet (task 2.4). The other fields of the spec (a second adult, the children, the housing,
// the cars) come with the lines that need them.
public sealed record Household
{
    // The highest gross annual employment income the simulator compares.
    public static readonly Money MaximumEmploymentIncome = new(1_000_000m);

    public Household(int year, Money employmentIncome, Workplace? workplace = null)
    {
        if (year is < ReferenceEdition.FirstYear or > ReferenceEdition.LastYear)
            throw new DomainException($"The year {year} of a household is not between {ReferenceEdition.FirstYear} and {ReferenceEdition.LastYear}.");
        if (employmentIncome is null)
            throw new DomainException("A household needs the gross annual employment income of its adult.");
        if (employmentIncome < Money.Zero || employmentIncome > MaximumEmploymentIncome)
            throw new DomainException($"The gross annual employment income of a household, {employmentIncome}, is not between {Money.Zero} and {MaximumEmploymentIncome}.");

        if (workplace is { } city && !Enum.IsDefined(city))
            throw new DomainException($"The workplace {city} of a household is neither Ottawa nor Gatineau.");

        Year = year;
        EmploymentIncome = employmentIncome;
        Workplace = workplace;
    }

    // The tax year of the comparison: a whole year of residence (docs/architecture.md, D6).
    public int Year { get; }

    // The gross annual employment income of the adult, before any contribution or tax.
    public Money EmploymentIncome { get; }

    // The city of the establishment of the employer of the adult; null when it is not known, such as for a newcomer who has no
    // employment yet: each side then assumes an employer in its own province.
    public Workplace? Workplace { get; }
}
