using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class EnbridgePeriodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = FirstQuarter();

        value.Period.ShouldBe(Months(1, 3));
        value.MonthlyCustomerCharge.ShouldBe(Dollars(25m));
        value.DeliveryBlocks.ShouldBe(Blocks());
        value.TransportationCharge.ShouldBe(0.04m);
        value.CommodityCharge.ShouldBe(0.20m);
        value.CostAdjustment.ShouldBe(-0.02m);
        value.ShouldBe(FirstQuarter());
    }

    [Fact]
    public void Charges_each_block_on_the_part_of_the_consumption_between_its_floor_and_its_ceiling()
    {
        FirstQuarter().DeliveryOn(20m).ShouldBe(2m);
        FirstQuarter().DeliveryOn(30m).ShouldBe(3m);
        FirstQuarter().DeliveryOn(50m).ShouldBe(4m);
        new EnbridgePeriod(Months(1, 12), Dollars(25m), [new(30m, 0.10m), new(85m, 0.08m), new(null, 0.05m)], 0m, 0m, 0m).DeliveryOn(100m).ShouldBe(8.15m);
    }

    [Fact]
    public void Refuses_a_missing_period_a_missing_or_negative_customer_charge_and_a_negative_charge_per_cubic_metre()
    {
        Should.Throw<DomainException>(() => new EnbridgePeriod(null!, Dollars(25m), Blocks(), 0.04m, 0.20m, 0m));
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), null!, Blocks(), 0.04m, 0.20m, 0m)).Message.ShouldContain("customer charge");
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(-1m), Blocks(), 0.04m, 0.20m, 0m)).Message.ShouldContain("customer charge");
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(25m), Blocks(), -0.04m, 0.20m, 0m)).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(25m), Blocks(), 0.04m, -0.20m, 0m)).Message.ShouldContain("never negative");
    }

    [Fact]
    public void Refuses_missing_blocks_a_last_block_with_a_ceiling_and_ceilings_that_do_not_rise()
    {
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(25m), null!, 0.04m, 0.20m, 0m));
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(25m), [null!], 0.04m, 0.20m, 0m));
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(25m), [], 0.04m, 0.20m, 0m)).Message.ShouldContain("last one without ceiling");
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(25m), [new(30m, 0.10m)], 0.04m, 0.20m, 0m)).Message.ShouldContain("last one without ceiling");
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(25m), [new(30m, 0.10m), new(30m, 0.08m), new(null, 0.05m)], 0.04m, 0.20m, 0m))
            .Message.ShouldContain("block 1");
        Should.Throw<DomainException>(() => new EnbridgePeriod(Months(1, 3), Dollars(25m), [new(null, 0.10m), new(null, 0.05m)], 0.04m, 0.20m, 0m))
            .Message.ShouldContain("block 0");
    }
}
