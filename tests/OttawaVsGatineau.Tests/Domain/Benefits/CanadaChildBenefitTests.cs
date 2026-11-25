using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class CanadaChildBenefitTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var benefit = CanadaChild();

        benefit.MaximumPerChildUnder6.ShouldBe(Dollars(7000m));
        benefit.MaximumPerChild6To17.ShouldBe(Dollars(6000m));
        benefit.FirstReductionThreshold.ShouldBe(Dollars(40000m));
        benefit.SecondReductionThreshold.ShouldBe(Dollars(80000m));
        benefit.OneChild.FirstRate.ShouldBe(Percent(7m));
        benefit.FourOrMoreChildren.SecondRate.ShouldBe(Percent(9m));
        benefit.ShouldBe(CanadaChild());
    }

    [Theory]
    [InlineData(1, 0.07)]
    [InlineData(2, 0.13)]
    [InlineData(3, 0.19)]
    [InlineData(4, 0.23)]
    [InlineData(7, 0.23)]
    public void Reduces_at_the_rates_of_the_number_of_children_four_or_more_alike(int children, decimal firstRate)
    {
        CanadaChild().ReductionFor(children).FirstRate.Fraction.ShouldBe(firstRate);
    }

    [Theory]
    [InlineData(30000, 0, 13000)]
    [InlineData(40000, 0, 13000)]
    // 13 % of 20 000 $ above the first threshold.
    [InlineData(60000, 2600, 10400)]
    // 5 200 $, then 5 % of 20 000 $ above the second threshold.
    [InlineData(100000, 6200, 6800)]
    public void Gives_the_maximum_of_each_child_by_its_age_less_the_reduction_on_the_family_income(decimal income, decimal reduction, decimal benefit)
    {
        // A child of 3 (7 000 $) and a child of 8 (6 000 $).
        var amount = CanadaChild().For([3, 8], Dollars(income));

        amount.BaseAmount.ShouldBe(Dollars(13000m));
        amount.Reduction.ShouldBe(Dollars(reduction));
        amount.Benefit.ShouldBe(Dollars(benefit));
    }

    [Fact]
    public void A_child_of_6_has_the_second_maximum_and_a_reduction_above_the_maximum_leaves_nothing()
    {
        CanadaChild().For([5, 6, 17], Dollars(0m)).BaseAmount.ShouldBe(Dollars(19000m));
        // 2 800 $ plus 3 % of 220 000 $, above the 7 000 $ of one child.
        var amount = CanadaChild().For([0], Dollars(300000m));
        amount.Reduction.ShouldBe(Dollars(9400m));
        amount.Benefit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_no_child_a_child_of_18_or_more_and_a_missing_or_negative_income()
    {
        Should.Throw<DomainException>(() => CanadaChild().For([], Dollars(30000m))).Message.ShouldContain("at least one child");
        Should.Throw<DomainException>(() => CanadaChild().For([18], Dollars(30000m))).Message.ShouldContain("under 18");
        Should.Throw<DomainException>(() => CanadaChild().For([-1], Dollars(30000m)));
        Should.Throw<DomainException>(() => CanadaChild().For(null!, Dollars(30000m)));
        Should.Throw<DomainException>(() => CanadaChild().For([3], null!));
        Should.Throw<DomainException>(() => CanadaChild().For([3], Dollars(-1m)));
    }

    [Fact]
    public void Refuses_a_maximum_that_is_not_positive_thresholds_out_of_order_and_a_missing_reduction()
    {
        var one = CanadaChild().OneChild;
        Should.Throw<DomainException>(() => new CanadaChildBenefit(Dollars(0m), Dollars(6000m), Dollars(40000m), Dollars(80000m), one, one, one, one));
        Should.Throw<DomainException>(() => new CanadaChildBenefit(Dollars(7000m), null!, Dollars(40000m), Dollars(80000m), one, one, one, one));
        Should.Throw<DomainException>(() => new CanadaChildBenefit(Dollars(7000m), Dollars(6000m), Dollars(0m), Dollars(80000m), one, one, one, one));
        Should.Throw<DomainException>(() => new CanadaChildBenefit(Dollars(7000m), Dollars(6000m), Dollars(40000m), Dollars(40000m), one, one, one, one))
            .Message.ShouldContain("not above the first");
        Should.Throw<DomainException>(() => new CanadaChildBenefit(Dollars(7000m), Dollars(6000m), Dollars(40000m), Dollars(80000m), one, one, one, null!));
    }
}
