using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class WaterBlockTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.UpTo.ShouldBe(ValidUpTo);
        value.Price.ShouldBe(ValidPrice);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_ceiling_not_above_zero_and_a_negative_price()
    {
        Should.Throw<DomainException>(() => Create(0m, ValidPrice));
        Should.Throw<DomainException>(() => Create(ValidUpTo, -0.01m));
        Create(null, 0m).UpTo.ShouldBeNull();
    }

    [Fact]
    public void Charges_each_part_of_a_monthly_consumption_at_the_price_of_its_block_never_rounded()
    {
        WaterBlock.ChargeOf(HomeSamples.WaterBlocks(), 0m).ShouldBe(0m);
        WaterBlock.ChargeOf(HomeSamples.WaterBlocks(), 5.6m).ShouldBe(5.6m);
        WaterBlock.ChargeOf(HomeSamples.WaterBlocks(), 6m).ShouldBe(6m);
        WaterBlock.ChargeOf(HomeSamples.WaterBlocks(), 6.2m).ShouldBe(6.4m);
        WaterBlock.ChargeOf([new WaterBlock(6m, 0.94m), new WaterBlock(25m, 1.86m), new WaterBlock(null, 2.29m)], 30m).ShouldBe(5.64m + 35.34m + 11.45m);
    }

    [Fact]
    public void Refuses_blocks_out_of_their_order()
    {
        Should.Throw<DomainException>(() => WaterBlock.CheckSchedule([], "blocks")).Message.ShouldContain("at least one block");
        Should.Throw<DomainException>(() => WaterBlock.CheckSchedule([new WaterBlock(6m, 1m)], "blocks")).Message.ShouldContain("is the last one");
        Should.Throw<DomainException>(() => WaterBlock.CheckSchedule([new WaterBlock(null, 1m), new WaterBlock(null, 2m)], "blocks")).Message.ShouldContain("though it is not the last one");
        Should.Throw<DomainException>(() => WaterBlock.CheckSchedule([new WaterBlock(6m, 1m), new WaterBlock(6m, 2m), new WaterBlock(null, 3m)], "blocks"))
            .Message.ShouldContain("not above the one before");
        WaterBlock.CheckSchedule(HomeSamples.WaterBlocks(), "blocks");
    }

    // A valid WaterBlock, built anew at each call from the valid value of each field below.
    private static WaterBlock Valid() => Create(ValidUpTo, ValidPrice);

    private static WaterBlock Create(decimal? upTo, decimal price) =>
        new(upTo, price);

    private static decimal? ValidUpTo => 1.5m;
    private static decimal ValidPrice => 1.5m;
}
