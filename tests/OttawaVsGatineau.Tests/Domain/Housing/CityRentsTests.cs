using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class CityRentsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = OttawaRents();

        value.City.ShouldBe(City.Ottawa);
        value.CityAverage.ShouldBe(OttawaAverage());
        value.Neighbourhoods.ShouldBe([CentretownRents(), KanataRents()]);
        value.ShouldBe(OttawaRents());
        value.ShouldNotBe(new CityRents(City.Ottawa, OttawaAverage(), [CentretownRents()]));
    }

    [Fact]
    public void Finds_the_rent_of_the_city_or_of_a_neighbourhood_for_a_number_of_bedrooms()
    {
        var rents = OttawaRents();

        rents.Find("kanata").ShouldBe(KanataRents());
        rents.Find("le-plateau").ShouldBeNull();
        rents.MonthlyRentOf(null, Bedrooms.Studio).ShouldBe(Dollars(1000m));
        rents.MonthlyRentOf("centretown", Bedrooms.OneBedroom).ShouldBe(Dollars(1300m));
        rents.MonthlyRentOf("centretown", Bedrooms.TwoBedrooms).ShouldBeNull();
        rents.MonthlyRentOf("le-plateau", Bedrooms.TwoBedrooms).ShouldBeNull();
    }

    [Fact]
    public void Refuses_missing_neighbourhoods_and_a_city_that_is_not_defined()
    {
        Should.Throw<DomainException>(() => new CityRents(City.Ottawa, OttawaAverage(), null!));
        Should.Throw<DomainException>(() => new CityRents(City.Ottawa, OttawaAverage(), [null!]));
        Should.Throw<DomainException>(() => new CityRents((City)3, OttawaAverage(), [])).Message.ShouldContain("neither Ottawa nor Gatineau");
    }

    [Fact]
    public void Refuses_an_average_of_the_city_that_misses_a_number_of_bedrooms()
    {
        Should.Throw<DomainException>(() => new CityRents(City.Ottawa, null!, [])).Message.ShouldContain("whole city");
        Should.Throw<DomainException>(() => new CityRents(City.Ottawa, new MonthlyRents(Dollars(1000m), Dollars(1200m), Dollars(1500m), null), []))
            .Message.ShouldContain("publishes all four");
    }

    [Fact]
    public void Refuses_a_neighbourhood_of_another_city_or_twice_the_same()
    {
        Should.Throw<DomainException>(() => new CityRents(City.Ottawa, OttawaAverage(), [LePlateauRents()])).Message.ShouldContain("is not in Ottawa");
        Should.Throw<DomainException>(() => new CityRents(City.Ottawa, OttawaAverage(), [KanataRents(), KanataRents()])).Message.ShouldContain("appears twice");
    }
}
