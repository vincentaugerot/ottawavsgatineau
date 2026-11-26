using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class EnergyUseTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = OttawaEnergyUse();

        value.SpaceHeating.ShouldBe(18m);
        value.WaterHeating.ShouldBe(6m);
        value.Appliances.ShouldBe(21.6m);
        value.Lighting.ShouldBe(14.4m);
        value.SpaceCooling.ShouldBe(7.2m);
        value.ShouldBe(OttawaEnergyUse());
    }

    [Fact]
    public void Adds_the_heating_the_electricity_alone_and_all_of_it()
    {
        OttawaEnergyUse().Heating.ShouldBe(24m);
        OttawaEnergyUse().ElectricOnly.ShouldBe(43.2m);
        OttawaEnergyUse().All.ShouldBe(67.2m);
        GatineauEnergyUse().ElectricOnly.ShouldBe(39.42m);
        GatineauEnergyUse().All.ShouldBe(65.7m);
    }

    [Fact]
    public void Converts_gigajoules_to_kilowatt_hours_at_3_6_megajoules_each()
    {
        EnergyUse.KilowattHoursOf(43.2m).ShouldBe(12000m);
        EnergyUse.KilowattHoursOf(65.7m).ShouldBe(18250m);
        EnergyUse.KilowattHoursOf(0m).ShouldBe(0m);
    }

    [Theory]
    [InlineData(-1, 0, 0, 0, 0)]
    [InlineData(0, -1, 0, 0, 0)]
    [InlineData(0, 0, -1, 0, 0)]
    [InlineData(0, 0, 0, -1, 0)]
    [InlineData(0, 0, 0, 0, -1)]
    public void Refuses_a_negative_energy(int spaceHeating, int waterHeating, int appliances, int lighting, int spaceCooling)
    {
        Should.Throw<DomainException>(() => new EnergyUse(spaceHeating, waterHeating, appliances, lighting, spaceCooling)).Message.ShouldContain("never negative");
    }
}
