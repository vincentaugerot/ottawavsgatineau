using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class RegistrationReductionTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Period.ShouldBe(ValidPeriod);
        value.Amount.ShouldBe(ValidAmount);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_period_or_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidAmount));
        Should.Throw<DomainException>(() => Create(ValidPeriod, null!));
        Should.Throw<DomainException>(() => Create(ValidPeriod, new Money(-1m)));
    }

    // September 2026 to August 2027: 4 months of 2026, 8 of 2027, none of 2028, not rounded.
    [Theory]
    [InlineData(2026, 4)]
    [InlineData(2027, 8)]
    [InlineData(2028, 0)]
    public void Counts_its_amount_by_the_months_of_its_period_in_the_year(int year, int months)
    {
        Valid().PerCarIn(year).ShouldBe(50m * months / 12m);
    }

    // A valid RegistrationReduction, built anew at each call from the valid value of each field below.
    private static RegistrationReduction Valid() => Create(ValidPeriod, ValidAmount);

    private static RegistrationReduction Create(EffectivePeriod period, Money amount) =>
        new(period, amount);

    private static EffectivePeriod ValidPeriod => new(2026, 9, 2027, 8);
    private static Money ValidAmount => new(50m);
}
