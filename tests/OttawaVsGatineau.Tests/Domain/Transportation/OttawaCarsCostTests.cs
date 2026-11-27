using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class OttawaCarsCostTests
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

    // Two cars, one licence each, 15 000 km and 8 000 km: the case of the family of Ottawa (ottawa-transport-family-85000-55000).
    [Fact]
    public void Sums_each_line_over_its_cars_and_traces_the_lines_of_the_cases_in_their_order()
    {
        var cost = Valid();

        cost.Trace.Steps.Select(step => (step.LineId, step.Amount.Amount)).ShouldBe(
        [
            ("car.registration", 0m), ("car.drivers-licence", 36m), ("car.insurance", 4436m), ("car.fuel", 2892.05m), ("car.total", 7364.05m),
        ]);
        cost.Total.ShouldBe(new Money(7364.05m));
        cost.Trace.Steps.ShouldAllBe(step => step.Form == null && step.FormLine == null);
    }

    // A valid OttawaCarsCost, built anew at each call from the valid value of each field below.
    private static OttawaCarsCost Valid() => Create(ValidCars);

    private static OttawaCarsCost Create(IEnumerable<OttawaCarYear> cars) =>
        new(cars);

    private static OttawaCarYear[] ValidCars =>
    [
        new(Money.Zero, new Money(18m), new Money(2218m), new Money(1886.12m)),
        new(Money.Zero, new Money(18m), new Money(2218m), new Money(1005.93m)),
    ];
}
