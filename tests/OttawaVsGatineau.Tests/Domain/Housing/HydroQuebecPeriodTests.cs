using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HydroQuebecPeriodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Winter();

        value.Period.ShouldBe(Months(1, 3));
        value.DailyAccessFee.ShouldBe(0.40m);
        value.FirstBlockPrice.ShouldBe(0.06m);
        value.RemainingPrice.ShouldBe(0.10m);
        value.ShouldBe(Winter());
    }

    [Fact]
    public void Refuses_a_missing_period_and_a_negative_price()
    {
        Should.Throw<DomainException>(() => new HydroQuebecPeriod(null!, 0.40m, 0.06m, 0.10m));
        Should.Throw<DomainException>(() => new HydroQuebecPeriod(Months(1, 3), -0.40m, 0.06m, 0.10m)).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => new HydroQuebecPeriod(Months(1, 3), 0.40m, -0.06m, 0.10m)).Message.ShouldContain("never negative");
        Should.Throw<DomainException>(() => new HydroQuebecPeriod(Months(1, 3), 0.40m, 0.06m, -0.10m)).Message.ShouldContain("never negative");
    }
}
