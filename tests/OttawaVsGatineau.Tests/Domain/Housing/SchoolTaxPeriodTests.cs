using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class SchoolTaxPeriodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Period.ShouldBe(ValidPeriod);
        value.Rate.ShouldBe(ValidRate);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_period_or_rate()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidRate));
        Should.Throw<DomainException>(() => Create(ValidPeriod, null!));
    }

    // A valid SchoolTaxPeriod, built anew at each call from the valid value of each field below.
    private static SchoolTaxPeriod Valid() => Create(ValidPeriod, ValidRate);

    private static SchoolTaxPeriod Create(EffectivePeriod period, Rate rate) =>
        new(period, rate);

    private static EffectivePeriod ValidPeriod => new(2025, 7, 2026, 6);
    private static Rate ValidRate => new(0.001m);
}
