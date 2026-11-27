using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class SalesTaxPeriodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.From.ShouldBe(ValidFrom);
        value.Until.ShouldBe(ValidUntil);
        value.Rate.ShouldBe(ValidRate);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_an_end_before_its_start_and_a_missing_rate()
    {
        Should.Throw<DomainException>(() => Create(ValidUntil, ValidFrom, ValidRate));
        Should.Throw<DomainException>(() => Create(ValidFrom, ValidUntil, null!));
    }

    [Fact]
    public void Counts_the_days_of_a_year_it_covers_both_bounds_included()
    {
        var periods = PaperPeriods();

        periods[0].DaysIn(2026).ShouldBe(195);
        periods[1].DaysIn(2026).ShouldBe(170);
        periods[1].DaysIn(2025).ShouldBe(0);
        Create(new DateOnly(2025, 12, 1), new DateOnly(2026, 1, 10), ValidRate).DaysIn(2026).ShouldBe(10);
    }

    [Fact]
    public void Follows_the_period_that_ends_the_day_before()
    {
        var periods = PaperPeriods();

        periods[1].Follows(periods[0]).ShouldBeTrue();
        periods[0].Follows(periods[1]).ShouldBeFalse();
    }

    [Fact]
    public void Periods_cover_a_year_from_its_first_to_its_last_day_without_a_gap()
    {
        var periods = PaperPeriods();

        SalesTaxPeriod.CoverYear(periods, 2026).ShouldBeTrue();
        SalesTaxPeriod.CoverYear(periods, 2027).ShouldBeFalse();
        SalesTaxPeriod.CoverYear([periods[0]], 2026).ShouldBeFalse();
        SalesTaxPeriod.CoverYear([periods[0], Create(new DateOnly(2026, 7, 16), new DateOnly(2026, 12, 31), ValidRate)], 2026).ShouldBeFalse();
        SalesTaxPeriod.CoverYear([], 2026).ShouldBeFalse();
    }

    // A valid SalesTaxPeriod, built anew at each call from the valid value of each field below.
    private static SalesTaxPeriod Valid() => Create(ValidFrom, ValidUntil, ValidRate);

    private static SalesTaxPeriod Create(DateOnly from, DateOnly until, Rate rate) =>
        new(from, until, rate);

    private static DateOnly ValidFrom => new(2026, 1, 1);
    private static DateOnly ValidUntil => new(2026, 7, 14);
    private static Rate ValidRate => new(0.09975m);
}
