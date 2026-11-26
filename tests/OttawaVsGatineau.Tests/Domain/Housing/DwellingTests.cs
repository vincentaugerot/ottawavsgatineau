using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class DwellingTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new Dwelling(Bedrooms.TwoBedrooms, "kanata", "le-plateau", true);

        value.Bedrooms.ShouldBe(Bedrooms.TwoBedrooms);
        value.OttawaNeighbourhood.ShouldBe("kanata");
        value.GatineauNeighbourhood.ShouldBe("le-plateau");
        value.HeatingIncluded.ShouldBeTrue();
        value.ShouldBe(new Dwelling(Bedrooms.TwoBedrooms, "kanata", "le-plateau", true));
        value.ShouldNotBe(new Dwelling(Bedrooms.TwoBedrooms, "kanata", "le-plateau", false));
    }

    [Fact]
    public void Gives_the_neighbourhood_of_each_city_null_for_the_average_of_the_city()
    {
        var dwelling = new Dwelling(Bedrooms.Studio, "kanata", null, false);

        dwelling.NeighbourhoodIn(City.Ottawa).ShouldBe("kanata");
        dwelling.NeighbourhoodIn(City.Gatineau).ShouldBeNull();
        Should.Throw<DomainException>(() => dwelling.NeighbourhoodIn((City)0)).Message.ShouldContain("neither Ottawa nor Gatineau");
    }

    [Fact]
    public void Refuses_a_blank_neighbourhood_a_code_out_of_format_and_a_number_of_bedrooms_that_is_not_defined()
    {
        Should.Throw<DomainException>(() => new Dwelling(Bedrooms.Studio, " ", null, false));
        Should.Throw<DomainException>(() => new Dwelling(Bedrooms.Studio, null, " ", false));
        Should.Throw<DomainException>(() => new Dwelling(Bedrooms.Studio, "Kanata", null, false)).Message.ShouldContain("single hyphens");
        Should.Throw<DomainException>(() => new Dwelling(Bedrooms.Studio, null, "le_plateau", false)).Message.ShouldContain("single hyphens");
        Should.Throw<DomainException>(() => new Dwelling((Bedrooms)5, null, null, false)).Message.ShouldContain("columns of the rents");
    }
}
