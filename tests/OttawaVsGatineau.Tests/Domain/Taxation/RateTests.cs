using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class RateTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(0.0495)]
    [InlineData(1)]
    public void Holds_a_fraction_between_0_and_1_and_equals_another_of_the_same_fraction(decimal fraction)
    {
        var rate = new Rate(fraction);

        rate.Fraction.ShouldBe(fraction);
        rate.ShouldBe(new Rate(fraction));
        rate.ShouldNotBe(new Rate(fraction / 2 + 0.0001m));
    }

    [Theory]
    [InlineData(-0.0001)]
    [InlineData(1.0001)]
    [InlineData(4.95)]
    public void Refuses_a_fraction_outside_0_and_1(decimal fraction)
    {
        Should.Throw<DomainException>(() => new Rate(fraction)).Message.ShouldContain("between 0 and 1");
    }

    [Theory]
    [InlineData(26500, 0.0495, 1311.75)]
    [InlineData(68900, 0.0163, 1123.07)]
    [InlineData(55000, 0.0163, 896.50)]
    [InlineData(0.5, 0.01, 0.01)]
    [InlineData(0.49, 0.01, 0.00)]
    public void Gives_its_share_of_an_amount_rounded_to_the_cent_its_half_up(decimal amount, decimal fraction, decimal share)
    {
        new Rate(fraction).Of(new Money(amount)).ShouldBe(new Money(share));
    }
}
