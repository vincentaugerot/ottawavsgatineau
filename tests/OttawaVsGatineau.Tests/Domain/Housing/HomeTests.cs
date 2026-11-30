using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HomeTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.OttawaPrice.ShouldBe(ValidOttawaPrice);
        value.GatineauPrice.ShouldBe(ValidGatineauPrice);
        value.FirstHome.ShouldBe(ValidFirstHome);
        value.ShouldBe(Valid());
    }

    [Theory]
    [InlineData(49_999)]
    [InlineData(10_000_001)]
    [InlineData(500_000.5)]
    public void Refuses_a_price_out_of_its_bounds_or_with_cents_on_either_side(double price)
    {
        Should.Throw<DomainException>(() => Create(new Money((decimal)price), ValidGatineauPrice, ValidFirstHome)).Message.ShouldContain("Ottawa");
        Should.Throw<DomainException>(() => Create(ValidOttawaPrice, new Money((decimal)price), ValidFirstHome)).Message.ShouldContain("Gatineau");
    }

    [Fact]
    public void Accepts_its_bounds_and_refuses_a_missing_price()
    {
        Create(Home.MinimumPrice, Home.MaximumPrice, false).OttawaPrice.ShouldBe(new Money(50_000m));
        Should.Throw<DomainException>(() => Create(null!, ValidGatineauPrice, ValidFirstHome));
    }

    // A valid Home, built anew at each call from the valid value of each field below.
    private static Home Valid() => Create(ValidOttawaPrice, ValidGatineauPrice, ValidFirstHome);

    private static Home Create(Money ottawaPrice, Money gatineauPrice, bool firstHome) =>
        new(ottawaPrice, gatineauPrice, firstHome);

    private static Money ValidOttawaPrice => new(500_000m);
    private static Money ValidGatineauPrice => new(475_000m);
    private static bool ValidFirstHome => true;
}
