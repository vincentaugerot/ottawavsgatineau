using OttawaVsGatineau.Features.Sources;
using static OttawaVsGatineau.Tests.Features.Sources.ReferenceFiles;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The check of the periods of effect that ReferenceDataTests runs on the real data, here on a benefits file written by the test.
public sealed class EffectivePeriodsTests
{
    private const string Benefits = "data/2026/quebec/benefits.json";

    private static string Bound(int year, int month) => $$"""{ "year": {{Cited(year)}}, "month": {{Cited(month)}} }""";

    private static string Day(int year, int month, int day) =>
        $$"""{ "year": {{Cited(year)}}, "month": {{Cited(month)}}, "day": {{Cited(day)}} }""";

    private static string Period(string from, string until) =>
        $$"""{ "effectiveFrom": {{from}}, "effectiveUntil": {{until}}, "maximumPerChild": {{Cited(3068m)}} }""";

    private static ReferenceCatalog Catalog(string allowance) =>
        ReferenceCatalog.Load(Files(
            $$"""{ "year": 2026, "jurisdiction": "quebec", "subject": "benefits", "familyAllowance": {{allowance}} }""",
            path: Benefits));

    private static ReferenceCatalog CatalogOf(params string[] periods) =>
        Catalog($$"""{ "reductionRate": {{Cited(0.04m)}}, "periods": [ {{string.Join(", ", periods)}} ] }""");

    [Fact]
    public void Accepts_periods_that_follow_each_other_in_order()
    {
        var catalog = CatalogOf(Period(Bound(2026, 1), Bound(2026, 12)), Period(Bound(2027, 1), Bound(2027, 12)));

        EffectivePeriods.ErrorsOf(catalog).ShouldBeEmpty();
    }

    [Fact]
    public void Accepts_a_change_during_a_month_named_by_its_day()
    {
        var catalog = CatalogOf(
            Period(Bound(2026, 1), Day(2026, 7, 14)),
            Period(Day(2026, 7, 15), Bound(2026, 12)),
            Period(Bound(2027, 1), Bound(2027, 12)));

        EffectivePeriods.ErrorsOf(catalog).ShouldBeEmpty();
    }

    [Theory]
    [InlineData(16)] // a gap of one day
    [InlineData(14)] // an overlap of one day
    public void Reports_a_period_that_does_not_start_the_day_after_the_previous_one(int day)
    {
        var catalog = CatalogOf(Period(Bound(2026, 1), Day(2026, 7, 14)), Period(Day(2026, 7, day), Bound(2026, 12)));

        EffectivePeriods.ErrorsOf(catalog).ShouldBe(
        [
            $"data/2026/quebec/benefits.json: $.familyAllowance.periods[1].effectiveFrom: 2026-07-{day:00} does not follow the end of "
            + "the previous period, 2026-07-14: the periods follow each other in order, without gap nor overlap.",
        ]);
    }

    [Fact]
    public void Reports_a_month_that_ends_on_a_day_and_a_period_that_starts_the_next_month()
    {
        var catalog = CatalogOf(Period(Bound(2026, 1), Day(2026, 7, 14)), Period(Bound(2026, 8), Bound(2026, 12)));

        EffectivePeriods.ErrorsOf(catalog).ShouldBe(
        [
            "data/2026/quebec/benefits.json: $.familyAllowance.periods[1].effectiveFrom: 2026-08 does not follow the end of "
            + "the previous period, 2026-07-14: the periods follow each other in order, without gap nor overlap.",
        ]);
    }

    [Theory]
    [InlineData(31)] // June has 30 days
    [InlineData(0)]
    public void Reports_a_day_that_is_not_a_day_of_its_month(int day)
    {
        var catalog = CatalogOf(Period(Bound(2026, 1), Day(2026, 6, day)));

        EffectivePeriods.ErrorsOf(catalog).ShouldBe(
            [$"data/2026/quebec/benefits.json: $.familyAllowance.periods[0].effectiveUntil.day: {day} is not a day of 2026-06."]);
    }

    [Fact]
    public void Accepts_a_catalog_without_period()
    {
        EffectivePeriods.ErrorsOf(ReferenceCatalog.Load(Files())).ShouldBeEmpty();
    }

    [Fact]
    public void Reports_a_period_without_its_last_month()
    {
        var catalog = CatalogOf($$"""{ "effectiveFrom": {{Bound(2026, 1)}}, "maximumPerChild": {{Cited(3068m)}} }""");

        EffectivePeriods.ErrorsOf(catalog).ShouldBe(
        [
            "data/2026/quebec/benefits.json: $.familyAllowance.periods[0].effectiveUntil: missing its year or its month: a period of effect "
            + "is an element of a list named periods, with effectiveFrom and effectiveUntil { year, month }, and their day if any (data/README.md).",
        ]);
    }

    [Fact]
    public void Reports_a_month_outside_1_to_12()
    {
        var catalog = CatalogOf(Period(Bound(2026, 1), Bound(2026, 13)));

        EffectivePeriods.ErrorsOf(catalog).ShouldBe(
            ["data/2026/quebec/benefits.json: $.familyAllowance.periods[0].effectiveUntil.month: 13 is not a month from 1 to 12."]);
    }

    [Fact]
    public void Reports_a_period_that_ends_before_it_starts()
    {
        var catalog = CatalogOf(Period(Bound(2026, 7), Bound(2026, 6)));

        EffectivePeriods.ErrorsOf(catalog).ShouldBe(
            ["data/2026/quebec/benefits.json: $.familyAllowance.periods[0].effectiveUntil: 2026-06 is before effectiveFrom 2026-07."]);
    }

    [Theory]
    [InlineData(2027, 2)] // a gap of one month
    [InlineData(2026, 12)] // an overlap of one month
    public void Reports_a_period_that_does_not_start_the_month_after_the_previous_one(int year, int month)
    {
        var catalog = CatalogOf(Period(Bound(2026, 1), Bound(2026, 12)), Period(Bound(year, month), Bound(2027, 12)));

        EffectivePeriods.ErrorsOf(catalog).ShouldBe(
        [
            $"data/2026/quebec/benefits.json: $.familyAllowance.periods[1].effectiveFrom: {year}-{month:00} does not follow the end of "
            + "the previous period, 2026-12: the periods follow each other in order, without gap nor overlap.",
        ]);
    }

    [Fact]
    public void Reports_a_bound_outside_a_list_of_periods()
    {
        var catalog = Catalog($$"""{ "effectiveFrom": {{Bound(2026, 1)}}, "maximumPerChild": {{Cited(3068m)}} }""");

        EffectivePeriods.ErrorsOf(catalog).ShouldBe(
            new[] { "year", "month" }.Select(part =>
                $"data/2026/quebec/benefits.json: $.familyAllowance.effectiveFrom.{part}: a period of effect is an element of a list "
                + "named periods, with effectiveFrom and effectiveUntil { year, month }, and their day if any (data/README.md)."));
    }
}
