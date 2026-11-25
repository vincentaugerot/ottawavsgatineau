using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class GroceriesBenefitAmountTests
{
    [Fact]
    public void Its_benefit_adds_its_amounts_less_the_reduction_and_its_trace_has_the_line_of_the_children_only_with_children()
    {
        var family = new GroceriesBenefitAmount(Dollars(400m), Dollars(600m), Dollars(200m), Dollars(250m));

        family.Benefit.ShouldBe(Dollars(950m));
        family.Trace.Steps.Select(step => step.LineId).ShouldBe(
        [
            "benefits.groceries.base-amount", "benefits.groceries.child-amount", "benefits.groceries.single-supplement",
            "benefits.groceries.reduction", "benefits.groceries.benefit",
        ]);
        family.Trace.Step("benefits.groceries.benefit").Amount.ShouldBe(Dollars(950m));

        var alone = new GroceriesBenefitAmount(Dollars(400m), null, Dollars(100m), Dollars(0m));
        alone.Benefit.ShouldBe(Dollars(500m));
        alone.Trace.FindStep("benefits.groceries.child-amount").ShouldBeNull();
        new GroceriesBenefitAmount(Dollars(800m), null, Dollars(0m), Dollars(2750m)).Benefit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_amounts_of_the_adults_that_are_not_positive_children_of_nothing_and_negative_amounts()
    {
        Should.Throw<DomainException>(() => new GroceriesBenefitAmount(Dollars(0m), null, Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new GroceriesBenefitAmount(Dollars(400m), Dollars(0m), Dollars(0m), Dollars(0m))).Message.ShouldContain("omit them");
        Should.Throw<DomainException>(() => new GroceriesBenefitAmount(Dollars(400m), null, Dollars(-1m), Dollars(0m)));
        Should.Throw<DomainException>(() => new GroceriesBenefitAmount(Dollars(400m), null, Dollars(0m), Dollars(-1m)));
        Should.Throw<DomainException>(() => new GroceriesBenefitAmount(Dollars(400m), null, null!, Dollars(0m)));
    }
}
