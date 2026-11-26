using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class NaturalGasBillTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = EnbridgeBill();

        value.CustomerCharge.ShouldBe(Dollars(309m));
        value.Delivery.ShouldBe(Dollars(48m));
        value.Transportation.ShouldBe(Dollars(24m));
        value.Commodity.ShouldBe(Dollars(120m));
        value.CostAdjustment.ShouldBe(Dollars(1.50m));
        value.Hst.ShouldBe(Dollars(65.33m));
        value.ShouldBe(EnbridgeBill());
    }

    [Fact]
    public void Adds_the_HST_to_the_bill_and_traces_each_line()
    {
        var bill = EnbridgeBill();

        bill.BeforeTax.ShouldBe(Dollars(502.50m));
        bill.Total.ShouldBe(Dollars(567.83m));
        bill.Trace.Steps.Select(step => (step.LineId, step.Amount)).ShouldBe(
        [
            (NaturalGasBill.CustomerChargeLine, Dollars(309m)),
            (NaturalGasBill.DeliveryLine, Dollars(48m)),
            (NaturalGasBill.TransportationLine, Dollars(24m)),
            (NaturalGasBill.CommodityLine, Dollars(120m)),
            (NaturalGasBill.CostAdjustmentLine, Dollars(1.50m)),
            (NaturalGasBill.HstLine, Dollars(65.33m)),
            (NaturalGasBill.TotalLine, Dollars(567.83m)),
        ]);
    }

    [Fact]
    public void Takes_off_a_negative_cost_adjustment()
    {
        new NaturalGasBill(Dollars(300m), Dollars(48m), Dollars(24m), Dollars(120m), Dollars(-12m), Dollars(62.40m)).BeforeTax.ShouldBe(Dollars(480m));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_line_and_an_adjustment_that_takes_off_more_than_the_bill()
    {
        Should.Throw<DomainException>(() => new NaturalGasBill(Dollars(-1m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(0m))).Message.ShouldContain("customer charges");
        Should.Throw<DomainException>(() => new NaturalGasBill(Dollars(1m), Dollars(0m), null!, Dollars(0m), Dollars(0m), Dollars(0m))).Message.ShouldContain("transportation");
        Should.Throw<DomainException>(() => new NaturalGasBill(Dollars(1m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(-1m))).Message.ShouldContain("HST");
        Should.Throw<DomainException>(() => new NaturalGasBill(Dollars(1m), Dollars(0m), Dollars(0m), Dollars(0m), null!, Dollars(0m))).Message.ShouldContain("even zero");
        Should.Throw<DomainException>(() => new NaturalGasBill(Dollars(1m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(-1.01m), Dollars(0m))).Message.ShouldContain("takes off more");
    }
}
