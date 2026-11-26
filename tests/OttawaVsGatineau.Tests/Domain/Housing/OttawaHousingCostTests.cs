using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class OttawaHousingCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new OttawaHousingCost(Dollars(14400m), OttawaElectricityBill(), EnbridgeBill());

        value.AnnualRent.ShouldBe(Dollars(14400m));
        value.Electricity.ShouldBe(OttawaElectricityBill());
        value.NaturalGas.ShouldBe(EnbridgeBill());
        value.ShouldBe(new OttawaHousingCost(Dollars(14400m), OttawaElectricityBill(), EnbridgeBill()));
    }

    [Fact]
    public void Adds_the_bills_of_electricity_and_of_natural_gas_when_the_heating_is_not_included()
    {
        new OttawaHousingCost(Dollars(14400m), OttawaElectricityBill(), EnbridgeBill()).Energy.ShouldBe(Dollars(2960.46m));
        new OttawaHousingCost(Dollars(14400m), OttawaElectricityBill(), null).Energy.ShouldBe(Dollars(2392.63m));
    }

    [Fact]
    public void Traces_the_rent_then_the_bills_and_their_total()
    {
        var cost = new OttawaHousingCost(Dollars(14400m), OttawaElectricityBill(), EnbridgeBill());

        cost.RentTrace.Steps.ShouldBe([new(OttawaHousingCost.RentLine, OttawaHousingCost.RentLabel, null, null, Dollars(14400m))]);
        cost.EnergyTrace.Steps.Select(step => step.LineId).ShouldBe(
            [.. OttawaElectricityBill().Trace.Steps.Select(step => step.LineId), .. EnbridgeBill().Trace.Steps.Select(step => step.LineId), OttawaHousingCost.EnergyLine]);
        cost.EnergyTrace.Step(OttawaHousingCost.EnergyLine).Amount.ShouldBe(Dollars(2960.46m));
        new OttawaHousingCost(Dollars(14400m), OttawaElectricityBill(), null).EnergyTrace.FindStep(NaturalGasBill.TotalLine).ShouldBeNull();
    }

    [Fact]
    public void Refuses_a_rent_not_above_zero_and_missing_bills_of_electricity()
    {
        Should.Throw<DomainException>(() => new OttawaHousingCost(Dollars(0m), OttawaElectricityBill(), null)).Message.ShouldContain("not above zero");
        Should.Throw<DomainException>(() => new OttawaHousingCost(null!, OttawaElectricityBill(), null)).Message.ShouldContain("not above zero");
        Should.Throw<DomainException>(() => new OttawaHousingCost(Dollars(14400m), null!, null)).Message.ShouldContain("electricity");
    }
}
