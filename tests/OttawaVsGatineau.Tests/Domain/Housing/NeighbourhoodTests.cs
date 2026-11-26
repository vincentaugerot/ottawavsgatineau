using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class NeighbourhoodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new Neighbourhood(City.Ottawa, "orleans-est", "Orléans Est");

        value.City.ShouldBe(City.Ottawa);
        value.Code.ShouldBe("orleans-est");
        value.Name.ShouldBe("Orléans Est");
        value.ShouldBe(new Neighbourhood(City.Ottawa, "orleans-est", "Orléans Est"));
        value.ShouldNotBe(new Neighbourhood(City.Gatineau, "orleans-est", "Orléans Est"));
    }

    [Fact]
    public void Refuses_a_blank_code_or_name_and_a_city_that_is_not_defined()
    {
        Should.Throw<DomainException>(() => new Neighbourhood(City.Ottawa, " ", "Kanata"));
        Should.Throw<DomainException>(() => new Neighbourhood(City.Ottawa, "kanata", " "));
        Should.Throw<DomainException>(() => new Neighbourhood((City)9, "kanata", "Kanata")).Message.ShouldContain("neither Ottawa nor Gatineau");
    }

    [Theory]
    [InlineData("Kanata")]
    [InlineData("orleans--est")]
    [InlineData("-kanata")]
    [InlineData("kanata-")]
    [InlineData("le plateau")]
    [InlineData("orléans")]
    public void Refuses_a_code_that_is_not_words_of_lowercase_letters_and_digits_joined_by_single_hyphens(string code)
    {
        Neighbourhood.IsCode(code).ShouldBeFalse();
        Should.Throw<DomainException>(() => new Neighbourhood(City.Ottawa, code, "Kanata")).Message.ShouldContain("single hyphens");
    }

    [Fact]
    public void Refuses_a_name_that_starts_or_ends_with_a_space()
    {
        Should.Throw<DomainException>(() => new Neighbourhood(City.Ottawa, "kanata", " Kanata")).Message.ShouldContain("space");
        Should.Throw<DomainException>(() => new Neighbourhood(City.Ottawa, "kanata", "Kanata ")).Message.ShouldContain("space");
    }

    [Fact]
    public void Says_whether_a_text_is_a_code()
    {
        Neighbourhood.IsCode("lac-des-fees").ShouldBeTrue();
        Neighbourhood.IsCode("zone2").ShouldBeTrue();
        Neighbourhood.IsCode(null).ShouldBeFalse();
        Neighbourhood.IsCode("").ShouldBeFalse();
    }
}
