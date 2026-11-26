using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class CanadaChildBenefitTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.MaximumPerChildUnder6.ShouldBe(ValidMaximumPerChildUnder6);
        value.MaximumPerChild6To17.ShouldBe(ValidMaximumPerChild6To17);
        value.FirstReductionThreshold.ShouldBe(ValidFirstReductionThreshold);
        value.SecondReductionThreshold.ShouldBe(ValidSecondReductionThreshold);
        value.Reductions.ShouldBe(ValidReductions);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Differs_from_one_whose_reductions_differ_or_come_in_another_order()
    {
        Valid().ShouldNotBe(Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, ValidReductions[..3]));
        Valid().ShouldNotBe(Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, [.. ValidReductions.Reverse()]));
    }

    [Fact]
    public void Refuses_a_missing_Reductions()
    {
        Should.Throw<DomainException>(() => Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Reductions()
    {
        Should.Throw<DomainException>(() => Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, [default!]));
    }

    [Fact]
    public void Refuses_no_reduction()
    {
        Should.Throw<DomainException>(() => Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, []))
            .Message.ShouldContain("one child at least");
    }

    [Fact]
    public void Refuses_a_maximum_that_is_not_positive_and_thresholds_missing_or_out_of_order()
    {
        Should.Throw<DomainException>(() => Create(Dollars(0m), ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, ValidReductions));
        Should.Throw<DomainException>(() => Create(null!, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, ValidReductions));
        Should.Throw<DomainException>(() => Create(ValidMaximumPerChildUnder6, Dollars(0m), ValidFirstReductionThreshold, ValidSecondReductionThreshold, ValidReductions));
        Should.Throw<DomainException>(() => Create(ValidMaximumPerChildUnder6, null!, ValidFirstReductionThreshold, ValidSecondReductionThreshold, ValidReductions));
        Should.Throw<DomainException>(() => Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, Dollars(0m), ValidSecondReductionThreshold, ValidReductions));
        Should.Throw<DomainException>(() => Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidFirstReductionThreshold, ValidReductions))
            .Message.ShouldContain("not above the first");
        Should.Throw<DomainException>(() => Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, null!, ValidReductions));
    }

    [Theory]
    [InlineData(1, 0.07)]
    [InlineData(2, 0.13)]
    [InlineData(3, 0.19)]
    [InlineData(4, 0.23)]
    [InlineData(7, 0.23)]
    public void Reduces_at_the_rates_of_the_number_of_children_the_last_reduction_for_its_number_or_more(int children, decimal firstRate)
    {
        Valid().ReductionFor(children).FirstRate.Fraction.ShouldBe(firstRate);
    }

    [Fact]
    public void Holds_the_last_reduction_for_its_number_of_children_or_more_whatever_their_count()
    {
        var two = Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, ValidReductions[..2]);

        two.ReductionFor(1).ShouldBe(ValidReductions[0]);
        two.ReductionFor(2).ShouldBe(ValidReductions[1]);
        two.ReductionFor(5).ShouldBe(ValidReductions[1]);
        Should.Throw<DomainException>(() => two.ReductionFor(0)).Message.ShouldContain("at least one child");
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
        var amount = Valid().For([3, 8], Dollars(income));

        amount.BaseAmount.ShouldBe(Dollars(13000m));
        amount.Reduction.ShouldBe(Dollars(reduction));
        amount.Benefit.ShouldBe(Dollars(benefit));
    }

    [Fact]
    public void A_child_of_6_has_the_second_maximum_and_a_reduction_above_the_maximum_leaves_nothing()
    {
        Valid().For([5, 6, 17], Dollars(0m)).BaseAmount.ShouldBe(Dollars(19000m));
        // 2 800 $ plus 3 % of 220 000 $, above the 7 000 $ of one child.
        var amount = Valid().For([0], Dollars(300000m));
        amount.Reduction.ShouldBe(Dollars(9400m));
        amount.Benefit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_no_child_a_child_of_18_or_more_and_a_missing_or_negative_income()
    {
        Should.Throw<DomainException>(() => Valid().For([], Dollars(30000m))).Message.ShouldContain("at least one child");
        Should.Throw<DomainException>(() => Valid().For([18], Dollars(30000m))).Message.ShouldContain("under 18");
        Should.Throw<DomainException>(() => Valid().For([-1], Dollars(30000m)));
        Should.Throw<DomainException>(() => Valid().For(null!, Dollars(30000m)));
        Should.Throw<DomainException>(() => Valid().For([3], null!));
        Should.Throw<DomainException>(() => Valid().For([3], Dollars(-1m)));
    }

    // A valid CanadaChildBenefit, built anew at each call from the valid value of each field below: the samples of the module
    // (BenefitsSamples.CanadaChild).
    private static CanadaChildBenefit Valid() => Create(ValidMaximumPerChildUnder6, ValidMaximumPerChild6To17, ValidFirstReductionThreshold, ValidSecondReductionThreshold, ValidReductions);

    private static CanadaChildBenefit Create(Money maximumPerChildUnder6, Money maximumPerChild6To17, Money firstReductionThreshold, Money secondReductionThreshold, IEnumerable<CanadaChildBenefitReduction> reductions) =>
        new(maximumPerChildUnder6, maximumPerChild6To17, firstReductionThreshold, secondReductionThreshold, reductions);

    private static Money ValidMaximumPerChildUnder6 => Dollars(7000m);
    private static Money ValidMaximumPerChild6To17 => Dollars(6000m);
    private static Money ValidFirstReductionThreshold => Dollars(40000m);
    private static Money ValidSecondReductionThreshold => Dollars(80000m);
    private static CanadaChildBenefitReduction[] ValidReductions => CanadaChildReductions();
}
