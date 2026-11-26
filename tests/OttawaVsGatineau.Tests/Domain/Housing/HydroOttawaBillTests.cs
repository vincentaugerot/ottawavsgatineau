using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HydroOttawaBillTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = OttawaElectricityBill();

        value.Energy.ShouldBe(Dollars(1848m));
        value.Delivery.ShouldBe(Dollars(590.40m));
        value.Regulatory.ShouldBe(Dollars(63m));
        value.OntarioRebate.ShouldBe(Dollars(384.03m));
        value.Hst.ShouldBe(Dollars(275.26m));
        value.ShouldBe(OttawaElectricityBill());
    }

    [Fact]
    public void Takes_off_the_rebate_before_the_HST_and_traces_each_line()
    {
        var bill = OttawaElectricityBill();

        bill.BeforeTax.ShouldBe(Dollars(2117.37m));
        bill.Total.ShouldBe(Dollars(2392.63m));
        bill.Trace.Steps.Select(step => (step.LineId, step.Amount)).ShouldBe(
        [
            (HydroOttawaBill.EnergyLine, Dollars(1848m)),
            (HydroOttawaBill.DeliveryLine, Dollars(590.40m)),
            (HydroOttawaBill.RegulatoryLine, Dollars(63m)),
            (HydroOttawaBill.OntarioRebateLine, Dollars(384.03m)),
            (HydroOttawaBill.HstLine, Dollars(275.26m)),
            (HydroOttawaBill.TotalLine, Dollars(2392.63m)),
        ]);
        bill.Trace.Steps.ShouldAllBe(step => step.Form == null && step.FormLine == null);
    }

    [Fact]
    public void Refuses_a_missing_or_negative_line_and_a_rebate_above_the_bill()
    {
        Should.Throw<DomainException>(() => new HydroOttawaBill(Dollars(-1m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(0m))).Message.ShouldContain("electricity charges");
        Should.Throw<DomainException>(() => new HydroOttawaBill(Dollars(1m), null!, Dollars(0m), Dollars(0m), Dollars(0m))).Message.ShouldContain("delivery charges");
        Should.Throw<DomainException>(() => new HydroOttawaBill(Dollars(1m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(-1m))).Message.ShouldContain("HST");
        Should.Throw<DomainException>(() => new HydroOttawaBill(Dollars(10m), Dollars(5m), Dollars(1m), Dollars(16.01m), Dollars(0m))).Message.ShouldContain("above the bill");
    }
}
