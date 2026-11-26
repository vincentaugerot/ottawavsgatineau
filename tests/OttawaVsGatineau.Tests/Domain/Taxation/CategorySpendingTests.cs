using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class CategorySpendingTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Category.ShouldBe(ValidCategory);
        value.Amount.ShouldBe(ValidAmount);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Accepts_a_spending_of_zero()
    {
        Create(ValidCategory, Money.Zero).Amount.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Refuses_a_category_outside_the_basket()
    {
        Should.Throw<DomainException>(() => Create((BasketCategory)0, ValidAmount));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => Create(ValidCategory, null!));
        Should.Throw<DomainException>(() => Create(ValidCategory, new Money(-1m)));
    }

    // A valid CategorySpending, built anew at each call from the valid value of each field below.
    private static CategorySpending Valid() => Create(ValidCategory, ValidAmount);

    private static CategorySpending Create(BasketCategory category, Money amount) =>
        new(category, amount);

    private static BasketCategory ValidCategory => BasketCategory.RestaurantFood;
    private static Money ValidAmount => new(2463m);
}
