using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class CreditRateScheduleTests
{
    [Fact]
    public void Holds_its_tiers_and_equals_another_with_the_same()
    {
        OntarioRates().Tiers.Count.ShouldBe(3);
        OntarioRates().ShouldBe(OntarioRates());
        OntarioRates().GetHashCode().ShouldBe(OntarioRates().GetHashCode());
        OntarioRates().ShouldNotBe(QuebecRates());
    }

    [Fact]
    public void Refuses_no_tier_a_missing_tier_and_ceilings_out_of_order()
    {
        Should.Throw<DomainException>(() => new CreditRateSchedule(null!)).Message.ShouldContain("need their tiers");
        Should.Throw<DomainException>(() => new CreditRateSchedule([])).Message.ShouldContain("one tier at least");
        Should.Throw<DomainException>(() => new CreditRateSchedule([null!])).Message.ShouldContain("missing");
        Should.Throw<DomainException>(() => new CreditRateSchedule([Tier(1000m)])).Message.ShouldContain("last tier");
        Should.Throw<DomainException>(() => new CreditRateSchedule([Tier(null), Tier(null)])).Message.ShouldContain("only the last one");
        Should.Throw<DomainException>(() => new CreditRateSchedule([Tier(2000m), Tier(2000m), Tier(null)])).Message.ShouldContain("not above");
    }

    // The rate of the first tier whose ceiling the income does not exceed, an income equal to a ceiling in that tier.
    [Theory]
    [InlineData(0, 0.78)]
    [InlineData(25000, 0.78)]
    [InlineData(25000.01, 0.70)]
    [InlineData(100000, 0.70)]
    [InlineData(100000.01, 0.67)]
    public void Gives_the_rate_of_the_tier_of_the_family_income(decimal income, decimal expected)
    {
        QuebecRates().RateFor(Dollars(income)).ShouldBe(new Rate(expected));
    }

    [Theory]
    [InlineData(20000, 0.75)]
    [InlineData(21000, 0.73)]
    [InlineData(40000, 0.59)]
    [InlineData(40000.01, 0)]
    public void Gives_the_stepped_rate_of_a_tier_from_the_ceiling_of_the_tier_below(decimal income, decimal expected)
    {
        OntarioRates().RateFor(Dollars(income)).ShouldBe(new Rate(expected));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_family_income()
    {
        Should.Throw<DomainException>(() => QuebecRates().RateFor(Dollars(-1m))).Message.ShouldContain("family income");
    }

    private static CreditRateTier Tier(decimal? upTo) => new(upTo is { } ceiling ? Dollars(ceiling) : null, new Rate(0.5m), null, null);
}
