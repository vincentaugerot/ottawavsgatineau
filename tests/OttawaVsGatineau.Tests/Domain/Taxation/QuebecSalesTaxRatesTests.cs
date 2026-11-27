using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecSalesTaxRatesTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.GstRate.ShouldBe(ValidGstRate);
        value.QstRate.ShouldBe(ValidQstRate);
        value.BooksQstRate.ShouldBe(ValidBooksQstRate);
        value.OtherPaperArticlesQst.ShouldBe(ValidOtherPaperArticlesQst);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_OtherPaperArticlesQst()
    {
        Should.Throw<DomainException>(() => Create(ValidGstRate, ValidQstRate, ValidBooksQstRate, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_OtherPaperArticlesQst()
    {
        Should.Throw<DomainException>(() => Create(ValidGstRate, ValidQstRate, ValidBooksQstRate, [default!]));
    }

    [Fact]
    public void Refuses_a_missing_rate_no_period_or_a_period_that_does_not_follow_the_one_before()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidQstRate, ValidBooksQstRate, ValidOtherPaperArticlesQst));
        Should.Throw<DomainException>(() => Create(ValidGstRate, null!, ValidBooksQstRate, ValidOtherPaperArticlesQst));
        Should.Throw<DomainException>(() => Create(ValidGstRate, ValidQstRate, null!, ValidOtherPaperArticlesQst));
        Should.Throw<DomainException>(() => Create(ValidGstRate, ValidQstRate, ValidBooksQstRate, []));
        Should.Throw<DomainException>(() => Create(ValidGstRate, ValidQstRate, ValidBooksQstRate, [.. ValidOtherPaperArticlesQst.Reverse()]));
    }

    [Fact]
    public void Covers_the_years_whose_every_day_its_periods_cover()
    {
        Valid().Covers(2026).ShouldBeTrue();
        Valid().Covers(2027).ShouldBeFalse();
    }

    [Fact]
    public void The_GST_is_on_the_whole_basket_and_the_QST_on_each_line_at_its_rate_the_paper_prorated_to_its_days()
    {
        // GST 5 % of 3 740; QST 9,975 % of 3 465, none on the books, 165 at 9,975 % for 195 days of 365: 345,63375 + 8,79303.
        var tax = Valid().On(HalfwayBasket(), 2026);

        (tax.Gst, tax.Qst).ShouldBe((Dollars(187m), Dollars(354.43m)));
        Valid().On(Spending().BasketOf(Dollars(33000m), BasketHousehold.CoupleWithChildren), 2026).Qst.ShouldBe(Dollars(464.15m));
    }

    [Fact]
    public void Refuses_a_year_its_periods_do_not_cover()
    {
        Should.Throw<DomainException>(() => Valid().On(HalfwayBasket(), 2027));
    }

    private static QuebecSalesTaxRates Valid() => Create(ValidGstRate, ValidQstRate, ValidBooksQstRate, ValidOtherPaperArticlesQst);

    private static QuebecSalesTaxRates Create(Rate gstRate, Rate qstRate, Rate booksQstRate, IEnumerable<SalesTaxPeriod> otherPaperArticlesQst) =>
        new(gstRate, qstRate, booksQstRate, otherPaperArticlesQst);

    private static Rate ValidGstRate => new(0.05m);
    private static Rate ValidQstRate => new(0.09975m);
    private static Rate ValidBooksQstRate => new(0m);
    private static SalesTaxPeriod[] ValidOtherPaperArticlesQst => PaperPeriods();
}
