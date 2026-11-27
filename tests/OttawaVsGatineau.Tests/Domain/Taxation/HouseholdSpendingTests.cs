using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

// The basket of a household (docs/methods/panier.md, section 7), on the sample of SalesTaxSamples, whose expected amounts are computed by
// hand in its comment: 2,5 times the first quintile halfway between the quintiles 2 and 3, the first alone at the bottom, the last alone
// at the top.
public sealed class HouseholdSpendingTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.SurveyPriceIndex.ShouldBe(Survey());
        value.IncomePriceIndex.ShouldBe(Income());
        value.BasketPriceIndex.ShouldBe(Basket());
        value.Quintiles.ShouldBe(ValidQuintiles);
        value.CoupleWithChildren.ShouldBe(CoupleWithChildren());
        value.LoneParent.ShouldBe(LoneParent());
        value.StoreFood.ShouldBe(StoreFood());
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Quintiles()
    {
        Should.Throw<DomainException>(() => Create(null!, CoupleWithChildren(), LoneParent()));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Quintiles()
    {
        Should.Throw<DomainException>(() => Create([default!], CoupleWithChildren(), LoneParent()));
    }

    [Fact]
    public void Refuses_a_missing_CoupleWithChildren()
    {
        Should.Throw<DomainException>(() => Create(ValidQuintiles, null!, LoneParent()));
    }

    [Fact]
    public void Refuses_a_missing_value_in_CoupleWithChildren()
    {
        Should.Throw<DomainException>(() => Create(ValidQuintiles, [default!], LoneParent()));
    }

    [Fact]
    public void Refuses_a_missing_LoneParent()
    {
        Should.Throw<DomainException>(() => Create(ValidQuintiles, CoupleWithChildren(), null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_LoneParent()
    {
        Should.Throw<DomainException>(() => Create(ValidQuintiles, CoupleWithChildren(), [default!]));
    }

    [Fact]
    public void Refuses_another_count_of_quintiles_or_mean_incomes_that_do_not_rise()
    {
        Should.Throw<DomainException>(() => Create(ValidQuintiles.Take(4), CoupleWithChildren(), LoneParent()));
        Should.Throw<DomainException>(() => Create([Quintile(1), Quintile(3), Quintile(2), Quintile(4), Quintile(5)], CoupleWithChildren(), LoneParent()));
    }

    [Fact]
    public void Refuses_a_type_of_household_that_spends_on_another_category_or_twice_on_one()
    {
        Should.Throw<DomainException>(() => Create(ValidQuintiles, [Spent(BasketCategory.Pets, 10m)], LoneParent()));
        Should.Throw<DomainException>(() => Create(ValidQuintiles, CoupleWithChildren(), [.. LoneParent(), .. LoneParent()]));
    }

    [Fact]
    public void Refuses_a_missing_price_index_or_food_and_a_basket_before_its_survey()
    {
        Should.Throw<DomainException>(() => new HouseholdSpending(null!, Income(), Basket(), ValidQuintiles, CoupleWithChildren(), LoneParent(), StoreFood()));
        Should.Throw<DomainException>(() => new HouseholdSpending(Survey(), Income(), new PriceIndex(2022, 99m), ValidQuintiles, CoupleWithChildren(), LoneParent(), StoreFood()));
        Should.Throw<DomainException>(() => new HouseholdSpending(Survey(), Income(), Basket(), ValidQuintiles, CoupleWithChildren(), LoneParent(), null!));
    }

    [Fact]
    public void Brings_the_mean_income_of_each_quintile_into_the_dollars_of_the_survey()
    {
        Valid().MeanIncomesInSurveyDollars.ShouldBe([12000m, 24000m, 36000m, 48000m, 80000m]);
    }

    [Fact]
    public void Interpolates_between_the_two_quintiles_that_frame_the_income_in_the_dollars_of_the_survey()
    {
        var basket = Valid().BasketOf(Dollars(33000m), BasketHousehold.WithoutChildren);

        basket.ReferenceIncome.ShouldBe(Dollars(30000m));
        basket.Quintiles.ShouldBe([2, 3]);
        (basket.General, basket.ChildrensClothing, basket.Books, basket.OtherPaperArticles).ShouldBe((Dollars(3465m), Money.Zero, Dollars(110m), Dollars(165m)));
        basket.Total.ShouldBe(Dollars(3740m));
        basket.HouseholdCategories.ShouldBeEmpty();
        (basket.SurveyYear, basket.BasketYear).ShouldBe((2023, 2025));
    }

    [Theory]
    [InlineData(0, 1, 1386, 44, 66)]
    [InlineData(200000, 5, 6930, 220, 330)]
    public void Takes_the_first_or_the_last_quintile_alone_outside_their_mean_incomes(decimal income, int quintile, decimal general, decimal books, decimal paper)
    {
        var basket = Valid().BasketOf(Dollars(income), BasketHousehold.WithoutChildren);

        basket.Quintiles.ShouldBe([quintile]);
        (basket.General, basket.Books, basket.OtherPaperArticles).ShouldBe((Dollars(general), Dollars(books), Dollars(paper)));
    }

    [Fact]
    public void A_couple_with_children_takes_the_spending_of_its_type_on_the_categories_of_the_children()
    {
        var basket = Valid().BasketOf(Dollars(33000m), BasketHousehold.CoupleWithChildren);

        (basket.General, basket.ChildrensClothing).ShouldBe((Dollars(3795m), Dollars(770m)));
        basket.HouseholdCategories.ShouldBe([BasketCategory.ChildrensClothing, BasketCategory.Toys]);
    }

    [Fact]
    public void A_parent_alone_leaves_the_toys_that_its_type_suppresses_in_the_recreation_equipment()
    {
        var basket = Valid().BasketOf(Dollars(33000m), BasketHousehold.LoneParent);

        (basket.General, basket.ChildrensClothing).ShouldBe((Dollars(3602.50m), Dollars(440m)));
        basket.HouseholdCategories.ShouldBe([BasketCategory.ChildrensClothing]);
    }

    [Fact]
    public void Refuses_a_missing_or_negative_income_and_an_unknown_type_of_household()
    {
        Should.Throw<DomainException>(() => Valid().BasketOf(null!, BasketHousehold.WithoutChildren));
        Should.Throw<DomainException>(() => Valid().BasketOf(new Money(-1m), BasketHousehold.WithoutChildren));
        Should.Throw<DomainException>(() => Valid().BasketOf(Dollars(33000m), (BasketHousehold)0));
    }

    private static HouseholdSpending Valid() => Spending();

    private static HouseholdSpending Create(IEnumerable<SpendingQuintile> quintiles, IEnumerable<CategorySpending> coupleWithChildren, IEnumerable<CategorySpending> loneParent) =>
        new(Survey(), Income(), Basket(), quintiles, coupleWithChildren, loneParent, StoreFood());

    private static SpendingQuintile[] ValidQuintiles => [.. Enumerable.Range(1, 5).Select(Quintile)];
}
