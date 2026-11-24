using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class LivingAloneAmountTests
{
    [Fact]
    public void Holds_its_amount_its_threshold_and_its_reduction_rate()
    {
        var livingAlone = LivingAloneAmount();

        livingAlone.Amount.ShouldBe(Dollars(2000m));
        livingAlone.ReductionThreshold.ShouldBe(Dollars(40000m));
        livingAlone.ReductionRate.ShouldBe(new Rate(0.20m));
        livingAlone.ShouldBe(LivingAloneAmount());
        livingAlone.ShouldNotBe(new LivingAloneAmount(Dollars(2000m), Dollars(40001m), new Rate(0.20m)));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount_or_threshold_and_a_missing_rate()
    {
        Should.Throw<DomainException>(() => new LivingAloneAmount(null!, Dollars(40000m), new Rate(0.20m)));
        Should.Throw<DomainException>(() => new LivingAloneAmount(Dollars(-1m), Dollars(40000m), new Rate(0.20m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => new LivingAloneAmount(Dollars(2000m), null!, new Rate(0.20m)));
        Should.Throw<DomainException>(() => new LivingAloneAmount(Dollars(2000m), Dollars(-1m), new Rate(0.20m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => new LivingAloneAmount(Dollars(2000m), Dollars(40000m), null!)).Message.ShouldContain("rate");
    }

    [Theory]
    [InlineData(30000, 0, 2000)]
    [InlineData(40000, 0, 2000)]
    [InlineData(40000.03, 0.01, 1999.99)]
    [InlineData(43585, 717, 1283)]
    [InlineData(50000, 2000, 0)]
    [InlineData(60000, 4000, 0)]
    public void Reduces_its_amount_by_its_rate_of_the_family_income_above_its_threshold_never_below_zero(
        decimal familyIncome, decimal reduction, decimal amount)
    {
        LivingAloneAmount().ReductionFor(Dollars(familyIncome)).ShouldBe(Dollars(reduction));
        LivingAloneAmount().For(Dollars(familyIncome)).ShouldBe(Dollars(amount));
    }

    [Fact]
    public void Refuses_a_missing_family_income()
    {
        Should.Throw<ArgumentNullException>(() => LivingAloneAmount().ReductionFor(null!));
    }
}
