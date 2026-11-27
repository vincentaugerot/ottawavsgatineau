using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class CarTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.AnnualKilometres.ShouldBe(ValidAnnualKilometres);
        value.ShouldBe(Valid());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(Car.MaximumAnnualKilometres + 1)]
    public void Refuses_a_mileage_outside_1_to_the_maximum(int kilometres)
    {
        Should.Throw<DomainException>(() => Create(kilometres));
    }

    [Fact]
    public void Accepts_the_maximum()
    {
        Create(Car.MaximumAnnualKilometres).AnnualKilometres.ShouldBe(Car.MaximumAnnualKilometres);
    }

    // 15 000 km at 7.7 L/100 km burn 1 155 L: 1 886.115 $ at 1.633 $ rounds half up to 1 886.12 $, and 1 966.965 $ at 1.703 $ to
    // 1 966.97 $, never to the even cent (data/reference-cases/README.md, car.fuel).
    [Theory]
    [InlineData(15000, 1.633, 1886.12)]
    [InlineData(15000, 1.703, 1966.97)]
    [InlineData(8000, 1.633, 1005.93)]
    public void Burns_its_kilometres_at_the_consumption_and_the_price_rounded_half_up_once(int kilometres, decimal price, decimal fuel)
    {
        Create(kilometres).FuelCost(7.7m, price).ShouldBe(new Money(fuel));
    }

    [Theory]
    [InlineData(0, 1.5)]
    [InlineData(8, 0)]
    public void Refuses_a_consumption_or_a_price_not_above_zero(decimal consumption, decimal price)
    {
        Should.Throw<DomainException>(() => Valid().FuelCost(consumption, price));
    }

    // A valid Car, built anew at each call from the valid value of each field below.
    private static Car Valid() => Create(ValidAnnualKilometres);

    private static Car Create(int annualKilometres) =>
        new(annualKilometres);

    private static int ValidAnnualKilometres => 10000;
}
