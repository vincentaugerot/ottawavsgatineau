using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class SalesTaxBasketTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.SurveyYear.ShouldBe(ValidSurveyYear);
        value.BasketYear.ShouldBe(ValidBasketYear);
        value.ReferenceIncome.ShouldBe(ValidReferenceIncome);
        value.General.ShouldBe(ValidGeneral);
        value.ChildrensClothing.ShouldBe(ValidChildrensClothing);
        value.Books.ShouldBe(ValidBooks);
        value.OtherPaperArticles.ShouldBe(ValidOtherPaperArticles);
        value.Household.ShouldBe(ValidHousehold);
        value.Quintiles.ShouldBe(ValidQuintiles);
        value.HouseholdCategories.ShouldBe(ValidHouseholdCategories);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Quintiles()
    {
        Should.Throw<DomainException>(() => Create(ValidHousehold, null!, ValidHouseholdCategories));
    }

    [Fact]
    public void Refuses_a_missing_HouseholdCategories()
    {
        Should.Throw<DomainException>(() => Create(ValidHousehold, ValidQuintiles, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_HouseholdCategories()
    {
        Should.Throw<DomainException>(() => Create(ValidHousehold, ValidQuintiles, [default!]));
    }

    [Fact]
    public void Its_total_is_the_sum_of_its_four_lines()
    {
        Valid().Total.ShouldBe(Dollars(4840m));
    }

    [Fact]
    public void Its_trace_gives_its_income_its_four_lines_and_its_total_with_the_years_of_their_dollars()
    {
        var trace = Valid().Trace;

        trace.Steps.Select(step => (step.LineId, step.Amount)).ShouldBe(
        [
            (SalesTaxBasket.ReferenceIncomeLine, ValidReferenceIncome),
            (SalesTaxBasket.GeneralLine, ValidGeneral),
            (SalesTaxBasket.ChildrensClothingLine, ValidChildrensClothing),
            (SalesTaxBasket.BooksLine, ValidBooks),
            (SalesTaxBasket.OtherPaperArticlesLine, ValidOtherPaperArticles),
            (SalesTaxBasket.TotalLine, Dollars(4840m)),
        ]);
        trace.Step(SalesTaxBasket.ReferenceIncomeLine).Label.ShouldBe("Revenu du foyer qui situe son panier, en dollars de 2023");
        trace.Step(SalesTaxBasket.TotalLine).Label.ShouldBe("Panier taxable d'au moins un côté, en dollars de 2025");
    }

    [Fact]
    public void Refuses_years_outside_the_calendar_or_a_basket_before_its_survey()
    {
        Should.Throw<DomainException>(() => new SalesTaxBasket(0, ValidBasketYear, ValidReferenceIncome, ValidGeneral, ValidChildrensClothing, ValidBooks, ValidOtherPaperArticles, ValidHousehold, ValidQuintiles, ValidHouseholdCategories));
        Should.Throw<DomainException>(() => new SalesTaxBasket(ValidBasketYear, ValidSurveyYear, ValidReferenceIncome, ValidGeneral, ValidChildrensClothing, ValidBooks, ValidOtherPaperArticles, ValidHousehold, ValidQuintiles, ValidHouseholdCategories));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => new SalesTaxBasket(ValidSurveyYear, ValidBasketYear, null!, ValidGeneral, ValidChildrensClothing, ValidBooks, ValidOtherPaperArticles, ValidHousehold, ValidQuintiles, ValidHouseholdCategories));
        Should.Throw<DomainException>(() => new SalesTaxBasket(ValidSurveyYear, ValidBasketYear, ValidReferenceIncome, ValidGeneral, ValidChildrensClothing, new Money(-0.01m), ValidOtherPaperArticles, ValidHousehold, ValidQuintiles, ValidHouseholdCategories));
    }

    [Theory]
    [InlineData(new int[0])]
    [InlineData(new[] { 0 })]
    [InlineData(new[] { 6 })]
    [InlineData(new[] { 2, 4 })]
    [InlineData(new[] { 1, 2, 3 })]
    public void Refuses_quintiles_that_are_not_one_or_two_that_follow_each_other(int[] quintiles)
    {
        Should.Throw<DomainException>(() => Create(ValidHousehold, quintiles, ValidHouseholdCategories));
    }

    [Fact]
    public void Refuses_categories_of_its_type_of_household_that_are_not_distinct_categories_of_the_children_or_without_children()
    {
        Should.Throw<DomainException>(() => Create(ValidHousehold, ValidQuintiles, [BasketCategory.Books]));
        Should.Throw<DomainException>(() => Create(ValidHousehold, ValidQuintiles, [BasketCategory.Toys, BasketCategory.Toys]));
        Should.Throw<DomainException>(() => Create(BasketHousehold.WithoutChildren, ValidQuintiles, [BasketCategory.Toys]));
        Should.Throw<DomainException>(() => Create((BasketHousehold)0, ValidQuintiles, []));
    }

    // A valid SalesTaxBasket, that of the couple with children of HouseholdSpendingTests.
    private static SalesTaxBasket Valid() => Create(ValidHousehold, ValidQuintiles, ValidHouseholdCategories);

    private static SalesTaxBasket Create(BasketHousehold household, IEnumerable<int> quintiles, IEnumerable<BasketCategory> householdCategories) =>
        new(ValidSurveyYear, ValidBasketYear, ValidReferenceIncome, ValidGeneral, ValidChildrensClothing, ValidBooks, ValidOtherPaperArticles, household, quintiles, householdCategories);

    private static int ValidSurveyYear => 2023;
    private static int ValidBasketYear => 2025;
    private static Money ValidReferenceIncome => Dollars(30000m);
    private static Money ValidGeneral => Dollars(3795m);
    private static Money ValidChildrensClothing => Dollars(770m);
    private static Money ValidBooks => Dollars(110m);
    private static Money ValidOtherPaperArticles => Dollars(165m);
    private static BasketHousehold ValidHousehold => BasketHousehold.CoupleWithChildren;
    private static int[] ValidQuintiles => [2, 3];
    private static BasketCategory[] ValidHouseholdCategories => [BasketCategory.ChildrensClothing, BasketCategory.Toys];
}
