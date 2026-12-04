using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Features.Comparison;

// The household archetypes of every year that a comparison covers (docs/product/spec.md, section 5; task 4.2), built once, when the
// application starts (AddComparisonModule, AddSingletonBuiltAtStart), from the years of ComparisonReference, the contract of the module
// itself. The five archetypes chosen by the maintainer on 2026-11-27 (docs/product/roadmap.md, phase 4, "Avant de créer les tâches"),
// the sixth, the household of the maintainer as an owner, chosen on 2026-11-30 (task 5.21, docs/design/maquette/README.md), and the
// couples with one child and with three children, chosen on 2026-12-04 (task 5.28),
// in the order of ComparisonNames.Archetypes, each a household compared on both sides of the river by one request of GET /comparisons
// (ComparisonNames.QueryOf), each side checked by a reference case of data/reference-cases/<year>/ (tasks 3.4, 3.13 and 4.1). A household
// without workplace assumes, on each side, an employer of its own province: that is the employer of the case of each side. The households
// are the same every year; the cases of a year are those of its folder, which a year added to the comparison writes first (D5).
// The households are inputs of the comparison chosen by the maintainer, not cited values: the reference cases cite every value that
// their lines read. Their name and their description are texts of the site, in ComparisonNames.
public sealed class HouseholdArchetypes
{
    private readonly IReadOnlyDictionary<int, IReadOnlyList<HouseholdArchetype>> _archetypes;

    private HouseholdArchetypes(IReadOnlyDictionary<int, IReadOnlyList<HouseholdArchetype>> archetypes) => _archetypes = archetypes;

    // The years that have household archetypes, ascending: those that a comparison covers.
    public IReadOnlyList<int> Years => [.. _archetypes.Keys.Order()];

    // The household archetypes of that year, in the order of ComparisonNames.Archetypes; a KeyNotFoundException that names the year when a
    // comparison does not cover it.
    public IReadOnlyList<HouseholdArchetype> Of(int year) =>
        _archetypes.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"No household archetype in {year}: no comparison covers that year.");

    public static HouseholdArchetypes From(ComparisonReference comparisons)
    {
        ArgumentNullException.ThrowIfNull(comparisons);

        return new HouseholdArchetypes(comparisons.Years.ToDictionary(year => year, IReadOnlyList<HouseholdArchetype> (year) =>
        {
            IReadOnlyList<HouseholdArchetype> archetypes = [.. ArchetypesOf(year)];
            var codes = archetypes.Select(archetype => archetype.Code).ToArray();
            if (!codes.SequenceEqual(ComparisonNames.Archetypes))
                throw new InvalidOperationException(
                    $"The household archetypes of {year} ({string.Join(", ", codes)}) are not those of ComparisonNames ({string.Join(", ", ComparisonNames.Archetypes)}).");
            return archetypes;
        }));
    }

    // The eight archetypes of a year: adults without workplace but for the two who go to work by public transit, which needs it (task
    // 3.14), each tenant dwelling in the average of each city, and the owner in a house at the price of the cases of task 5.19.
    private static IEnumerable<HouseholdArchetype> ArchetypesOf(int year)
    {
        // 55 000 $, one bedroom, heating included, without car or public transit.
        yield return new HouseholdArchetype(
            ComparisonNames.SinglePerson,
            new Household(year, [new Adult(new Money(55_000m))], [], dwelling: new Dwelling(Bedrooms.OneBedroom, null, null, heatingIncluded: true)),
            "ottawa-housing-single-city-average-55000",
            "gatineau-housing-single-city-average-55000");

        // 55 000 $ and 55 000 $, two bedrooms, heating not included, one car of 15 000 km.
        yield return new HouseholdArchetype(
            ComparisonNames.CoupleWithoutChildren,
            new Household(
                year,
                [new Adult(new Money(55_000m)), new Adult(new Money(55_000m))],
                [],
                dwelling: new Dwelling(Bedrooms.TwoBedrooms, null, null, heatingIncluded: false),
                cars: [new Car(15_000)]),
            "ottawa-transport-couple-55000-55000",
            "gatineau-transport-couple-55000-55000");

        // 85 000 $ and 55 000 $, one child of 2 years in a subsidized place five days a week, two bedrooms, heating not included, one car
        // of 15 000 km: the couple of the family with childcare with one child (task 5.28).
        yield return new HouseholdArchetype(
            ComparisonNames.CoupleWithOneChild,
            new Household(
                year,
                [new Adult(new Money(85_000m)), new Adult(new Money(55_000m))],
                [new Child(2, new ChildcareNeed(5, subsidized: true, null))],
                dwelling: new Dwelling(Bedrooms.TwoBedrooms, null, null, heatingIncluded: false),
                cars: [new Car(15_000)]),
            "ottawa-transport-family-one-child-85000-55000",
            "gatineau-transport-family-one-child-85000-55000");

        // 85 000 $ and 55 000 $, two children of 1 and 3 years in a subsidized place five days a week, three bedrooms or more, heating not
        // included, two cars of 15 000 and 8 000 km.
        yield return new HouseholdArchetype(
            ComparisonNames.FamilyWithChildcare,
            new Household(
                year,
                [new Adult(new Money(85_000m)), new Adult(new Money(55_000m))],
                [new Child(1, new ChildcareNeed(5, subsidized: true, null)), new Child(3, new ChildcareNeed(5, subsidized: true, null))],
                dwelling: new Dwelling(Bedrooms.ThreeBedroomsOrMore, null, null, heatingIncluded: false),
                cars: [new Car(15_000), new Car(8_000)]),
            "ottawa-transport-family-85000-55000",
            "gatineau-transport-family-85000-55000");

        // The same couple with three children: one of 2 years in a subsidized place five days a week, two of 7 and 9 years at school,
        // without care, three bedrooms or more, heating not included, two cars of 15 000 and 8 000 km (task 5.28).
        yield return new HouseholdArchetype(
            ComparisonNames.CoupleWithThreeChildren,
            new Household(
                year,
                [new Adult(new Money(85_000m)), new Adult(new Money(55_000m))],
                [new Child(2, new ChildcareNeed(5, subsidized: true, null)), new Child(7, null), new Child(9, null)],
                dwelling: new Dwelling(Bedrooms.ThreeBedroomsOrMore, null, null, heatingIncluded: false),
                cars: [new Car(15_000), new Car(8_000)]),
            "ottawa-transport-family-three-children-85000-55000",
            "gatineau-transport-family-three-children-85000-55000");

        // 55 000 $, employer in Ottawa, public transit three days a week (two of telework), one bedroom, heating included: on its own side
        // of the river in Ottawa, a commuter across it from Gatineau.
        yield return new HouseholdArchetype(
            ComparisonNames.Commuter,
            new Household(
                year,
                [new Adult(new Money(55_000m), Workplace.Ottawa, new TransitCommute(2))],
                [],
                dwelling: new Dwelling(Bedrooms.OneBedroom, null, null, heatingIncluded: true)),
            "ottawa-transport-single-55000",
            "gatineau-transport-commuter-55000");

        // The same household, its employer in Gatineau: the reverse case from Ottawa, on its own side of the river in Gatineau.
        yield return new HouseholdArchetype(
            ComparisonNames.ReverseCommuter,
            new Household(
                year,
                [new Adult(new Money(55_000m), Workplace.Gatineau, new TransitCommute(2))],
                [],
                dwelling: new Dwelling(Bedrooms.OneBedroom, null, null, heatingIncluded: true)),
            "ottawa-transport-commuter-55000",
            "gatineau-transport-single-55000");

        // 120 000 $ and 0 $, a child of 7 years without childcare, one car of 15 000 km, a house of 750 000 $ in Ottawa and of 475 000 $ in
        // Gatineau, not a first home: the household of the maintainer as an owner (task 5.19).
        yield return new HouseholdArchetype(
            ComparisonNames.OwnerFamily,
            new Household(
                year,
                [new Adult(new Money(120_000m)), new Adult(Money.Zero)],
                [new Child(7, null)],
                cars: [new Car(15_000)],
                home: new Home(new Money(750_000m), new Money(475_000m), firstHome: false)),
            "ottawa-owner-family-120000-0",
            "gatineau-owner-family-120000-0");
    }
}
