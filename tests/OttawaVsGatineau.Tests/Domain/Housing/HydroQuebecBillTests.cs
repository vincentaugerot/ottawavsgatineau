using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HydroQuebecBillTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = HydroQuebecBillWithHeating();

        value.AccessFee.ShouldBe(Dollars(173.50m));
        value.FirstBlock.ShouldBe(Dollars(986m));
        value.RemainingEnergy.ShouldBe(Dollars(392.50m));
        value.Gst.ShouldBe(Dollars(77.60m));
        value.Qst.ShouldBe(Dollars(154.81m));
        value.ShouldBe(HydroQuebecBillWithHeating());
    }

    [Fact]
    public void Adds_the_two_taxes_to_the_bill_and_traces_each_line()
    {
        var bill = HydroQuebecBillWithHeating();

        bill.BeforeTax.ShouldBe(Dollars(1552m));
        bill.Total.ShouldBe(Dollars(1784.41m));
        bill.Trace.Steps.Select(step => (step.LineId, step.Amount)).ShouldBe(
        [
            (HydroQuebecBill.AccessFeeLine, Dollars(173.50m)),
            (HydroQuebecBill.FirstBlockLine, Dollars(986m)),
            (HydroQuebecBill.RemainingEnergyLine, Dollars(392.50m)),
            (HydroQuebecBill.GstLine, Dollars(77.60m)),
            (HydroQuebecBill.QstLine, Dollars(154.81m)),
            (HydroQuebecBill.TotalLine, Dollars(1784.41m)),
        ]);
    }

    [Fact]
    public void Refuses_a_missing_or_negative_line()
    {
        Should.Throw<DomainException>(() => new HydroQuebecBill(Dollars(-1m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new HydroQuebecBill(Dollars(1m), null!, Dollars(0m), Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new HydroQuebecBill(Dollars(1m), Dollars(0m), Dollars(0m), Dollars(0m), Dollars(-0.01m)));
    }
}
