using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class MoneyTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1311.75)]
    [InlineData(74600)]
    [InlineData(-416.5)]
    public void Holds_an_amount_in_dollars_and_cents_and_equals_another_of_the_same_amount(decimal amount)
    {
        var money = new Money(amount);

        money.Amount.ShouldBe(amount);
        money.ShouldBe(new Money(amount));
        money.ShouldNotBe(new Money(amount + 0.01m));
    }

    [Fact]
    public void Equals_the_same_amount_written_with_another_scale()
    {
        new Money(3500m).ShouldBe(new Money(3500.00m));
        new Money(3500m).GetHashCode().ShouldBe(new Money(3500.00m).GetHashCode());
    }

    [Theory]
    [InlineData(0.001)]
    [InlineData(2765.525)]
    [InlineData(-0.005)]
    public void Refuses_an_amount_with_more_than_two_decimals(decimal amount)
    {
        Should.Throw<DomainException>(() => new Money(amount)).Message.ShouldContain("more than two decimals");
    }

    [Theory]
    [InlineData(2765.525, 2765.53)]
    [InlineData(2765.524999, 2765.52)]
    [InlineData(3519.45095985, 3519.45)]
    [InlineData(1311.75, 1311.75)]
    [InlineData(0.005, 0.01)]
    [InlineData(-2.765, -2.77)]
    public void Rounds_an_exact_amount_to_the_cent_its_half_up(decimal exact, decimal rounded)
    {
        Money.RoundedToCentHalfUp(exact).ShouldBe(new Money(rounded));
    }

    [Fact]
    public void Adds_and_subtracts_amounts()
    {
        (new Money(3519.45m) + new Money(711m)).ShouldBe(new Money(4230.45m));
        (new Money(3500m) - new Money(74600m)).ShouldBe(new Money(-71100m));
    }

    [Fact]
    public void Compares_amounts()
    {
        (new Money(1m) < new Money(2m)).ShouldBeTrue();
        (new Money(2m) > new Money(1m)).ShouldBeTrue();
        (new Money(2m) <= new Money(2m)).ShouldBeTrue();
        (new Money(2m) >= new Money(2.01m)).ShouldBeFalse();
        new Money(1m).CompareTo(null).ShouldBe(1);
    }

    [Fact]
    public void Gives_the_lesser_and_the_greater_of_two_amounts()
    {
        Money.Min(new Money(85000m), new Money(74600m)).ShouldBe(new Money(74600m));
        Money.Max(new Money(85000m), new Money(74600m)).ShouldBe(new Money(85000m));
    }

    [Fact]
    public void Is_never_below_zero_when_a_form_says_so()
    {
        new Money(-10400m).AtLeastZero().ShouldBe(Money.Zero);
        new Money(10400m).AtLeastZero().ShouldBe(new Money(10400m));
    }

    [Fact]
    public void Reads_in_the_canadian_french_format()
    {
        new Money(1311.75m).ToString().ShouldBe("1 311,75 $");
        new Money(-71100m).ToString().ShouldBe("-71 100,00 $");
        Money.Zero.ToString().ShouldBe("0,00 $");
    }
}
