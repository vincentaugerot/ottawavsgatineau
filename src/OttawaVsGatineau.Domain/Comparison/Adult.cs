using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Domain.Comparison;

// An adult of the household (docs/product/spec.md, section 3; task 2.8): under 65, the gross annual employment income it earns for the
// whole tax year, and the city of the establishment of its employer, Ottawa or Gatineau, or none known yet (task 2.4), such as for a
// newcomer who has no employment yet or an adult without employment income. An adult who works may go to its office by public transit
// (task 3.14), with its telework days per week: it needs its workplace, which says the side of its office.
public sealed record Adult
{
    // The highest gross annual employment income of an adult that the simulator compares.
    public static readonly Money MaximumEmploymentIncome = new(1_000_000m);

    public Adult(Money employmentIncome, Workplace? workplace = null, TransitCommute? transit = null)
    {
        if (employmentIncome is null)
            throw new DomainException("An adult of a household needs its gross annual employment income.");
        if (employmentIncome < Money.Zero || employmentIncome > MaximumEmploymentIncome)
            throw new DomainException($"The gross annual employment income of an adult, {employmentIncome}, is not between {Money.Zero} and {MaximumEmploymentIncome}.");
        if (workplace is { } city && !Enum.IsDefined(city))
            throw new DomainException($"The workplace {city} of an adult is neither Ottawa nor Gatineau.");

        if (transit is not null && workplace is null)
            throw new DomainException("An adult who goes to work by public transit needs its workplace, the side of its office.");

        EmploymentIncome = employmentIncome;
        Workplace = workplace;
        Transit = transit;
    }

    // The gross annual employment income of the adult, before any contribution or tax.
    public Money EmploymentIncome { get; }

    // The city of the establishment of the employer of the adult; null when it is not known: each side then assumes an employer in its
    // own province.
    public Workplace? Workplace { get; }

    // How the adult goes to its office by public transit, with its telework days; null when it does not (task 3.14).
    public TransitCommute? Transit { get; }
}
