using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class GroceriesAndEssentialsBenefitTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var benefit = Groceries();

        benefit.AdultAmount.ShouldBe(Dollars(400m));
        benefit.SpouseAmount.ShouldBe(Dollars(400m));
        benefit.ChildAmount.ShouldBe(Dollars(200m));
        benefit.SingleParentFirstChildAmount.ShouldBe(Dollars(400m));
        benefit.SingleSupplementMaximum.ShouldBe(Dollars(200m));
        benefit.SingleSupplementPhaseInThreshold.ShouldBe(Dollars(10000m));
        benefit.SingleSupplementPhaseInRate.ShouldBe(Percent(2m));
        benefit.ReductionThreshold.ShouldBe(Dollars(45000m));
        benefit.ReductionRate.ShouldBe(Percent(5m));
        benefit.ShouldBe(Groceries());
    }

    [Theory]
    [InlineData(5000, 0, 400)]
    // 2 % of 5 000 $ above the phase-in threshold.
    [InlineData(15000, 100, 500)]
    [InlineData(40000, 200, 600)]
    public void A_person_alone_without_children_has_its_supplement_phased_in_on_its_net_income(decimal income, decimal supplement, decimal benefit)
    {
        var amount = Groceries().For(false, 0, Dollars(income));

        amount.BaseAmount.ShouldBe(Dollars(400m));
        amount.ChildAmount.ShouldBeNull();
        amount.SingleSupplement.ShouldBe(Dollars(supplement));
        amount.Reduction.ShouldBe(Dollars(0m));
        amount.Benefit.ShouldBe(Dollars(benefit));
    }

    [Fact]
    public void A_parent_alone_has_its_first_child_at_the_amount_of_a_spouse_and_the_whole_supplement()
    {
        var amount = Groceries().For(false, 2, Dollars(50000m));

        amount.ChildAmount.ShouldBe(Dollars(600m));
        amount.SingleSupplement.ShouldBe(Dollars(200m));
        // 5 % of 5 000 $ above the reduction threshold.
        amount.Reduction.ShouldBe(Dollars(250m));
        amount.Benefit.ShouldBe(Dollars(950m));
    }

    [Fact]
    public void A_couple_has_the_amounts_of_both_adults_and_of_each_child_without_supplement()
    {
        var amount = Groceries().For(true, 3, Dollars(30000m));

        amount.BaseAmount.ShouldBe(Dollars(800m));
        amount.ChildAmount.ShouldBe(Dollars(600m));
        amount.SingleSupplement.ShouldBe(Dollars(0m));
        amount.Benefit.ShouldBe(Dollars(1400m));
    }

    [Fact]
    public void A_reduction_above_the_amounts_shows_whole_and_leaves_nothing()
    {
        var amount = Groceries().For(true, 0, Dollars(100000m));

        amount.Reduction.ShouldBe(Dollars(2750m));
        amount.Benefit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_a_negative_number_of_children_a_missing_or_negative_income_and_missing_parameters()
    {
        Should.Throw<DomainException>(() => Groceries().For(false, -1, Dollars(1m)));
        Should.Throw<DomainException>(() => Groceries().For(false, 0, null!));
        Should.Throw<DomainException>(() => Groceries().For(false, 0, Dollars(-1m)));
        Should.Throw<DomainException>(() => new GroceriesAndEssentialsBenefit(
            Dollars(0m), Dollars(400m), Dollars(200m), Dollars(400m), Dollars(200m), Dollars(10000m), Percent(2m), Dollars(45000m), Percent(5m)))
            .Message.ShouldContain("amount of the adult");
        Should.Throw<DomainException>(() => new GroceriesAndEssentialsBenefit(
            Dollars(400m), Dollars(400m), Dollars(200m), Dollars(400m), Dollars(200m), Dollars(10000m), null!, Dollars(45000m), Percent(5m)));
        Should.Throw<DomainException>(() => new GroceriesAndEssentialsBenefit(
            Dollars(400m), Dollars(400m), Dollars(200m), Dollars(400m), Dollars(200m), Dollars(10000m), Percent(2m), null!, Percent(5m)));
        Should.Throw<DomainException>(() => new GroceriesAndEssentialsBenefit(
            Dollars(400m), Dollars(400m), Dollars(200m), Dollars(400m), Dollars(200m), Dollars(10000m), Percent(2m), Dollars(45000m), null!));
    }
}
