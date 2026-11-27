using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class TransitNetworkTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Periods.ShouldBe(ValidPeriods);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Periods()
    {
        Should.Throw<DomainException>(() => Create(null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Periods()
    {
        Should.Throw<DomainException>(() => Create([default!]));
    }

    [Fact]
    public void Refuses_no_period_or_periods_out_of_their_order()
    {
        Should.Throw<DomainException>(() => Create([]));
        Should.Throw<DomainException>(() => Create([.. ValidPeriods.Reverse()]));
    }

    [Fact]
    public void Covers_a_year_whose_every_month_has_its_period()
    {
        Valid().Covers(2026).ShouldBeTrue();
        Valid().Covers(2027).ShouldBeFalse();
        Create([ValidPeriods[0]]).Covers(2026).ShouldBeFalse();
    }

    // Six passes at 100 $ and six at 120 $.
    [Fact]
    public void Gives_twelve_passes_each_at_the_price_of_the_period_of_its_month()
    {
        Valid().PassesIn(2026).ShouldBe(new Money(1320m));
    }

    // 312 fares spread over the months: 156 at 4 $ and 156 at 5 $, 1 404 $; 208 fares, 104 at each, 936 $.
    [Theory]
    [InlineData(312, 1404)]
    [InlineData(208, 936)]
    [InlineData(0, 0)]
    public void Spreads_the_fares_evenly_over_the_months_each_at_the_fare_of_its_period(int fares, decimal cost)
    {
        Valid().FaresIn(2026, fares).ShouldBe(cost);
    }

    [Fact]
    public void Refuses_negative_fares_and_a_year_it_does_not_cover()
    {
        Should.Throw<DomainException>(() => Valid().FaresIn(2026, -1));
        Should.Throw<DomainException>(() => Valid().PassesIn(2027));
    }

    // A valid TransitNetwork, built anew at each call from the valid value of each field below.
    private static TransitNetwork Valid() => Create(ValidPeriods);

    private static TransitNetwork Create(IEnumerable<TransitPeriod> periods) =>
        new(periods);

    private static TransitPeriod[] ValidPeriods => [.. TransportationSamples.OttawaTransit().Periods];
}
