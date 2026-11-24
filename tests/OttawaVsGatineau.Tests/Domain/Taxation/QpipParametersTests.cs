using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QpipParametersTests
{
    [Fact]
    public void Holds_its_maximum_and_the_rate_of_the_employee()
    {
        var qpip = Qpip();

        qpip.MaximumInsurableEarnings.ShouldBe(Dollars(100000m));
        qpip.EmployeeRate.ShouldBe(new Rate(0.005m));
        qpip.FederalCreditShare.ShouldBe(new Rate(1m));
        qpip.ShouldBe(Qpip());
        qpip.ShouldNotBe(new QpipParameters(Dollars(100000m), new Rate(0.0043m), new Rate(1m)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Refuses_a_maximum_that_is_not_positive(decimal maximum)
    {
        Should.Throw<DomainException>(() => new QpipParameters(Dollars(maximum), new Rate(0.005m), new Rate(1m))).Message.ShouldContain("not positive");
    }

    [Fact]
    public void Refuses_a_missing_value()
    {
        Should.Throw<DomainException>(() => new QpipParameters(null!, new Rate(0.005m), new Rate(1m))).Message.ShouldContain("QPIP");
        Should.Throw<DomainException>(() => new QpipParameters(Dollars(100000m), null!, new Rate(1m))).Message.ShouldContain("rate");
        Should.Throw<DomainException>(() => new QpipParameters(Dollars(100000m), new Rate(0.005m), null!)).Message.ShouldContain("credits");
    }

    [Theory]
    [InlineData(30000, 30000, 150)]
    [InlineData(100000, 100000, 500)]
    [InlineData(250000, 100000, 500)]
    [InlineData(0, 0, 0)]
    [InlineData(100.10, 100.10, 0.50)]
    [InlineData(101, 101, 0.51)]
    public void Computes_the_premium_of_a_whole_year_on_the_earnings_up_to_the_maximum_its_cent_half_up(
        decimal earnings, decimal insurable, decimal premium)
    {
        Qpip().PremiumOn(Dollars(earnings)).ShouldBe(new QpipPremium(Dollars(insurable), Dollars(premium), new Rate(1m)));
    }

    [Fact]
    public void Refuses_missing_or_negative_earnings()
    {
        Should.Throw<DomainException>(() => Qpip().PremiumOn(null!));
        Should.Throw<DomainException>(() => Qpip().PremiumOn(Dollars(-1m))).Message.ShouldContain("negative");
    }
}
