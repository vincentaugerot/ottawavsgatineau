using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class EffectivePeriodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = new EffectivePeriod(2025, 11, 2026, 4);

        value.FromYear.ShouldBe(2025);
        value.FromMonth.ShouldBe(11);
        value.UntilYear.ShouldBe(2026);
        value.UntilMonth.ShouldBe(4);
        value.ShouldBe(new EffectivePeriod(2025, 11, 2026, 4));
    }

    [Theory]
    [InlineData(2026, 0, 2026, 4, "first month")]
    [InlineData(2026, 13, 2026, 12, "first month")]
    [InlineData(2026, 1, 2026, 13, "last month")]
    [InlineData(0, 1, 2026, 4, "years")]
    [InlineData(2026, 5, 2026, 4, "before it starts")]
    [InlineData(2026, 1, 2025, 12, "before it starts")]
    public void Refuses_a_month_or_a_year_outside_the_calendar_and_an_end_before_the_start(int fromYear, int fromMonth, int untilYear, int untilMonth, string message)
    {
        Should.Throw<DomainException>(() => new EffectivePeriod(fromYear, fromMonth, untilYear, untilMonth)).Message.ShouldContain(message);
    }

    [Fact]
    public void Counts_the_months_and_the_days_it_covers_in_a_year()
    {
        var winter = new EffectivePeriod(2025, 11, 2026, 4);

        winter.Covers(2026, 4).ShouldBeTrue();
        winter.Covers(2026, 5).ShouldBeFalse();
        winter.Covers(2025, 12).ShouldBeTrue();
        winter.MonthsIn(2026).ShouldBe(4);
        winter.MonthsIn(2025).ShouldBe(2);
        Months(1, 3).DaysIn(2026).ShouldBe(90);
        Months(1, 3, 2028).DaysIn(2028).ShouldBe(91);
        Months(4, 12).DaysIn(2026).ShouldBe(275);
    }

    [Fact]
    public void Follows_the_period_that_ends_the_month_before_it_starts()
    {
        Months(7, 12).Follows(Months(1, 6)).ShouldBeTrue();
        new EffectivePeriod(2027, 1, 2027, 6).Follows(Months(7, 12)).ShouldBeTrue();
        Months(8, 12).Follows(Months(1, 6)).ShouldBeFalse();
        Months(1, 6).Follows(Months(7, 12)).ShouldBeFalse();
    }

    [Fact]
    public void Refuses_periods_out_of_their_sequence_and_says_whether_they_cover_a_year()
    {
        EffectivePeriod.CheckSequence([Months(1, 6), Months(7, 12)], "tariff");
        Should.Throw<DomainException>(() => EffectivePeriod.CheckSequence([], "tariff")).Message.ShouldContain("at least one period");
        Should.Throw<DomainException>(() => EffectivePeriod.CheckSequence([Months(1, 5), Months(7, 12)], "tariff")).Message.ShouldContain("period 1 of the tariff");

        EffectivePeriod.CoverYear([Months(1, 6), Months(7, 12)], 2026).ShouldBeTrue();
        EffectivePeriod.CoverYear([Months(1, 6), Months(7, 11)], 2026).ShouldBeFalse();
        EffectivePeriod.CoverYear([Months(1, 6), Months(7, 12)], 2027).ShouldBeFalse();
        EffectivePeriod.CoverYear([], 2026).ShouldBeFalse();
    }
}
