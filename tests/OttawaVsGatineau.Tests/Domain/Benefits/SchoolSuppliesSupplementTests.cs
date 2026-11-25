using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class SchoolSuppliesSupplementTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var supplement = SchoolSupplies();

        supplement.Amount.ShouldBe(Dollars(120m));
        supplement.MinimumAge.ShouldBe(4);
        supplement.MaximumAge.ShouldBe(16);
        supplement.AgeMonth.ShouldBe(9);
        supplement.AgeDay.ShouldBe(30);
        supplement.ShouldBe(SchoolSupplies());
    }

    [Fact]
    public void Gives_its_amount_for_each_child_of_its_ages_and_nothing_without_one()
    {
        SchoolSupplies().ChildrenOf([3, 4, 10, 16, 17]).ShouldBe(3);
        SchoolSupplies().For([3, 4, 10, 16, 17]).ShouldBe(Dollars(360m));
        SchoolSupplies().For([2, 17]).ShouldBeNull();
        SchoolSupplies().For([]).ShouldBeNull();
        Should.Throw<DomainException>(() => SchoolSupplies().For(null!));
    }

    [Fact]
    public void Refuses_an_amount_that_is_not_positive_ages_out_of_order_and_a_day_that_is_not_of_the_year()
    {
        Should.Throw<DomainException>(() => new SchoolSuppliesSupplement(Dollars(0m), 4, 16, 9, 30));
        Should.Throw<DomainException>(() => new SchoolSuppliesSupplement(null!, 4, 16, 9, 30));
        Should.Throw<DomainException>(() => new SchoolSuppliesSupplement(Dollars(120m), -1, 16, 9, 30));
        Should.Throw<DomainException>(() => new SchoolSuppliesSupplement(Dollars(120m), 16, 4, 9, 30));
        Should.Throw<DomainException>(() => new SchoolSuppliesSupplement(Dollars(120m), 4, 16, 13, 30));
        Should.Throw<DomainException>(() => new SchoolSuppliesSupplement(Dollars(120m), 4, 16, 9, 31));
        Should.Throw<DomainException>(() => new SchoolSuppliesSupplement(Dollars(120m), 4, 16, 9, 0));
        new SchoolSuppliesSupplement(Dollars(120m), 4, 4, 2, 29).For([4]).ShouldBe(Dollars(120m));
    }
}
