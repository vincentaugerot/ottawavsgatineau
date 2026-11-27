using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Tests.Domain.Sources;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

public sealed class CitedBasketValueTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Quintile.ShouldBeNull();
        value.Household.ShouldBe(ValidHousehold);
        value.Category.ShouldBe(ValidCategory);
        value.Value.ShouldBe(ValidValue);
        value.ShouldBe(Valid());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Refuses_a_quintile_outside_1_to_5(int quintile)
    {
        Should.Throw<DomainException>(() => Create(quintile, null, null, ValidValue));
    }

    [Fact]
    public void Refuses_a_type_of_household_without_its_category_a_category_without_its_type_or_with_a_quintile()
    {
        Should.Throw<DomainException>(() => Create(null, ValidHousehold, null, ValidValue));
        Should.Throw<DomainException>(() => Create(null, null, ValidCategory, ValidValue));
        Should.Throw<DomainException>(() => Create(2, ValidHousehold, ValidCategory, ValidValue));
    }

    [Fact]
    public void Refuses_a_household_without_children_another_category_unknown_values_and_a_missing_value()
    {
        Should.Throw<DomainException>(() => Create(null, BasketHousehold.WithoutChildren, ValidCategory, ValidValue));
        Should.Throw<DomainException>(() => Create(null, ValidHousehold, BasketCategory.Books, ValidValue));
        Should.Throw<DomainException>(() => Create(null, (BasketHousehold)0, ValidCategory, ValidValue));
        Should.Throw<DomainException>(() => Create(null, ValidHousehold, (BasketCategory)0, ValidValue));
        Should.Throw<DomainException>(() => Create(null, null, null, null!));
    }

    [Fact]
    public void Is_read_by_every_basket_by_the_baskets_of_its_quintile_and_by_those_of_its_type_that_take_its_category()
    {
        var halfway = HalfwayBasket();
        var couple = Spending().BasketOf(Dollars(33000m), BasketHousehold.CoupleWithChildren);
        var loneParent = Spending().BasketOf(Dollars(33000m), BasketHousehold.LoneParent);

        Create(null, null, null, ValidValue).IsReadBy(halfway).ShouldBeTrue();
        Create(3, null, null, ValidValue).IsReadBy(halfway).ShouldBeTrue();
        Create(4, null, null, ValidValue).IsReadBy(halfway).ShouldBeFalse();
        Valid().IsReadBy(couple).ShouldBeTrue();
        Valid().IsReadBy(halfway).ShouldBeFalse();
        Create(null, BasketHousehold.LoneParent, BasketCategory.ChildrensClothing, ValidValue).IsReadBy(loneParent).ShouldBeTrue();
        Create(null, BasketHousehold.LoneParent, BasketCategory.Toys, ValidValue).IsReadBy(loneParent).ShouldBeFalse();
    }

    // A valid CitedBasketValue: the spending of the couples with children on the toys.
    private static CitedBasketValue Valid() => Create(null, ValidHousehold, ValidCategory, ValidValue);

    private static CitedBasketValue Create(int? quintile, BasketHousehold? household, BasketCategory? category, CitedValue value) =>
        new(quintile, household, category, value);

    private static BasketHousehold? ValidHousehold => BasketHousehold.CoupleWithChildren;
    private static BasketCategory? ValidCategory => BasketCategory.Toys;
    private static CitedValue ValidValue => SourcesSamples.CitedValue(313m);
}
