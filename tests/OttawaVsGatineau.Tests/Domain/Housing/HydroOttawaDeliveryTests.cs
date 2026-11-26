using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HydroOttawaDeliveryTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Delivery();

        value.MonthlyServiceCharge.ShouldBe(Dollars(30m));
        value.MonthlyGroupTwoDeferralRider.ShouldBe(Dollars(1m));
        value.MonthlySmartMeteringEntityCharge.ShouldBe(Dollars(0.50m));
        value.LowVoltageRate.ShouldBe(0.002m);
        value.GroupOneDeferralRider.ShouldBe(0.001m);
        value.CapacityBasedRecoveryRider.ShouldBe(0.001m);
        value.NetworkServiceRate.ShouldBe(0.004m);
        value.ConnectionServiceRate.ShouldBe(0.002m);
        value.ShouldBe(Delivery());
    }

    [Fact]
    public void Adds_its_monthly_charges_and_its_charges_per_kilowatt_hour()
    {
        Delivery().MonthlyCharges.ShouldBe(Dollars(31.50m));
        Delivery().PerKilowattHour.ShouldBe(0.010m);
    }

    [Fact]
    public void Takes_off_a_rider_that_gives_back()
    {
        new HydroOttawaDelivery(Dollars(30m), Dollars(-1m), Dollars(0.50m), 0.002m, -0.001m, 0.001m, 0.004m, 0.002m).PerKilowattHour.ShouldBe(0.008m);
    }

    [Fact]
    public void Refuses_a_missing_monthly_charge_and_a_service_charge_not_above_zero()
    {
        Should.Throw<DomainException>(() => new HydroOttawaDelivery(null!, Dollars(1m), Dollars(0.50m), 0m, 0m, 0m, 0m, 0m)).Message.ShouldContain("three monthly charges");
        Should.Throw<DomainException>(() => new HydroOttawaDelivery(Dollars(30m), null!, Dollars(0.50m), 0m, 0m, 0m, 0m, 0m)).Message.ShouldContain("three monthly charges");
        Should.Throw<DomainException>(() => new HydroOttawaDelivery(Dollars(30m), Dollars(1m), null!, 0m, 0m, 0m, 0m, 0m)).Message.ShouldContain("three monthly charges");
        Should.Throw<DomainException>(() => new HydroOttawaDelivery(Dollars(0m), Dollars(1m), Dollars(0.50m), 0m, 0m, 0m, 0m, 0m)).Message.ShouldContain("not above zero");
    }
}
