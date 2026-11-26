using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CitedRentTests
{
    private static readonly CitedValue Value = SourcesSamples.CitedValue(1507m);

    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new CitedRent(City.Gatineau, "le-plateau", Bedrooms.OneBedroom, "b", Value);

        value.City.ShouldBe(City.Gatineau);
        value.Neighbourhood.ShouldBe("le-plateau");
        value.Bedrooms.ShouldBe(Bedrooms.OneBedroom);
        value.Grade.ShouldBe("b");
        value.Value.ShouldBe(Value);
        value.ShouldBe(new CitedRent(City.Gatineau, "le-plateau", Bedrooms.OneBedroom, "b", Value));
        new CitedRent(City.Ottawa, null, Bedrooms.Studio, CitedRent.FairGrade, Value).Neighbourhood.ShouldBeNull();
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("e")]
    [InlineData("A")]
    [InlineData("**")]
    public void Refuses_a_grade_other_than_a_b_c_or_d(string grade)
    {
        Should.Throw<DomainException>(() => new CitedRent(City.Ottawa, null, Bedrooms.Studio, grade, Value));
    }

    [Fact]
    public void Refuses_a_city_or_a_number_of_bedrooms_that_is_not_defined_a_code_out_of_format_and_a_missing_value()
    {
        Should.Throw<DomainException>(() => new CitedRent((City)7, null, Bedrooms.Studio, "a", Value)).Message.ShouldContain("neither Ottawa nor Gatineau");
        Should.Throw<DomainException>(() => new CitedRent(City.Ottawa, null, (Bedrooms)0, "a", Value)).Message.ShouldContain("columns of the rents");
        Should.Throw<DomainException>(() => new CitedRent(City.Ottawa, "Le Plateau", Bedrooms.Studio, "a", Value)).Message.ShouldContain("single hyphens");
        Should.Throw<DomainException>(() => new CitedRent(City.Ottawa, null, Bedrooms.Studio, "a", null!)).Message.ShouldContain("cited value");
    }
}
