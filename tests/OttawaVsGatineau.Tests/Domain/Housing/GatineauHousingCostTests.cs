using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class GatineauHousingCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new GatineauHousingCost(Dollars(12000m), HydroQuebecBillWithHeating());

        value.AnnualRent.ShouldBe(Dollars(12000m));
        value.Electricity.ShouldBe(HydroQuebecBillWithHeating());
        value.ShouldBe(new GatineauHousingCost(Dollars(12000m), HydroQuebecBillWithHeating()));
    }

    [Fact]
    public void Pays_the_bills_of_Hydro_Quebec_alone_for_the_electricity_and_the_heating()
    {
        var cost = new GatineauHousingCost(Dollars(12000m), HydroQuebecBillWithHeating());

        cost.Energy.ShouldBe(Dollars(1784.41m));
        cost.RentTrace.Steps.ShouldBe([new(OttawaHousingCost.RentLine, OttawaHousingCost.RentLabel, null, null, Dollars(12000m))]);
        cost.EnergyTrace.Steps.Select(step => step.LineId).ShouldBe([.. HydroQuebecBillWithHeating().Trace.Steps.Select(step => step.LineId), OttawaHousingCost.EnergyLine]);
        cost.EnergyTrace.Step(OttawaHousingCost.EnergyLine).Amount.ShouldBe(Dollars(1784.41m));
    }

    [Fact]
    public void Refuses_a_rent_not_above_zero_and_missing_bills()
    {
        Should.Throw<DomainException>(() => new GatineauHousingCost(Dollars(-1m), HydroQuebecBillWithHeating())).Message.ShouldContain("not above zero");
        Should.Throw<DomainException>(() => new GatineauHousingCost(Dollars(12000m), null!)).Message.ShouldContain("electricity");
    }
}
