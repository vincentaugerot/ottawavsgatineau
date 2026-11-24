using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioSurtaxTests
{
    [Fact]
    public void Holds_its_tiers_in_order_and_equals_another_with_the_same()
    {
        var surtax = Surtax();

        surtax.Tiers.Select(tier => tier.Threshold).ShouldBe([Dollars(5000m), Dollars(7000m)]);
        surtax.ShouldBe(Surtax());
        surtax.GetHashCode().ShouldBe(Surtax().GetHashCode());
        surtax.ShouldNotBe(new OntarioSurtax([new SurtaxTier(Dollars(5000m), new Rate(0.20m))]));
    }

    [Fact]
    public void Refuses_missing_or_empty_tiers()
    {
        Should.Throw<DomainException>(() => new OntarioSurtax(null!));
        Should.Throw<DomainException>(() => new OntarioSurtax([]));
        Should.Throw<DomainException>(() => new OntarioSurtax([null!]));
    }

    [Fact]
    public void Refuses_thresholds_that_do_not_ascend()
    {
        Should.Throw<DomainException>(() =>
            new OntarioSurtax([new SurtaxTier(Dollars(7000m), new Rate(0.20m)), new SurtaxTier(Dollars(7000m), new Rate(0.36m))]))
            .Message.ShouldContain("tier 2");
    }

    [Theory]
    [InlineData(4999.99, 0)]
    [InlineData(6000, 200)]
    [InlineData(8000, 960)]
    public void Adds_the_surtax_of_each_tier_on_the_tax(decimal tax, decimal expected)
    {
        Surtax().On(Dollars(tax)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Rounds_each_tier_to_the_cent_before_adding_them_as_the_ON428_does()
    {
        // (8 557,83 - 5 818) x 0,20 = 547,966 and (8 557,83 - 7 446) x 0,36 = 400,2588: 547,97 + 400,26 = 948,23, not 948,22.
        var surtax = new OntarioSurtax([new SurtaxTier(Dollars(5818m), new Rate(0.20m)), new SurtaxTier(Dollars(7446m), new Rate(0.36m))]);

        surtax.On(Dollars(8557.83m)).ShouldBe(Dollars(948.23m));
    }

    [Fact]
    public void Refuses_a_negative_tax()
    {
        Should.Throw<DomainException>(() => Surtax().On(Dollars(-1m)));
    }
}
