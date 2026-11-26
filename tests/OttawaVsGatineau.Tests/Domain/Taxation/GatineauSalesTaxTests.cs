using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class GatineauSalesTaxTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Basket.ShouldBe(HalfwayBasket());
        value.Gst.ShouldBe(ValidGst);
        value.Qst.ShouldBe(ValidQst);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_basket_and_a_missing_or_negative_tax()
    {
        Should.Throw<DomainException>(() => new GatineauSalesTax(null!, ValidGst, ValidQst));
        Should.Throw<DomainException>(() => new GatineauSalesTax(HalfwayBasket(), null!, ValidQst));
        Should.Throw<DomainException>(() => new GatineauSalesTax(HalfwayBasket(), ValidGst, new Money(-1m)));
    }

    [Fact]
    public void Its_total_is_the_GST_and_the_QST_and_its_trace_the_basket_then_each_tax_and_the_total()
    {
        var value = Valid();

        value.Total.ShouldBe(Dollars(541.43m));
        value.Trace.Steps.Select(step => step.LineId).ShouldBe(
            [.. HalfwayBasket().Trace.Steps.Select(step => step.LineId), QuebecSalesTaxRates.GstLine, QuebecSalesTaxRates.QstLine, OttawaSalesTax.TotalLine]);
        value.Trace.Step(OttawaSalesTax.TotalLine).Amount.ShouldBe(Dollars(541.43m));
    }

    private static GatineauSalesTax Valid() => new(HalfwayBasket(), ValidGst, ValidQst);

    private static Money ValidGst => Dollars(187m);
    private static Money ValidQst => Dollars(354.43m);
}
