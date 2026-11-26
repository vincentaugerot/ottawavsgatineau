using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HydroOttawaTariffTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = HydroOttawa();

        value.Periods.ShouldBe([FirstHalf(), SecondHalf()]);
        value.Delivery.ShouldBe(Delivery());
        value.Regulatory.ShouldBe(Regulatory());
        value.TotalLossFactor.ShouldBe(1.05m);
        value.ShouldBe(HydroOttawa());
        value.ShouldNotBe(new HydroOttawaTariff([FirstHalf(), SecondHalf()], Delivery(), Regulatory(), 1.06m));
    }

    [Fact]
    public void Bills_each_month_at_the_prices_of_its_period_rounding_each_line_of_the_year_once()
    {
        HydroOttawa().BillOn(Year, 12000m, Hst()).ShouldBe(OttawaElectricityBill());
    }

    [Fact]
    public void Bills_the_monthly_charges_alone_without_consumption()
    {
        // 12 × 31.50 $ of delivery, 12 × 0.25 $ of regulatory charges, 6 × 10 % + 6 × 20 % of 31.75 $ of rebate, 13 % of 323.85 $.
        HydroOttawa().BillOn(Year, 0m, Hst()).ShouldBe(new HydroOttawaBill(Dollars(0m), Dollars(378m), Dollars(3m), Dollars(57.15m), Dollars(42.10m)));
    }

    [Fact]
    public void Covers_only_a_year_whose_every_month_has_its_prices()
    {
        HydroOttawa().Covers(Year).ShouldBeTrue();
        HydroOttawa().Covers(Year + 1).ShouldBeFalse();
        new HydroOttawaTariff([FirstHalf()], Delivery(), Regulatory(), 1.05m).Covers(Year).ShouldBeFalse();
    }

    [Fact]
    public void Refuses_a_negative_consumption_and_a_year_it_does_not_cover()
    {
        Should.Throw<DomainException>(() => HydroOttawa().BillOn(Year, -1m, Hst())).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => HydroOttawa().BillOn(Year + 1, 12000m, Hst())).Message.ShouldContain("do not cover");
    }

    [Fact]
    public void Refuses_missing_periods_or_charges_periods_out_of_their_sequence_and_a_loss_factor_below_1()
    {
        Should.Throw<DomainException>(() => new HydroOttawaTariff(null!, Delivery(), Regulatory(), 1.05m));
        Should.Throw<DomainException>(() => new HydroOttawaTariff([null!], Delivery(), Regulatory(), 1.05m));
        Should.Throw<DomainException>(() => new HydroOttawaTariff([], Delivery(), Regulatory(), 1.05m)).Message.ShouldContain("at least one period");
        Should.Throw<DomainException>(() => new HydroOttawaTariff([SecondHalf(), FirstHalf()], Delivery(), Regulatory(), 1.05m)).Message.ShouldContain("not the month after");
        Should.Throw<DomainException>(() => new HydroOttawaTariff([FirstHalf(), SecondHalf()], null!, Regulatory(), 1.05m)).Message.ShouldContain("delivery");
        Should.Throw<DomainException>(() => new HydroOttawaTariff([FirstHalf(), SecondHalf()], Delivery(), null!, 1.05m)).Message.ShouldContain("regulatory");
        Should.Throw<DomainException>(() => new HydroOttawaTariff([FirstHalf(), SecondHalf()], Delivery(), Regulatory(), 0.99m)).Message.ShouldContain("below 1");
    }
}
