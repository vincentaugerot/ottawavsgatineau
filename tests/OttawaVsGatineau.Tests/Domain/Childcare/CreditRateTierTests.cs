using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class CreditRateTierTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Stepped();

        value.UpTo.ShouldBe(Dollars(40000m));
        value.Rate.ShouldBe(new Rate(0.75m));
        value.ReductionPerStep.ShouldBe(new Rate(0.02m));
        value.StepSize.ShouldBe(Dollars(2500m));
        value.ShouldBe(Stepped());
    }

    [Fact]
    public void Refuses_a_ceiling_that_is_not_positive_a_missing_rate_and_a_step_without_its_reduction()
    {
        Should.Throw<DomainException>(() => new CreditRateTier(Money.Zero, new Rate(0.75m), null, null)).Message.ShouldContain("ceiling");
        Should.Throw<DomainException>(() => new CreditRateTier(null, null!, null, null)).Message.ShouldContain("needs its rate");
        Should.Throw<DomainException>(() => new CreditRateTier(null, new Rate(0.75m), new Rate(0.02m), null)).Message.ShouldContain("needs both");
        Should.Throw<DomainException>(() => new CreditRateTier(null, new Rate(0.75m), null, Dollars(2500m))).Message.ShouldContain("needs both");
        Should.Throw<DomainException>(() => new CreditRateTier(null, new Rate(0.75m), new Rate(0.02m), Money.Zero)).Message.ShouldContain("size of a step");
    }

    // ON479-A: 2 % less for each step of 2 500 $, or part of one, above the floor of 20 000 $.
    [Theory]
    [InlineData(20000, 0.75)]
    [InlineData(20000.01, 0.73)]
    [InlineData(22500, 0.73)]
    [InlineData(22500.01, 0.71)]
    [InlineData(40000, 0.59)]
    public void Lowers_its_rate_for_each_step_or_part_of_one_above_its_floor(decimal income, decimal expected)
    {
        Stepped().RateFor(Dollars(income), Dollars(20000m)).ShouldBe(new Rate(expected));
    }

    [Fact]
    public void Never_gives_a_negative_rate_and_keeps_its_rate_without_steps()
    {
        new CreditRateTier(null, new Rate(0.04m), new Rate(0.02m), Dollars(100m)).RateFor(Dollars(1000m), Money.Zero).ShouldBe(new Rate(0m));
        new CreditRateTier(null, new Rate(0.67m), null, null).RateFor(Dollars(500000m), Dollars(100m)).ShouldBe(new Rate(0.67m));
    }

    [Fact]
    public void Refuses_a_family_income_below_its_floor()
    {
        Should.Throw<DomainException>(() => Stepped().RateFor(Dollars(19999m), Dollars(20000m))).Message.ShouldContain("below the floor");
    }

    private static CreditRateTier Stepped() => new(Dollars(40000m), new Rate(0.75m), new Rate(0.02m), Dollars(2500m));
}
