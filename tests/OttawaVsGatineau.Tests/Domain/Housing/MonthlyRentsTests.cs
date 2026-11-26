using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class MonthlyRentsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = OttawaAverage();

        value.Studio.ShouldBe(Dollars(1000m));
        value.OneBedroom.ShouldBe(Dollars(1200m));
        value.TwoBedrooms.ShouldBe(Dollars(1500m));
        value.ThreeBedroomsOrMore.ShouldBe(Dollars(1800m));
        value.ShouldBe(OttawaAverage());
    }

    [Fact]
    public void Gives_the_rent_of_each_number_of_bedrooms_null_where_it_is_not_published()
    {
        var rents = new MonthlyRents(null, Dollars(1300m), null, Dollars(2000m));

        rents.For(Bedrooms.Studio).ShouldBeNull();
        rents.For(Bedrooms.OneBedroom).ShouldBe(Dollars(1300m));
        rents.For(Bedrooms.TwoBedrooms).ShouldBeNull();
        rents.For(Bedrooms.ThreeBedroomsOrMore).ShouldBe(Dollars(2000m));
        rents.Published.ShouldBe([Bedrooms.OneBedroom, Bedrooms.ThreeBedroomsOrMore]);
        OttawaAverage().Published.ShouldBe(Enum.GetValues<Bedrooms>());
        Should.Throw<DomainException>(() => rents.For((Bedrooms)7)).Message.ShouldContain("columns of the rents");
    }

    [Fact]
    public void Refuses_a_rent_that_is_not_above_zero()
    {
        Should.Throw<DomainException>(() => new MonthlyRents(Dollars(0m), null, null, null)).Message.ShouldContain("not above zero");
        Should.Throw<DomainException>(() => new MonthlyRents(null, null, null, Dollars(-1m))).Message.ShouldContain("not above zero");
    }
}
