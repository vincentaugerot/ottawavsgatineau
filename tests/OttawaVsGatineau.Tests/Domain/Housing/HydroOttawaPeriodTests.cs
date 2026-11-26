using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HydroOttawaPeriodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = FirstHalf();

        value.Period.ShouldBe(Months(1, 6));
        value.TierOneThreshold.ShouldBe(600m);
        value.TierOnePrice.ShouldBe(0.10m);
        value.TierTwoPrice.ShouldBe(0.20m);
        value.RebateRate.ShouldBe(new Rate(0.10m));
        value.ShouldBe(FirstHalf());
    }

    [Fact]
    public void Charges_tier_1_up_to_the_threshold_and_tier_2_above_it()
    {
        FirstHalf().EnergyChargeOn(500m).ShouldBe(50m);
        FirstHalf().EnergyChargeOn(600m).ShouldBe(60m);
        FirstHalf().EnergyChargeOn(1000m).ShouldBe(140m);
        SecondHalf().EnergyChargeOn(1000m).ShouldBe(168m);
    }

    [Fact]
    public void Refuses_a_missing_period_a_threshold_not_above_zero_a_negative_price_and_a_missing_rebate()
    {
        Should.Throw<DomainException>(() => new HydroOttawaPeriod(null!, 600m, 0.10m, 0.20m, new Rate(0.10m)));
        Should.Throw<DomainException>(() => new HydroOttawaPeriod(Months(1, 6), 0m, 0.10m, 0.20m, new Rate(0.10m))).Message.ShouldContain("threshold");
        Should.Throw<DomainException>(() => new HydroOttawaPeriod(Months(1, 6), 600m, -0.10m, 0.20m, new Rate(0.10m))).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => new HydroOttawaPeriod(Months(1, 6), 600m, 0.10m, -0.20m, new Rate(0.10m))).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => new HydroOttawaPeriod(Months(1, 6), 600m, 0.10m, 0.20m, null!)).Message.ShouldContain("Rebate");
    }
}
