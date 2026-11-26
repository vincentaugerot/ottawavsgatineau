using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioSalesTaxRatesTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.HstRate.ShouldBe(ValidHstRate);
        value.BooksRebate.ShouldBe(ValidBooksRebate);
        value.ChildrensClothingRebate.ShouldBe(ValidChildrensClothingRebate);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_rate_and_a_rebate_above_the_HST()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidBooksRebate, ValidChildrensClothingRebate));
        Should.Throw<DomainException>(() => Create(ValidHstRate, null!, ValidChildrensClothingRebate));
        Should.Throw<DomainException>(() => Create(ValidHstRate, ValidBooksRebate, null!));
        Should.Throw<DomainException>(() => Create(ValidHstRate, new Rate(0.14m), ValidChildrensClothingRebate));
        Should.Throw<DomainException>(() => Create(ValidHstRate, ValidBooksRebate, new Rate(0.14m)));
    }

    [Fact]
    public void The_HST_is_the_full_rate_on_the_general_and_paper_lines_and_the_rate_less_its_rebate_on_the_children_clothing_and_books()
    {
        // 13 % of 3 795 + 165, 5 % of 770 and of 110: 514,80 + 38,50 + 5,50.
        var tax = Valid().On(Spending().BasketOf(Dollars(33000m), BasketHousehold.CoupleWithChildren));

        tax.Hst.ShouldBe(Dollars(558.80m));
        Valid().On(HalfwayBasket()).Hst.ShouldBe(Dollars(477.40m));
    }

    private static OntarioSalesTaxRates Valid() => Create(ValidHstRate, ValidBooksRebate, ValidChildrensClothingRebate);

    private static OntarioSalesTaxRates Create(Rate hstRate, Rate booksRebate, Rate childrensClothingRebate) =>
        new(hstRate, booksRebate, childrensClothingRebate);

    private static Rate ValidHstRate => new(0.13m);
    private static Rate ValidBooksRebate => new(0.08m);
    private static Rate ValidChildrensClothingRebate => new(0.08m);
}
