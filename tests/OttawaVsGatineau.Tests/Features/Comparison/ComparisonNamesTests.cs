using System.Globalization;
using System.Reflection;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.WebUtilities;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;

namespace OttawaVsGatineau.Tests.Features.Comparison;

// The codes and the texts of the contract of Comparison (task 4.2): the name and the description of each household archetype, by its
// code, and the query string of GET /comparisons that compares a household, which the validator and the handler of CompareHouseholds
// read back into the same household.
public sealed class ComparisonNamesTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly HousingReference Housing = HousingReference.From(Catalog);

    private static readonly ComparisonReference Comparisons = ComparisonReference.From(
        TaxationReference.From(Catalog), ChildcareReference.From(Catalog), BenefitsReference.From(Catalog), Housing, TransportationReference.From(Catalog), Catalog.Edition);

    private static readonly HouseholdArchetypes Archetypes = HouseholdArchetypes.From(Comparisons);

    private readonly CompareHouseholdsValidator _validator = new(Comparisons, Housing);

    [Fact]
    public void Gives_each_household_archetype_a_name_and_a_description_of_its_own()
    {
        ComparisonNames.Archetypes.ShouldBe(["personne-seule", "couple-sans-enfant", "couple-un-enfant", "famille-garderie", "couple-trois-enfants", "navetteur", "cas-inverse", "famille-proprietaire"]);
        ComparisonNames.Archetypes.ShouldAllBe(code =>
            !string.IsNullOrWhiteSpace(ComparisonNames.ArchetypeNameOf(code)) && !string.IsNullOrWhiteSpace(ComparisonNames.ArchetypeDescriptionOf(code)));
        ComparisonNames.Archetypes.Select(ComparisonNames.ArchetypeNameOf).ShouldBeUnique();
        ComparisonNames.Archetypes.Select(ComparisonNames.ArchetypeDescriptionOf).ShouldBeUnique();
        ComparisonNames.ArchetypeNameOf("Personne-seule").ShouldBeNull();
        ComparisonNames.ArchetypeDescriptionOf("famille").ShouldBeNull();
    }

    [Fact]
    public void Names_each_household_archetype_of_each_year_and_no_other()
    {
        foreach (var year in Archetypes.Years)
            Archetypes.Of(year).Select(archetype => archetype.Code).ShouldBe(ComparisonNames.Archetypes);
        ComparisonNames.ArchetypeNameOf(ComparisonNames.SinglePerson).ShouldBe("Personne seule");
        ComparisonNames.ArchetypeNameOf(ComparisonNames.Commuter).ShouldBe("Navetteur vers Ottawa");
        ComparisonNames.ArchetypeNameOf(ComparisonNames.ReverseCommuter).ShouldBe("Navetteur vers Gatineau");
    }

    // A description says who the household is, never a figure: the figures of the household are those of its query string.
    [Fact]
    public void Writes_no_figure_in_the_description_of_a_household_archetype()
    {
        ComparisonNames.Archetypes.Select(ComparisonNames.ArchetypeDescriptionOf).ShouldAllBe(description => !description!.Any(char.IsDigit));
    }

    [Theory]
    [InlineData(ComparisonNames.SinglePerson, "year=2026&income=55000&bedrooms=one-bedroom&heatingIncluded=true")]
    [InlineData(ComparisonNames.CoupleWithoutChildren, "year=2026&income=55000&secondIncome=55000&bedrooms=two-bedrooms&heatingIncluded=false&car=15000")]
    [InlineData(ComparisonNames.FamilyWithChildcare, "year=2026&income=85000&secondIncome=55000&child=1,5&child=3,5&bedrooms=three-bedrooms-or-more&heatingIncluded=false&car=15000&car=8000")]
    [InlineData(ComparisonNames.Commuter, "year=2026&income=55000&workplace=ottawa&bedrooms=one-bedroom&heatingIncluded=true&transitTeleworkDays=2")]
    [InlineData(ComparisonNames.ReverseCommuter, "year=2026&income=55000&workplace=gatineau&bedrooms=one-bedroom&heatingIncluded=true&transitTeleworkDays=2")]
    public void Writes_the_query_string_of_each_household_archetype_in_the_order_of_the_query(string code, string query)
    {
        ComparisonNames.QueryOf(Archetypes.Of(2026).Single(archetype => archetype.Code == code).Household).ShouldBe(query);
    }

    public static TheoryData<string> ArchetypeCodes() => [.. ComparisonNames.Archetypes];

    [Theory]
    [MemberData(nameof(ArchetypeCodes))]
    public void Reads_the_query_string_of_each_household_archetype_back_into_its_household(string code)
    {
        foreach (var year in Archetypes.Years)
            ReadsBack(Archetypes.Of(year).Single(archetype => archetype.Code == code).Household);
    }

    // Households that use every parameter of the query string: a couple with both workplaces and both on public transit, a child not in
    // care, a subsidized place and a place at a daily rate in cents, a neighbourhood on each side, incomes in cents and of zero, and a
    // house, a first home or not (task 5.20).
    public static TheoryData<int> OtherHouseholds() => [0, 1, 2, 3, 4, 5];

    [Theory]
    [MemberData(nameof(OtherHouseholds))]
    public void Reads_the_query_string_of_any_household_back_into_it(int index)
    {
        Household[] households =
        [
            new(2026, [new Adult(new Money(85_000.25m), Workplace.Ottawa, new TransitCommute(0)), new Adult(new Money(55_000m), Workplace.Gatineau, new TransitCommute(5))], []),
            new(
                2026,
                [new Adult(new Money(125_000m), Workplace.Gatineau), new Adult(Money.Zero)],
                [new Child(8, null), new Child(1, new ChildcareNeed(3, subsidized: true, null)), new Child(4, new ChildcareNeed(5, subsidized: false, new Money(54.5m)))],
                dwelling: new Dwelling(Bedrooms.TwoBedrooms, "orleans-est", "le-plateau", heatingIncluded: true),
                cars: [new Car(1), new Car(100_000)]),
            new(2026, [new Adult(new Money(30_000m))], [new Child(17, null)], dwelling: new Dwelling(Bedrooms.OneBedroom, null, "le-plateau", heatingIncluded: false)),
            new(2026, new Money(0.01m)),
            new(2026, [new Adult(new Money(120_000m), Workplace.Ottawa), new Adult(Money.Zero)], [new Child(7, null)], cars: [new Car(15_000)], home: new Home(new Money(750_000m), new Money(475_000m), firstHome: false)),
            new(2026, [new Adult(new Money(55_000m))], [], home: new Home(Home.MinimumPrice, Home.MaximumPrice, firstHome: true)),
        ];

        ReadsBack(households[index]);
    }

    [Fact]
    public void Writes_the_prices_of_the_house_and_whether_it_is_a_first_home_last()
    {
        var household = new Household(2026, [new Adult(new Money(55_000m))], [], cars: [new Car(15_000)], home: new Home(new Money(400_000m), new Money(500_000m), firstHome: true));

        ComparisonNames.QueryOf(household).ShouldBe("year=2026&income=55000&car=15000&ottawaHomePrice=400000&gatineauHomePrice=500000&firstHome=true");
    }

    [Fact]
    public void Writes_no_query_string_for_a_household_with_an_annual_rent_of_its_own()
    {
        var household = new Household(2026, [new Adult(new Money(55_000m))], [], new Money(19_164m));

        Should.Throw<ArgumentException>(() => ComparisonNames.QueryOf(household)).Message.ShouldContain("annual rent");
    }

    // The query string of the household, bound as [AsParameters] binds it, each key a parameter of the query (repeated for child and car),
    // accepted by the validator, then read by the handler into the same household.
    private void ReadsBack(Household household)
    {
        var query = Bind(ComparisonNames.QueryOf(household));

        _validator.TestValidate(query).ShouldNotHaveAnyValidationErrors();
        CompareHouseholdsHandler.HouseholdOf(query).ShouldBe(household);
    }

    private static CompareHouseholdsQuery Bind(string queryString)
    {
        var values = QueryHelpers.ParseQuery("?" + queryString);
        var keys = typeof(CompareHouseholdsQuery).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(property => char.ToLowerInvariant(property.Name[0]) + property.Name[1..])
            .ToHashSet();
        values.Keys.ShouldBeSubsetOf(keys);
        values.Where(pair => pair.Key is not ("child" or "car")).ShouldAllBe(pair => pair.Value.Count == 1);

        string? One(string key) => values.TryGetValue(key, out var value) ? value.ToString() : null;
        string[]? Many(string key) => values.TryGetValue(key, out var value) ? [.. value.Select(item => item!)] : null;
        int? Integer(string key) => One(key) is { } text ? int.Parse(text, CultureInfo.InvariantCulture) : null;
        decimal? Amount(string key) => One(key) is { } text ? decimal.Parse(text, CultureInfo.InvariantCulture) : null;

        return new CompareHouseholdsQuery(
            Integer("year"),
            Amount("income"),
            One("workplace"),
            Amount("secondIncome"),
            One("secondWorkplace"),
            Many("child"),
            One("bedrooms"),
            One("ottawaNeighbourhood"),
            One("gatineauNeighbourhood"),
            One("heatingIncluded") is { } heating ? bool.Parse(heating) : null,
            Many("car"),
            Integer("transitTeleworkDays"),
            Integer("secondTransitTeleworkDays"),
            Integer("ottawaHomePrice"),
            Integer("gatineauHomePrice"),
            One("firstHome") is { } firstHome ? bool.Parse(firstHome) : null);
    }
}
