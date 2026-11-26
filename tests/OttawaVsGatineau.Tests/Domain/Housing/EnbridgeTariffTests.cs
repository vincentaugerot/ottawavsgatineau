using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class EnbridgeTariffTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Enbridge();

        value.Periods.ShouldBe([FirstQuarter(), LaterQuarters()]);
        value.HeatingValueMegajoulesPerCubicMetre.ShouldBe(40m);
        value.ShouldBe(Enbridge());
        value.ShouldNotBe(new EnbridgeTariff([FirstQuarter(), LaterQuarters()], 39m));
    }

    [Fact]
    public void Converts_gigajoules_to_cubic_metres_at_its_heating_value()
    {
        Enbridge().CubicMetresOf(24m).ShouldBe(600m);
    }

    [Fact]
    public void Bills_each_month_at_the_rate_of_its_period_rounding_each_line_of_the_year_once()
    {
        Enbridge().BillOn(Year, 24m, Hst()).ShouldBe(EnbridgeBill());
    }

    [Fact]
    public void Covers_only_a_year_whose_every_month_has_its_rate()
    {
        Enbridge().Covers(Year).ShouldBeTrue();
        Enbridge().Covers(Year + 1).ShouldBeFalse();
    }

    [Fact]
    public void Refuses_a_negative_energy_and_a_year_it_does_not_cover()
    {
        Should.Throw<DomainException>(() => Enbridge().BillOn(Year, -1m, Hst())).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => Enbridge().BillOn(Year + 1, 24m, Hst())).Message.ShouldContain("do not cover");
    }

    [Fact]
    public void Refuses_missing_periods_periods_out_of_their_sequence_and_a_heating_value_not_above_zero()
    {
        Should.Throw<DomainException>(() => new EnbridgeTariff(null!, 40m));
        Should.Throw<DomainException>(() => new EnbridgeTariff([null!], 40m));
        Should.Throw<DomainException>(() => new EnbridgeTariff([LaterQuarters(), FirstQuarter()], 40m)).Message.ShouldContain("not the month after");
        Should.Throw<DomainException>(() => new EnbridgeTariff([FirstQuarter(), LaterQuarters()], 0m)).Message.ShouldContain("heating value");
    }
}
