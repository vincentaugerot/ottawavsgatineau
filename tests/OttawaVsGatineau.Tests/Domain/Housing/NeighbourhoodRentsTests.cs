using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class NeighbourhoodRentsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = CentretownRents();

        value.Neighbourhood.ShouldBe(Centretown());
        value.Rents.ShouldBe(new MonthlyRents(Dollars(1100m), Dollars(1300m), null, null));
        value.ShouldBe(CentretownRents());
    }

    [Fact]
    public void Refuses_a_missing_neighbourhood_missing_rents_and_rents_that_publish_nothing()
    {
        Should.Throw<DomainException>(() => new NeighbourhoodRents(null!, OttawaAverage()));
        Should.Throw<DomainException>(() => new NeighbourhoodRents(Kanata(), null!));
        Should.Throw<DomainException>(() => new NeighbourhoodRents(Kanata(), new MonthlyRents(null, null, null, null))).Message.ShouldContain("publishes no rent");
    }
}
