using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HydroQuebecTariffTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = HydroQuebec();

        value.FirstBlockDailyKwh.ShouldBe(40m);
        value.Periods.ShouldBe([Winter(), RestOfYear()]);
        value.ShouldBe(HydroQuebec());
        value.ShouldNotBe(new HydroQuebecTariff(50m, [Winter(), RestOfYear()]));
    }

    [Fact]
    public void Bills_each_day_at_the_prices_of_its_period_the_first_block_then_the_rest()
    {
        HydroQuebec().BillOn(Year, 10950m, Gst(), Qst()).ShouldBe(HydroQuebecBillOfElectricityAlone());
        HydroQuebec().BillOn(Year, 18250m, Gst(), Qst()).ShouldBe(HydroQuebecBillWithHeating());
    }

    [Fact]
    public void Covers_only_a_year_whose_every_month_has_its_prices()
    {
        HydroQuebec().Covers(Year).ShouldBeTrue();
        HydroQuebec().Covers(Year - 1).ShouldBeFalse();
        new HydroQuebecTariff(40m, [RestOfYear()]).Covers(Year).ShouldBeFalse();
    }

    [Fact]
    public void Refuses_a_negative_consumption_and_a_year_it_does_not_cover()
    {
        Should.Throw<DomainException>(() => HydroQuebec().BillOn(Year, -1m, Gst(), Qst())).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => HydroQuebec().BillOn(Year - 1, 10950m, Gst(), Qst())).Message.ShouldContain("do not cover");
    }

    [Fact]
    public void Refuses_missing_periods_periods_out_of_their_sequence_and_a_first_block_not_above_zero()
    {
        Should.Throw<DomainException>(() => new HydroQuebecTariff(40m, null!));
        Should.Throw<DomainException>(() => new HydroQuebecTariff(40m, [null!]));
        Should.Throw<DomainException>(() => new HydroQuebecTariff(40m, [RestOfYear(), Winter()])).Message.ShouldContain("not the month after");
        Should.Throw<DomainException>(() => new HydroQuebecTariff(0m, [Winter(), RestOfYear()])).Message.ShouldContain("first block");
    }
}
