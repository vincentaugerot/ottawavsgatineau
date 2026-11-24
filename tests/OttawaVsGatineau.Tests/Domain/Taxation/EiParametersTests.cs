using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class EiParametersTests
{
    [Fact]
    public void Holds_its_maximum_and_the_rate_of_the_employee()
    {
        var ei = Ei();

        ei.MaximumInsurableEarnings.ShouldBe(Dollars(65000m));
        ei.EmployeeRate.ShouldBe(new Rate(0.016m));
        ei.ShouldBe(Ei());
        ei.ShouldNotBe(new EiParameters(Dollars(65000m), new Rate(0.013m)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Refuses_a_maximum_that_is_not_positive(decimal maximum)
    {
        Should.Throw<DomainException>(() => new EiParameters(Dollars(maximum), new Rate(0.016m))).Message.ShouldContain("not positive");
    }

    [Fact]
    public void Refuses_a_missing_value()
    {
        Should.Throw<DomainException>(() => new EiParameters(null!, new Rate(0.016m)));
        Should.Throw<DomainException>(() => new EiParameters(Dollars(65000m), null!)).Message.ShouldContain("rate");
    }

    [Theory]
    [InlineData(30000, 30000, 480)]
    [InlineData(65000, 65000, 1040)]
    [InlineData(250000, 65000, 1040)]
    [InlineData(0, 0, 0)]
    [InlineData(100.03, 100.03, 1.60)]
    public void Computes_the_premium_of_a_whole_year_on_the_earnings_up_to_the_maximum(decimal earnings, decimal insurable, decimal premium)
    {
        Ei().PremiumOn(Dollars(earnings)).ShouldBe(new EiPremium(Dollars(insurable), Dollars(premium)));
    }

    [Fact]
    public void Refuses_missing_or_negative_earnings()
    {
        Should.Throw<DomainException>(() => Ei().PremiumOn(null!));
        Should.Throw<DomainException>(() => Ei().PremiumOn(Dollars(-1m))).Message.ShouldContain("negative");
    }
}
