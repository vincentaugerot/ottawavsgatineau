using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class OttawaWaterTariffTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Periods.ShouldBe(ValidPeriods);
        value.DailyUsePerPerson.ShouldBe(ValidDailyUsePerPerson);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Periods()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidDailyUsePerPerson));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Periods()
    {
        Should.Throw<DomainException>(() => Create([default!], ValidDailyUsePerPerson));
    }

    [Fact]
    public void Bills_a_year_its_days_at_the_fixed_charges_and_its_months_at_the_blocks_of_their_period_each_total_rounded_once()
    {
        HomeSamples.Water().BillOn(2026, 2).ShouldBe(HomeSamples.WaterBillOfTwo());
        // One person uses 0.1 m³ a day, at most 3.1 m³ a month, always in the first block: 36.5 m³ at 1.50 $.
        HomeSamples.Water().BillOn(2026, 1).ConsumptionCharges.ShouldBe(new Money(54.75m));
    }

    [Fact]
    public void Refuses_a_household_without_person_a_year_it_does_not_cover_and_a_use_not_above_zero()
    {
        Should.Throw<DomainException>(() => HomeSamples.Water().BillOn(2026, 0));
        Should.Throw<DomainException>(() => HomeSamples.Water().BillOn(2027, 2)).Message.ShouldContain("every month of 2027");
        Should.Throw<DomainException>(() => Create(ValidPeriods, 0m));
        Should.Throw<DomainException>(() => Create([HomeSamples.SecondHalfOfWater(), HomeSamples.FirstHalfOfWater()], ValidDailyUsePerPerson));
        HomeSamples.Water().Covers(2026).ShouldBeTrue();
        Create([HomeSamples.FirstHalfOfWater()], ValidDailyUsePerPerson).Covers(2026).ShouldBeFalse();
    }

    // A valid OttawaWaterTariff, built anew at each call from the valid value of each field below.
    private static OttawaWaterTariff Valid() => Create(ValidPeriods, ValidDailyUsePerPerson);

    private static OttawaWaterTariff Create(IEnumerable<OttawaWaterPeriod> periods, decimal dailyUsePerPerson) =>
        new(periods, dailyUsePerPerson);

    private static OttawaWaterPeriod[] ValidPeriods => [HomeSamples.FirstHalfOfWater(), HomeSamples.SecondHalfOfWater()];
    private static decimal ValidDailyUsePerPerson => 1.5m;
}
