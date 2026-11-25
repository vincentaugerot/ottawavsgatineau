using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class WorkPremiumTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var premium = WorkPremium();

        premium.OneAdult.ShouldBe(OneAdult());
        premium.Couple.ShouldBe(CoupleSchedule());
        premium.ReductionRate.ShouldBe(Percent(10m));
        premium.ShouldBe(WorkPremium());
    }

    [Fact]
    public void An_adult_alone_has_the_premium_of_its_schedule_less_its_rate_on_the_family_income_above_its_threshold()
    {
        var below = WorkPremium().For(false, false, Dollars(10000m), Dollars(10000m));
        below.Couple.ShouldBeFalse();
        below.WorkIncome.ShouldBe(Dollars(10000m));
        below.BeforeReduction.ShouldBe(Dollars(881.60m));
        below.Reduction.ShouldBe(Dollars(0m));
        below.Credit.ShouldBe(Dollars(881.60m));

        // 10 % of 3 000 $ above 12 000 $.
        var above = WorkPremium().For(false, false, Dollars(15000m), Dollars(15000m));
        above.BeforeReduction.ShouldBe(Dollars(1113.60m));
        above.Reduction.ShouldBe(Dollars(300m));
        above.Credit.ShouldBe(Dollars(813.60m));
    }

    [Fact]
    public void A_couple_with_a_child_has_the_premium_of_a_couple_at_the_rate_with_a_child()
    {
        var amount = WorkPremium().For(true, true, Dollars(30000m), Dollars(30000m));

        amount.Couple.ShouldBeTrue();
        amount.BeforeReduction.ShouldBe(Dollars(4100m));
        amount.Reduction.ShouldBe(Dollars(1000m));
        amount.Credit.ShouldBe(Dollars(3100m));
        WorkPremium().For(true, false, Dollars(100000m), Dollars(100000m)).Credit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_family_income_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => WorkPremium().For(false, false, Dollars(1m), null!));
        Should.Throw<DomainException>(() => WorkPremium().For(false, false, Dollars(1m), Dollars(-1m)));
        Should.Throw<DomainException>(() => WorkPremium().For(false, false, Dollars(-1m), Dollars(1m)));
        Should.Throw<DomainException>(() => new WorkPremium(null!, CoupleSchedule(), Percent(10m)));
        Should.Throw<DomainException>(() => new WorkPremium(OneAdult(), null!, Percent(10m)));
        Should.Throw<DomainException>(() => new WorkPremium(OneAdult(), CoupleSchedule(), null!));
    }
}
