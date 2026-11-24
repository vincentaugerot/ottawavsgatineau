using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioHealthPremiumTests
{
    [Fact]
    public void Holds_its_tiers_in_order_and_equals_another_with_the_same()
    {
        var premium = HealthPremium();

        premium.Tiers.Select(tier => tier.Threshold).ShouldBe([Dollars(20000m), Dollars(36000m), Dollars(48000m)]);
        premium.ShouldBe(HealthPremium());
        premium.GetHashCode().ShouldBe(HealthPremium().GetHashCode());
        premium.ShouldNotBe(new OntarioHealthPremium([HealthPremium().Tiers[0]]));
    }

    [Fact]
    public void Refuses_missing_or_empty_tiers()
    {
        Should.Throw<DomainException>(() => new OntarioHealthPremium(null!));
        Should.Throw<DomainException>(() => new OntarioHealthPremium([]));
        Should.Throw<DomainException>(() => new OntarioHealthPremium([null!]));
    }

    [Fact]
    public void Refuses_thresholds_that_do_not_ascend()
    {
        var tiers = HealthPremium().Tiers;

        Should.Throw<DomainException>(() => new OntarioHealthPremium([tiers[1], tiers[0]])).Message.ShouldContain("tier 2");
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(20000, 0)]
    [InlineData(25000, 300)]
    [InlineData(21000, 60)]
    [InlineData(36000, 300)]
    [InlineData(38000, 420)]
    [InlineData(48000, 450)]
    [InlineData(48200, 500)]
    [InlineData(250000, 600)]
    public void Gives_the_premium_of_the_highest_tier_whose_threshold_the_taxable_income_exceeds(decimal income, decimal expected)
    {
        HealthPremium().On(Dollars(income)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Names_the_tier_of_an_income_and_none_at_or_below_the_first_threshold()
    {
        HealthPremium().TierFor(Dollars(20000m)).ShouldBeNull();
        HealthPremium().TierFor(Dollars(40000m)).ShouldBe(HealthPremium().Tiers[1]);
    }

    [Fact]
    public void Refuses_a_negative_taxable_income()
    {
        Should.Throw<DomainException>(() => HealthPremium().On(Dollars(-1m)));
    }
}
