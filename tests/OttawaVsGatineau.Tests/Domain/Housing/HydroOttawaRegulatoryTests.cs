using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HydroOttawaRegulatoryTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Regulatory();

        value.WholesaleMarketServiceRate.ShouldBe(0.003m);
        value.CapacityBasedRecoveryRate.ShouldBe(0.001m);
        value.RuralRemoteRateProtectionRate.ShouldBe(0.001m);
        value.MonthlyStandardSupplyServiceCharge.ShouldBe(Dollars(0.25m));
        value.ShouldBe(Regulatory());
    }

    [Fact]
    public void Adds_its_charges_per_kilowatt_hour()
    {
        Regulatory().PerKilowattHour.ShouldBe(0.005m);
    }

    [Fact]
    public void Refuses_a_negative_charge()
    {
        Should.Throw<DomainException>(() => new HydroOttawaRegulatory(-0.003m, 0.001m, 0.001m, Dollars(0.25m))).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => new HydroOttawaRegulatory(0.003m, -0.001m, 0.001m, Dollars(0.25m))).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => new HydroOttawaRegulatory(0.003m, 0.001m, -0.001m, Dollars(0.25m))).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => new HydroOttawaRegulatory(0.003m, 0.001m, 0.001m, Dollars(-0.25m))).Message.ShouldContain("standard supply");
        Should.Throw<DomainException>(() => new HydroOttawaRegulatory(0.003m, 0.001m, 0.001m, null!)).Message.ShouldContain("standard supply");
    }
}
