using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HousingParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Parameters();

        value.Year.ShouldBe(Year);
        value.OttawaRents.ShouldBe(OttawaRents());
        value.GatineauRents.ShouldBe(GatineauRents());
        value.OttawaEnergyUse.ShouldBe(OttawaEnergyUse());
        value.GatineauEnergyUse.ShouldBe(GatineauEnergyUse());
        value.OttawaElectricity.ShouldBe(HydroOttawa());
        value.GatineauElectricity.ShouldBe(HydroQuebec());
        value.OttawaNaturalGas.ShouldBe(Enbridge());
        value.GstRate.ShouldBe(Gst());
        value.HstRate.ShouldBe(Hst());
        value.QstRate.ShouldBe(Qst());
        value.ShouldBe(Parameters());
        value.RentsOf(City.Ottawa).ShouldBe(OttawaRents());
        value.RentsOf(City.Gatineau).ShouldBe(GatineauRents());
    }

    [Fact]
    public void Gives_the_annual_rent_of_the_neighbourhood_or_of_the_city_for_the_number_of_bedrooms()
    {
        var parameters = Parameters();

        parameters.AnnualRentIn(City.Ottawa, Dwelling()).ShouldBe(Dollars(14400m));
        parameters.AnnualRentIn(City.Ottawa, Dwelling(ottawa: "centretown")).ShouldBe(Dollars(15600m));
        parameters.AnnualRentIn(City.Gatineau, Dwelling(Bedrooms.TwoBedrooms, gatineau: "le-plateau")).ShouldBe(Dollars(15600m));
        parameters.AnnualRentIn(City.Gatineau, Dwelling(Bedrooms.Studio, ottawa: "centretown")).ShouldBe(Dollars(9600m));
    }

    [Fact]
    public void Never_estimates_a_rent_that_a_neighbourhood_does_not_publish_nor_that_of_an_unknown_neighbourhood()
    {
        var parameters = Parameters();

        Should.Throw<DomainException>(() => parameters.AnnualRentIn(City.Ottawa, Dwelling(Bedrooms.Studio, ottawa: "kanata"))).Message.ShouldContain("publishes no rent");
        Should.Throw<DomainException>(() => parameters.AnnualRentIn(City.Ottawa, Dwelling(ottawa: "le-plateau"))).Message.ShouldContain("has no neighbourhood le-plateau");
        Should.Throw<DomainException>(() => parameters.AnnualRentIn(City.Ottawa, null!)).Message.ShouldContain("dwelling");
    }

    [Fact]
    public void Costs_in_Ottawa_the_rent_the_electricity_and_the_natural_gas_unless_the_rent_includes_the_heating()
    {
        Parameters().OttawaCost(Dwelling()).ShouldBe(new OttawaHousingCost(Dollars(14400m), OttawaElectricityBill(), EnbridgeBill()));
        Parameters().OttawaCost(Dwelling(heatingIncluded: true)).ShouldBe(new OttawaHousingCost(Dollars(14400m), OttawaElectricityBill(), null));
    }

    [Fact]
    public void Costs_in_Gatineau_the_rent_and_the_electricity_with_the_heating_unless_the_rent_includes_it()
    {
        Parameters().GatineauCost(Dwelling()).ShouldBe(new GatineauHousingCost(Dollars(12000m), HydroQuebecBillWithHeating()));
        Parameters().GatineauCost(Dwelling(heatingIncluded: true)).ShouldBe(new GatineauHousingCost(Dollars(12000m), HydroQuebecBillOfElectricityAlone()));
    }

    [Fact]
    public void Refuses_missing_parts_and_the_rents_of_the_wrong_city()
    {
        Should.Throw<DomainException>(() => new HousingParameters(Year, null!, GatineauRents(), OttawaEnergyUse(), GatineauEnergyUse(), HydroOttawa(), HydroQuebec(), Enbridge(), Gst(), Hst(), Qst(), HomeSamples.Parameters()));
        Should.Throw<DomainException>(() => new HousingParameters(Year, GatineauRents(), OttawaRents(), OttawaEnergyUse(), GatineauEnergyUse(), HydroOttawa(), HydroQuebec(), Enbridge(), Gst(), Hst(), Qst(), HomeSamples.Parameters()))
            .Message.ShouldContain("those of Gatineau");
        Should.Throw<DomainException>(() => new HousingParameters(Year, OttawaRents(), GatineauRents(), null!, GatineauEnergyUse(), HydroOttawa(), HydroQuebec(), Enbridge(), Gst(), Hst(), Qst(), HomeSamples.Parameters()));
        Should.Throw<DomainException>(() => new HousingParameters(Year, OttawaRents(), GatineauRents(), OttawaEnergyUse(), GatineauEnergyUse(), HydroOttawa(), HydroQuebec(), null!, Gst(), Hst(), Qst(), HomeSamples.Parameters()));
        Should.Throw<DomainException>(() => new HousingParameters(Year, OttawaRents(), GatineauRents(), OttawaEnergyUse(), GatineauEnergyUse(), HydroOttawa(), HydroQuebec(), Enbridge(), Gst(), null!, Qst(), HomeSamples.Parameters()));
    }

    [Fact]
    public void Refuses_a_tariff_that_does_not_cover_every_month_of_its_year()
    {
        Should.Throw<DomainException>(() => new HousingParameters(Year + 1, OttawaRents(), GatineauRents(), OttawaEnergyUse(), GatineauEnergyUse(), HydroOttawa(), HydroQuebec(), Enbridge(), Gst(), Hst(), Qst(), HomeSamples.Parameters()))
            .Message.ShouldContain("Hydro Ottawa");
        Should.Throw<DomainException>(() => new HousingParameters(Year, OttawaRents(), GatineauRents(), OttawaEnergyUse(), GatineauEnergyUse(), HydroOttawa(), new HydroQuebecTariff(40m, [Winter()]), Enbridge(), Gst(), Hst(), Qst(), HomeSamples.Parameters()))
            .Message.ShouldContain("rate D");
        Should.Throw<DomainException>(() => new HousingParameters(Year, OttawaRents(), GatineauRents(), OttawaEnergyUse(), GatineauEnergyUse(), HydroOttawa(), HydroQuebec(), new EnbridgeTariff([FirstQuarter()], 40m), Gst(), Hst(), Qst(), HomeSamples.Parameters()))
            .Message.ShouldContain("Enbridge");
    }
}
