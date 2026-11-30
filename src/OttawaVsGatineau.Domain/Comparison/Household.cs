using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Domain.Comparison;

// The household the simulator compares on both sides of the river (docs/product/spec.md, section 3): one or two adults (task 2.8),
// under 65, and its children (task 2.14), each adult with the gross annual employment income it earns for the whole tax year and the city of its
// employer, Ottawa or Gatineau, or none known yet (task 2.4). One adult lives alone; two adults are a couple, married or common-law
// partners who live together the whole year, each filing its own return. Each child has its age and, from 0 to 5 years, the childcare it
// needs for the year (Child); a household of one adult with children is a single-parent family, whose parent lives only with its
// children. Its annual rent is optional (task 2.15): the Ontario energy and property tax credit reads it, and the comparison of GET
// /comparisons gives none (decision of the maintainer, task 2.10); the reference cases without a dwelling give theirs. Its rented
// dwelling is optional too (task 3.6): its number of bedrooms, its neighbourhood on each side or the average of the city, and whether
// its rent includes the heating; with it, the rent of each side is that of its neighbourhood, which the Ontario energy and property tax
// credit reads in Ottawa, and the household gives no annual rent of its own. Its cars, none, one or two (task 3.14), each with its annual
// mileage, the same on both sides: with one, the comparison has the line "Auto"; with an adult who goes to work by public transit
// (Adult.Transit), the line "Transport en commun". Its house, optional too (task 5.20), exclusive of a rent and of a dwelling: the household
// owns it, with its price on each side, and pays its property tax and municipal services in place of a rent.
public sealed record Household
{
    // The most adults of a household: a couple.
    public const int MaximumAdults = 2;

    // The most children of a household that the simulator compares.
    public const int MaximumChildren = 10;

    // The most cars of a household (docs/product/spec.md, section 3).
    public const int MaximumCars = 2;

    // A household of one adult, who lives alone.
    public Household(int year, Money employmentIncome, Workplace? workplace = null)
        : this(year, [new Adult(employmentIncome, workplace)])
    {
    }

    // A household of one adult, or of two adults who are a couple, adult 1 first, without children.
    public Household(int year, IEnumerable<Adult> adults)
        : this(year, adults, [])
    {
    }

    // A household of one adult, or of two adults who are a couple, adult 1 first, and its children, in the order given, and its annual
    // rent, null when it is not known, or its dwelling, null without one, whose neighbourhood gives the rent, and its cars, none without
    // them, and its house, null when it owns none.
    public Household(
        int year,
        IEnumerable<Adult> adults,
        IEnumerable<Child> children,
        Money? annualRent = null,
        Dwelling? dwelling = null,
        IEnumerable<Car>? cars = null,
        Home? home = null)
    {
        if (year is < ReferenceEdition.FirstYear or > ReferenceEdition.LastYear)
            throw new DomainException($"The year {year} of a household is not between {ReferenceEdition.FirstYear} and {ReferenceEdition.LastYear}.");
        var all = adults?.ToArray() ?? throw new DomainException("A household needs its adults.");
        if (all.Length is 0 or > MaximumAdults)
            throw new DomainException($"A household has one or two adults, not {all.Length}.");
        if (all.Any(adult => adult is null))
            throw new DomainException("An adult of a household is missing.");

        var allChildren = children?.ToArray() ?? throw new DomainException("A household needs its children, even none.");
        if (allChildren.Length > MaximumChildren)
            throw new DomainException($"A household has at most {MaximumChildren} children, not {allChildren.Length}.");
        if (allChildren.Any(child => child is null))
            throw new DomainException("A child of a household is missing.");

        if (annualRent is not null && annualRent < Money.Zero)
            throw new DomainException($"The annual rent of a household, {annualRent}, is negative.");
        if (annualRent is not null && dwelling is not null)
            throw new DomainException($"A household with a dwelling pays the rent of its neighbourhood: it gives no annual rent of its own, not {annualRent}.");

        if (home is not null && (annualRent is not null || dwelling is not null))
            throw new DomainException("A household that owns its house pays no rent: it has no annual rent nor rented dwelling.");

        var allCars = cars?.ToArray() ?? [];
        if (allCars.Length > MaximumCars)
            throw new DomainException($"A household has at most {MaximumCars} cars, not {allCars.Length}.");
        if (allCars.Any(car => car is null))
            throw new DomainException("A car of a household is missing.");

        Year = year;
        Cars = Array.AsReadOnly(allCars);
        Adults = Array.AsReadOnly(all);
        Children = Array.AsReadOnly(allChildren);
        AnnualRent = annualRent;
        Dwelling = dwelling;
        Home = home;
    }

    // The tax year of the comparison: a whole year of residence (docs/architecture.md, D6).
    public int Year { get; }

    // The adults of the household, adult 1 first.
    public IReadOnlyList<Adult> Adults { get; }

    // The children of the household, in the order given; none for a household without children.
    public IReadOnlyList<Child> Children { get; }

    // The rent the household pays in a year, the same the year before, which the Ontario energy and property tax credit reads; null when
    // it is not known.
    public Money? AnnualRent { get; }

    // The rented dwelling of the household, whose neighbourhood gives the rent of each side; null without one.
    public Dwelling? Dwelling { get; }

    // The house that the household owns, with its price on each side; null when it owns none.
    public Home? Home { get; }

    // The persons of the household, its adults and its children.
    public int Persons => Adults.Count + Children.Count;

    // The cars of the household, in the order given; none without them.
    public IReadOnlyList<Car> Cars { get; }

    // Whether an adult of the household goes to work by public transit.
    public bool UsesTransit => Adults.Any(adult => adult.Transit is not null);

    // Whether the household is a couple, two adults.
    public bool IsCouple => Adults.Count == MaximumAdults;

    // Whether the household has children.
    public bool HasChildren => Children.Count > 0;

    // The childcare of the children who are in care, in the order of the children.
    public IReadOnlyList<Childcare.ChildcareNeed> Childcare => [.. Children.Where(child => child.Childcare is not null).Select(child => child.Childcare!)];

    // The children younger than that age at the end of the year.
    public int ChildrenUnder(int age) => Children.Count(child => child.Age < age);

    // The gross annual employment income of the household, that of every adult, before any contribution or tax.
    public Money EmploymentIncome => Adults.Aggregate(Money.Zero, (total, adult) => total + adult.EmploymentIncome);

    public bool Equals(Household? other) =>
        other is not null && Year == other.Year && Adults.SequenceEqual(other.Adults) && Children.SequenceEqual(other.Children)
        && AnnualRent == other.AnnualRent && Dwelling == other.Dwelling && Home == other.Home && Cars.SequenceEqual(other.Cars);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Year);
        hash.Add(AnnualRent);
        hash.Add(Dwelling);
        hash.Add(Home);
        foreach (var adult in Adults)
            hash.Add(adult);
        foreach (var child in Children)
            hash.Add(child);
        foreach (var car in Cars)
            hash.Add(car);
        return hash.ToHashCode();
    }
}
