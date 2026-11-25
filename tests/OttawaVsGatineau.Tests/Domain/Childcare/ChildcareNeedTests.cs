using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class ChildcareNeedTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Unsubsidized(54m, 3);

        value.DaysPerWeek.ShouldBe(3);
        value.Subsidized.ShouldBeFalse();
        value.DailyRate.ShouldBe(Dollars(54m));
        value.ShouldBe(Unsubsidized(54m, 3));
        Subsidized().DailyRate.ShouldBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Refuses_days_per_week_outside_1_to_5(int days)
    {
        Should.Throw<DomainException>(() => new ChildcareNeed(days, true, null)).Message.ShouldContain("between 1 and 5");
    }

    [Fact]
    public void Refuses_a_daily_rate_for_a_subsidized_place_and_none_for_another()
    {
        Should.Throw<DomainException>(() => new ChildcareNeed(5, true, Dollars(54m))).Message.ShouldContain("subsidized place");
        Should.Throw<DomainException>(() => new ChildcareNeed(5, false, null)).Message.ShouldContain("needs the daily rate");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000.01)]
    public void Refuses_a_daily_rate_that_is_not_positive_or_above_the_maximum(decimal rate)
    {
        Should.Throw<DomainException>(() => new ChildcareNeed(5, false, Dollars(rate))).Message.ShouldContain("daily rate");
    }

    // 2026 starts on a Thursday: 53 Thursdays, 52 of each other weekday.
    [Theory]
    [InlineData(5, 2026, 261)]
    [InlineData(1, 2026, 52)]
    [InlineData(3, 2026, 156)]
    [InlineData(4, 2026, 209)]
    [InlineData(5, 2024, 262)]
    public void Counts_the_first_weekdays_of_each_week_of_the_year(int days, int year, int expected)
    {
        Subsidized(days).DaysIn(year).ShouldBe(expected);
    }

    [Fact]
    public void Refuses_a_year_outside_the_century()
    {
        Should.Throw<DomainException>(() => Subsidized().DaysIn(1999)).Message.ShouldContain("1999");
    }
}
