using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class HealthPremiumTierTests
{
    private static HealthPremiumTier Tier() => new(Dollars(36000m), Dollars(300m), new Rate(0.06m), Dollars(450m));

    [Fact]
    public void Holds_its_values_and_equals_another_with_the_same()
    {
        var tier = Tier();

        tier.Threshold.ShouldBe(Dollars(36000m));
        tier.Base.ShouldBe(Dollars(300m));
        tier.Rate.ShouldBe(new Rate(0.06m));
        tier.Maximum.ShouldBe(Dollars(450m));
        tier.ShouldBe(Tier());
        tier.ShouldNotBe(new HealthPremiumTier(Dollars(36000m), Dollars(300m), new Rate(0.06m), Dollars(600m)));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_threshold_or_base()
    {
        Should.Throw<DomainException>(() => new HealthPremiumTier(Dollars(-1m), Dollars(300m), new Rate(0.06m), Dollars(450m)));
        Should.Throw<DomainException>(() => new HealthPremiumTier(null!, Dollars(300m), new Rate(0.06m), Dollars(450m)));
        Should.Throw<DomainException>(() => new HealthPremiumTier(Dollars(36000m), Dollars(-1m), new Rate(0.06m), Dollars(450m)));
        Should.Throw<DomainException>(() => new HealthPremiumTier(Dollars(36000m), null!, new Rate(0.06m), Dollars(450m)));
    }

    [Fact]
    public void Refuses_a_missing_rate_and_a_maximum_below_the_base()
    {
        Should.Throw<DomainException>(() => new HealthPremiumTier(Dollars(36000m), Dollars(300m), null!, Dollars(450m)));
        Should.Throw<DomainException>(() => new HealthPremiumTier(Dollars(36000m), Dollars(300m), new Rate(0.06m), Dollars(299.99m)));
        Should.Throw<DomainException>(() => new HealthPremiumTier(Dollars(36000m), Dollars(300m), new Rate(0.06m), null!));
    }

    [Theory]
    [InlineData(36000, false)]
    [InlineData(36000.01, true)]
    public void Applies_to_a_taxable_income_strictly_above_its_threshold(decimal income, bool applies)
    {
        Tier().AppliesTo(Dollars(income)).ShouldBe(applies);
    }

    [Theory]
    [InlineData(36000.01, 300)]
    [InlineData(37000, 360)]
    [InlineData(36000.25, 300.02)]
    [InlineData(40000, 450)]
    public void Gives_its_base_plus_its_rate_of_the_income_above_its_threshold_up_to_its_maximum(decimal income, decimal expected)
    {
        Tier().On(Dollars(income)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_an_income_that_it_does_not_apply_to()
    {
        Should.Throw<DomainException>(() => Tier().On(Dollars(36000m)));
    }
}
