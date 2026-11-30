using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class OttawaWaterPeriodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Period.ShouldBe(ValidPeriod);
        value.DailyWaterCharge.ShouldBe(ValidDailyWaterCharge);
        value.DailyWastewaterCharge.ShouldBe(ValidDailyWastewaterCharge);
        value.AnnualFireCharge.ShouldBe(ValidAnnualFireCharge);
        value.AnnualStormwaterCharge.ShouldBe(ValidAnnualStormwaterCharge);
        value.WaterBlocks.ShouldBe(ValidWaterBlocks);
        value.WastewaterBlocks.ShouldBe(ValidWastewaterBlocks);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_WaterBlocks()
    {
        Should.Throw<DomainException>(() => Create(ValidPeriod, ValidDailyWaterCharge, ValidDailyWastewaterCharge, ValidAnnualFireCharge, ValidAnnualStormwaterCharge, null!, ValidWastewaterBlocks));
    }

    [Fact]
    public void Refuses_a_missing_value_in_WaterBlocks()
    {
        Should.Throw<DomainException>(() => Create(ValidPeriod, ValidDailyWaterCharge, ValidDailyWastewaterCharge, ValidAnnualFireCharge, ValidAnnualStormwaterCharge, [default!], ValidWastewaterBlocks));
    }

    [Fact]
    public void Refuses_a_missing_WastewaterBlocks()
    {
        Should.Throw<DomainException>(() => Create(ValidPeriod, ValidDailyWaterCharge, ValidDailyWastewaterCharge, ValidAnnualFireCharge, ValidAnnualStormwaterCharge, ValidWaterBlocks, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_WastewaterBlocks()
    {
        Should.Throw<DomainException>(() => Create(ValidPeriod, ValidDailyWaterCharge, ValidDailyWastewaterCharge, ValidAnnualFireCharge, ValidAnnualStormwaterCharge, ValidWaterBlocks, [default!]));
    }

    [Fact]
    public void Refuses_negative_charges_and_blocks_out_of_their_order()
    {
        Should.Throw<DomainException>(() => Create(ValidPeriod, -0.01m, ValidDailyWastewaterCharge, ValidAnnualFireCharge, ValidAnnualStormwaterCharge, ValidWaterBlocks, ValidWastewaterBlocks));
        Should.Throw<DomainException>(() => Create(ValidPeriod, ValidDailyWaterCharge, ValidDailyWastewaterCharge, new Money(-1m), ValidAnnualStormwaterCharge, ValidWaterBlocks, ValidWastewaterBlocks));
        Should.Throw<DomainException>(() => Create(null!, ValidDailyWaterCharge, ValidDailyWastewaterCharge, ValidAnnualFireCharge, ValidAnnualStormwaterCharge, ValidWaterBlocks, ValidWastewaterBlocks));
        Should.Throw<DomainException>(() => Create(ValidPeriod, ValidDailyWaterCharge, ValidDailyWastewaterCharge, ValidAnnualFireCharge, ValidAnnualStormwaterCharge, [new WaterBlock(6m, 1m)], ValidWastewaterBlocks))
            .Message.ShouldContain("blocks of the water");
    }

    [Fact]
    public void Charges_the_fixed_charges_by_the_day_and_the_consumption_on_the_blocks_of_the_water_and_of_the_wastewater()
    {
        var period = HomeSamples.FirstHalfOfWater();

        period.FixedChargesOf(181, 365).ShouldBe(217.2m);
        period.FixedChargesOf(1, 365).ShouldBe(1.2m);
        period.ConsumptionChargesOf(6.2m).ShouldBe(9.6m);
        period.ConsumptionChargesOf(5.6m).ShouldBe(8.4m);
    }

    // A valid OttawaWaterPeriod, built anew at each call from the valid value of each field below.
    private static OttawaWaterPeriod Valid() => Create(ValidPeriod, ValidDailyWaterCharge, ValidDailyWastewaterCharge, ValidAnnualFireCharge, ValidAnnualStormwaterCharge, ValidWaterBlocks, ValidWastewaterBlocks);

    private static OttawaWaterPeriod Create(EffectivePeriod period, decimal dailyWaterCharge, decimal dailyWastewaterCharge, Money annualFireCharge, Money annualStormwaterCharge, IEnumerable<WaterBlock> waterBlocks, IEnumerable<WaterBlock> wastewaterBlocks) =>
        new(period, dailyWaterCharge, dailyWastewaterCharge, annualFireCharge, annualStormwaterCharge, waterBlocks, wastewaterBlocks);

    private static EffectivePeriod ValidPeriod => HousingSamples.Months(1, 6);
    private static decimal ValidDailyWaterCharge => 1.5m;
    private static decimal ValidDailyWastewaterCharge => 1.5m;
    private static Money ValidAnnualFireCharge => new(36.50m);
    private static Money ValidAnnualStormwaterCharge => new(36.50m);
    private static WaterBlock[] ValidWaterBlocks => HomeSamples.WaterBlocks();
    private static WaterBlock[] ValidWastewaterBlocks => HomeSamples.WastewaterBlocks();
}
