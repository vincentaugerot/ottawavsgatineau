using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Housing;
using OttawaVsGatineau.Tests.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CitedHousingTests
{
    private static readonly HousingParameters Parameters = HousingSamples.Parameters();

    private static readonly IReadOnlyList<CitedRent> Rents = ComparisonSamples.Rents(Parameters);

    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = ComparisonSamples.Housing();

        value.Parameters.ShouldBe(Parameters);
        value.Rents.ShouldBe(Rents);
        value.OttawaElectricityValues.ShouldBe([ComparisonSamples.OttawaElectricityValue]);
        value.OttawaNaturalGasValues.ShouldBe([ComparisonSamples.OttawaNaturalGasValue]);
        value.GatineauElectricityValues.ShouldBe([ComparisonSamples.GatineauElectricityValue]);
        value.GatineauHeatingValues.ShouldBe([ComparisonSamples.GatineauHeatingValue]);
        value.ShouldBe(ComparisonSamples.Housing());
    }

    [Fact]
    public void Gives_the_cited_rent_of_a_neighbourhood_or_of_the_city()
    {
        var housing = ComparisonSamples.Housing();

        housing.RentOf(City.Ottawa, "kanata", Bedrooms.TwoBedrooms).Grade.ShouldBe(CitedRent.FairGrade);
        housing.RentOf(City.Ottawa, "kanata", Bedrooms.TwoBedrooms).Value.Value.ShouldBe(1700m);
        housing.RentOf(City.Gatineau, null, Bedrooms.Studio).Value.Value.ShouldBe(800m);
        Should.Throw<DomainException>(() => housing.RentOf(City.Ottawa, "kanata", Bedrooms.Studio)).Message.ShouldContain("No rent");
    }

    [Fact]
    public void Refuses_missing_parameters_and_lists_that_are_missing_empty_or_hold_a_missing_value()
    {
        CitedValue[] one = [ComparisonSamples.OttawaElectricityValue];
        Should.Throw<DomainException>(() => new CitedHousing(null!, Rents, one, one, one, one, ComparisonSamples.Home())).Message.ShouldContain("parameters of the housing");
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, null!, one, one, one, one, ComparisonSamples.Home()));
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, [.. Rents, null!], one, one, one, one, ComparisonSamples.Home()));
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, [], one, one, one, one, ComparisonSamples.Home())).Message.ShouldContain("cited rents");
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, Rents, [], one, one, one, ComparisonSamples.Home())).Message.ShouldContain("electricity in Ottawa");
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, Rents, one, [null!], one, one, ComparisonSamples.Home()));
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, Rents, one, [], one, one, ComparisonSamples.Home())).Message.ShouldContain("natural gas in Ottawa");
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, Rents, one, one, [], one, ComparisonSamples.Home())).Message.ShouldContain("electricity in Gatineau");
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, Rents, one, one, one, [], ComparisonSamples.Home())).Message.ShouldContain("heating in Gatineau");
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, Rents, one, one, one, one, null!)).Message.ShouldContain("house of an owner");
    }

    [Fact]
    public void Refuses_a_published_rent_without_its_cited_rent_or_with_another_amount()
    {
        CitedValue[] one = [ComparisonSamples.OttawaElectricityValue];
        var withoutKanata = Rents.Where(rent => !(rent.Neighbourhood == "kanata" && rent.Bedrooms == Bedrooms.TwoBedrooms)).ToArray();
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, withoutKanata, one, one, one, one, ComparisonSamples.Home())).Message.ShouldContain("has no cited rent");

        var changed = Rents.Select(rent => rent.City == City.Gatineau && rent.Neighbourhood is null && rent.Bedrooms == Bedrooms.Studio
            ? new CitedRent(rent.City, null, rent.Bedrooms, rent.Grade, SourcesSamples.CitedValue(801m))
            : rent).ToArray();
        Should.Throw<DomainException>(() => new CitedHousing(Parameters, changed, one, one, one, one, ComparisonSamples.Home())).Message.ShouldContain("is not the rent of the parameters");
    }
}
