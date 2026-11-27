using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Features.Housing;

namespace OttawaVsGatineau.Tests.Features.Housing;

// The codes that the API of the housing reads and writes: one per member of each enumeration, each reading back to its member, and the
// key of a rent file written as the code of its neighbourhood.
public sealed class HousingNamesTests
{
    [Fact]
    public void Gives_each_number_of_bedrooms_a_code_that_reads_back_to_it()
    {
        Enum.GetValues<Bedrooms>().Select(HousingNames.NameOf).ShouldBe(HousingNames.AllBedrooms);
        Enum.GetValues<Bedrooms>().ShouldAllBe(bedrooms => HousingNames.BedroomsOf(HousingNames.NameOf(bedrooms)) == bedrooms);
        HousingNames.BedroomsOf("three-bedrooms").ShouldBeNull();
        HousingNames.BedroomsOf(null).ShouldBeNull();
    }

    [Fact]
    public void Gives_each_city_a_code_that_reads_back_to_it()
    {
        Enum.GetValues<City>().Select(HousingNames.NameOf).ShouldBe(HousingNames.Cities);
        Enum.GetValues<City>().ShouldAllBe(city => HousingNames.CityOf(HousingNames.NameOf(city)) == city);
        HousingNames.CityOf("hull").ShouldBeNull();
    }

    [Theory]
    [InlineData("orleansEst", "orleans-est")]
    [InlineData("lePlateau", "le-plateau")]
    [InlineData("lacDesFees", "lac-des-fees")]
    [InlineData("kanata", "kanata")]
    public void Writes_the_key_of_a_rent_file_as_the_code_of_its_neighbourhood(string key, string code)
    {
        HousingNames.CodeOf(key).ShouldBe(code);
        Neighbourhood.IsCode(code).ShouldBeTrue();
    }

    [Fact]
    public void Names_each_neighbourhood_of_each_city_with_a_valid_code()
    {
        HousingNames.Named.ShouldNotBeEmpty();
        HousingNames.Named.ShouldAllBe(named => Neighbourhood.IsCode(named.Code) && !string.IsNullOrWhiteSpace(HousingNames.DisplayNameOf(named.City, named.Code)));
        HousingNames.DisplayNameOf(City.Gatineau, "orleans-est").ShouldBeNull();
    }

    [Fact]
    public void Pairs_neighbourhoods_of_each_city_across_the_river_each_in_one_pair_at_most()
    {
        HousingNames.AcrossPairs.Count.ShouldBe(4);
        HousingNames.AcrossPairs.ShouldAllBe(pair =>
            HousingNames.DisplayNameOf(City.Ottawa, pair.Ottawa) != null && HousingNames.DisplayNameOf(City.Gatineau, pair.Gatineau) != null);
        HousingNames.AcrossPairs.Select(pair => pair.Ottawa).ShouldBeUnique();
        HousingNames.AcrossPairs.Select(pair => pair.Gatineau).ShouldBeUnique();
        HousingNames.AcrossOf(City.Ottawa, "orleans-est").ShouldBe("masson-angers");
        HousingNames.AcrossOf(City.Gatineau, "masson-angers").ShouldBe("orleans-est");
        HousingNames.AcrossOf(City.Gatineau, "orleans-est").ShouldBeNull();
        HousingNames.AcrossOf(City.Ottawa, "glebe").ShouldBeNull();
    }
}
