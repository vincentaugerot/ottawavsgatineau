using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class SalesTaxParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Year.ShouldBe(ValidYear);
        value.Spending.ShouldBe(Spending());
        value.Ontario.ShouldBe(Ontario());
        value.Quebec.ShouldBe(Quebec());
        value.ShouldBe(Valid());
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_century(int year)
    {
        Should.Throw<DomainException>(() => new SalesTaxParameters(year, Spending(), Ontario(), Quebec()));
    }

    [Fact]
    public void Refuses_a_missing_part()
    {
        Should.Throw<DomainException>(() => new SalesTaxParameters(ValidYear, null!, Ontario(), Quebec()));
        Should.Throw<DomainException>(() => new SalesTaxParameters(ValidYear, Spending(), null!, Quebec()));
        Should.Throw<DomainException>(() => new SalesTaxParameters(ValidYear, Spending(), Ontario(), null!));
    }

    [Fact]
    public void Refuses_a_basket_in_dollars_of_its_own_year_and_periods_that_do_not_cover_it()
    {
        Should.Throw<DomainException>(() => new SalesTaxParameters(2025, Spending(), Ontario(), Quebec()));
        Should.Throw<DomainException>(() => new SalesTaxParameters(2027, Spending(), Ontario(), Quebec()));
    }

    [Fact]
    public void Computes_the_taxes_of_each_side_on_the_same_basket()
    {
        var ottawa = Valid().InOttawa(Dollars(33000m), BasketHousehold.WithoutChildren);
        var gatineau = Valid().InGatineau(Dollars(33000m), BasketHousehold.WithoutChildren);

        ottawa.Basket.ShouldBe(gatineau.Basket);
        (ottawa.Total, gatineau.Total).ShouldBe((Dollars(477.40m), Dollars(541.43m)));
        Valid().InGatineau(Dollars(33000m), BasketHousehold.LoneParent).Total.ShouldBe(Dollars(627.91m));
    }

    private static SalesTaxParameters Valid() => Parameters();

    private static int ValidYear => 2026;
}
