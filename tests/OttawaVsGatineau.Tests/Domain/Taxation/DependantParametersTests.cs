using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class DependantParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Dependants();

        value.Year.ShouldBe(2026);
        value.FederalEligibleDependant.ShouldBe(FederalEligibleDependantAmount());
        value.OntarioEligibleDependant.ShouldBe(OntarioEligibleDependantAmount());
        value.OntarioDependantChild.ShouldBe(OntarioDependantChildReduction());
        value.ShouldBe(Dependants());
    }

    [Fact]
    public void Refuses_a_year_outside_the_century_and_a_missing_amount()
    {
        Should.Throw<DomainException>(() => new DependantParameters(1999, FederalEligibleDependantAmount(), OntarioEligibleDependantAmount(), OntarioDependantChildReduction()))
            .Message.ShouldContain("1999");
        Should.Throw<DomainException>(() => new DependantParameters(2026, null!, OntarioEligibleDependantAmount(), OntarioDependantChildReduction()))
            .Message.ShouldContain("federal amount for an eligible dependant");
        Should.Throw<DomainException>(() => new DependantParameters(2026, FederalEligibleDependantAmount(), null!, OntarioDependantChildReduction()))
            .Message.ShouldContain("Ontario amount for an eligible dependant");
        Should.Throw<DomainException>(() => new DependantParameters(2026, FederalEligibleDependantAmount(), OntarioEligibleDependantAmount(), null!))
            .Message.ShouldContain("each dependent child");
    }

    [Fact]
    public void Gives_a_parent_without_spouse_both_amounts_for_a_child_without_income_and_the_reduction_for_its_children()
    {
        Dependants().FederalEligibleDependantAmountOf(Dollars(50000m)).ShouldBe(Dollars(15000m));
        Dependants().FederalEligibleDependantAmountOf(Dollars(200000m)).ShouldBe(Dollars(14000m));
        Dependants().OntarioEligibleDependantAmountOf().ShouldBe(Dollars(11000m));
        Dependants().OntarioDependantChildrenAmountOf(2).ShouldBe(Dollars(1000m));
    }

    // ON428, lines 74 to 76: the spouse of the highest net income claims the reduction for the children, adult 1 on a tie.
    [Theory]
    [InlineData(80000, 50000, 1000, 0)]
    [InlineData(50000, 80000, 0, 1000)]
    [InlineData(60000, 60000, 1000, 0)]
    public void Gives_the_reduction_for_the_children_of_a_couple_to_the_spouse_of_the_highest_net_income(
        decimal first, decimal second, decimal firstAmount, decimal secondAmount)
    {
        Dependants().OntarioDependantChildrenAmounts(Dollars(first), Dollars(second), 2).ShouldBe((Dollars(firstAmount), Dollars(secondAmount)));
    }
}
