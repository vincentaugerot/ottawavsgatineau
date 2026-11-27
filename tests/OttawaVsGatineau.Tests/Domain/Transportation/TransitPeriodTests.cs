using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class TransitPeriodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Period.ShouldBe(ValidPeriod);
        value.AdultMonthlyPass.ShouldBe(ValidAdultMonthlyPass);
        value.AdultSingleFare.ShouldBe(ValidAdultSingleFare);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_period_or_a_fare_missing_or_not_above_zero()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidAdultMonthlyPass, ValidAdultSingleFare));
        Should.Throw<DomainException>(() => Create(ValidPeriod, null!, ValidAdultSingleFare));
        Should.Throw<DomainException>(() => Create(ValidPeriod, Money.Zero, ValidAdultSingleFare));
        Should.Throw<DomainException>(() => Create(ValidPeriod, ValidAdultMonthlyPass, null!));
        Should.Throw<DomainException>(() => Create(ValidPeriod, ValidAdultMonthlyPass, Money.Zero));
    }

    // A valid TransitPeriod, built anew at each call from the valid value of each field below.
    private static TransitPeriod Valid() => Create(ValidPeriod, ValidAdultMonthlyPass, ValidAdultSingleFare);

    private static TransitPeriod Create(EffectivePeriod period, Money adultMonthlyPass, Money adultSingleFare) =>
        new(period, adultMonthlyPass, adultSingleFare);

    private static EffectivePeriod ValidPeriod => TransportationSamples.Months(1, 12);
    private static Money ValidAdultMonthlyPass => new(138.5m);
    private static Money ValidAdultSingleFare => new(4.1m);
}
