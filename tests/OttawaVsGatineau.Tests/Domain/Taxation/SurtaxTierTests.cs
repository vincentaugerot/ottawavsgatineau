using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class SurtaxTierTests
{
    [Fact]
    public void Holds_its_threshold_and_its_rate_and_equals_another_with_the_same()
    {
        var tier = new SurtaxTier(Dollars(5000m), new Rate(0.20m));

        tier.Threshold.ShouldBe(Dollars(5000m));
        tier.Rate.ShouldBe(new Rate(0.20m));
        tier.ShouldBe(new SurtaxTier(Dollars(5000m), new Rate(0.20m)));
        tier.ShouldNotBe(new SurtaxTier(Dollars(5000m), new Rate(0.36m)));
    }

    [Fact]
    public void Refuses_a_negative_or_missing_threshold_and_a_missing_rate()
    {
        Should.Throw<DomainException>(() => new SurtaxTier(Dollars(-1m), new Rate(0.20m)));
        Should.Throw<DomainException>(() => new SurtaxTier(null!, new Rate(0.20m)));
        Should.Throw<DomainException>(() => new SurtaxTier(Dollars(5000m), null!));
    }

    [Theory]
    [InlineData(4000, 0)]
    [InlineData(5000, 0)]
    [InlineData(6000.03, 200.01)]
    [InlineData(5000.025, 0.01)]
    public void Taxes_the_part_of_the_tax_above_its_threshold_rounded_to_the_cent(decimal tax, decimal expected)
    {
        var tier = new SurtaxTier(Dollars(5000m), new Rate(0.20m));

        tier.On(Money.RoundedToCentHalfUp(tax)).ShouldBe(Dollars(expected));
    }
}
