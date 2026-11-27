using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class GatineauCarsCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Cars.ShouldBe(ValidCars);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Cars()
    {
        Should.Throw<DomainException>(() => Create(null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Cars()
    {
        Should.Throw<DomainException>(() => Create([default!]));
    }

    [Fact]
    public void Refuses_no_car()
    {
        Should.Throw<DomainException>(() => Create([]));
    }

    // Two cars, one licence each, 15 000 km and 8 000 km: the case of the family of Gatineau (gatineau-transport-family-85000-55000), the
    // reduction rounded for each car, 33.34 $.
    [Fact]
    public void Sums_each_line_over_its_cars_and_traces_the_lines_of_the_cases_in_their_order()
    {
        var cost = Valid();

        cost.Trace.Steps.Select(step => (step.LineId, step.Amount.Amount)).ShouldBe(
        [
            ("car.registration", 494.82m), ("car.registration-tax", 180m), ("car.registration-reduction", 33.34m), ("car.drivers-licence", 100.46m),
            ("car.insurance", 2134m), ("car.fuel", 3016.02m), ("car.total", 5891.96m),
        ]);
        cost.Total.ShouldBe(new Money(5891.96m));
    }

    // A valid GatineauCarsCost, built anew at each call from the valid value of each field below.
    private static GatineauCarsCost Valid() => Create(ValidCars);

    private static GatineauCarsCost Create(IEnumerable<GatineauCarYear> cars) =>
        new(cars);

    private static GatineauCarYear[] ValidCars =>
    [
        new(new Money(247.41m), new Money(90m), new Money(16.67m), new Money(50.23m), new Money(1067m), new Money(1966.97m)),
        new(new Money(247.41m), new Money(90m), new Money(16.67m), new Money(50.23m), new Money(1067m), new Money(1049.05m)),
    ];
}
