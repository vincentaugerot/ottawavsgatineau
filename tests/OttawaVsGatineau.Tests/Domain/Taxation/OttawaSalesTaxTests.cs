using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OttawaSalesTaxTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Basket.ShouldBe(HalfwayBasket());
        value.Hst.ShouldBe(ValidHst);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_basket_and_a_missing_or_negative_HST()
    {
        Should.Throw<DomainException>(() => new OttawaSalesTax(null!, ValidHst));
        Should.Throw<DomainException>(() => new OttawaSalesTax(HalfwayBasket(), null!));
        Should.Throw<DomainException>(() => new OttawaSalesTax(HalfwayBasket(), new Money(-1m)));
    }

    [Fact]
    public void Its_total_is_the_HST_and_its_trace_the_basket_then_the_HST_and_the_total()
    {
        var value = Valid();

        value.Total.ShouldBe(ValidHst);
        value.Trace.Steps.Select(step => step.LineId).ShouldBe(
            [.. HalfwayBasket().Trace.Steps.Select(step => step.LineId), OntarioSalesTaxRates.HstLine, OttawaSalesTax.TotalLine]);
        value.Trace.Step(OntarioSalesTaxRates.HstLine).Amount.ShouldBe(ValidHst);
        value.Trace.Step(OttawaSalesTax.TotalLine).Label.ShouldBe("Taxes de vente de l'année");
    }

    private static OttawaSalesTax Valid() => new(HalfwayBasket(), ValidHst);

    private static Money ValidHst => Dollars(477.40m);
}
