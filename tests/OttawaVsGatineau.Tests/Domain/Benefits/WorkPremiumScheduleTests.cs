using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class WorkPremiumScheduleTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var schedule = OneAdult();

        schedule.WorkIncomeExclusion.ShouldBe(Dollars(2400m));
        schedule.ReductionThreshold.ShouldBe(Dollars(12000m));
        schedule.RateWithoutChild.ShouldBe(Percent(11.6m));
        schedule.RateWithChild.ShouldBe(Percent(30m));
        schedule.MaximumWithoutChild.ShouldBe(Dollars(1113.60m));
        schedule.MaximumWithChild.ShouldBe(Dollars(2880m));
        schedule.ShouldBe(OneAdult());
    }

    [Theory]
    [InlineData(2000, false, 0)]
    [InlineData(2400, false, 0)]
    // 11.6 % of 7 600 $ above the exclusion.
    [InlineData(10000, false, 881.60)]
    [InlineData(20000, false, 1113.60)]
    // 30 % of 7 600 $.
    [InlineData(10000, true, 2280)]
    [InlineData(20000, true, 2880)]
    public void Takes_its_rate_of_the_work_income_between_its_exclusion_and_its_threshold(decimal workIncome, bool withChild, decimal premium)
    {
        OneAdult().BeforeReduction(Dollars(workIncome), withChild).ShouldBe(Dollars(premium));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_work_income_a_threshold_not_above_its_exclusion_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => OneAdult().BeforeReduction(null!, false));
        Should.Throw<DomainException>(() => OneAdult().BeforeReduction(Dollars(-1m), false));
        Should.Throw<DomainException>(() => new WorkPremiumSchedule(Dollars(-1m), Dollars(12000m), Percent(11.6m), Percent(30m), Dollars(1m), Dollars(1m)));
        Should.Throw<DomainException>(() => new WorkPremiumSchedule(Dollars(2400m), Dollars(2400m), Percent(11.6m), Percent(30m), Dollars(1m), Dollars(1m)))
            .Message.ShouldContain("not above its exclusion");
        Should.Throw<DomainException>(() => new WorkPremiumSchedule(Dollars(2400m), Dollars(12000m), null!, Percent(30m), Dollars(1m), Dollars(1m)));
        Should.Throw<DomainException>(() => new WorkPremiumSchedule(Dollars(2400m), Dollars(12000m), Percent(11.6m), null!, Dollars(1m), Dollars(1m)));
        Should.Throw<DomainException>(() => new WorkPremiumSchedule(Dollars(2400m), Dollars(12000m), Percent(11.6m), Percent(30m), Dollars(0m), Dollars(1m)));
        Should.Throw<DomainException>(() => new WorkPremiumSchedule(Dollars(2400m), Dollars(12000m), Percent(11.6m), Percent(30m), Dollars(1m), null!));
    }
}
