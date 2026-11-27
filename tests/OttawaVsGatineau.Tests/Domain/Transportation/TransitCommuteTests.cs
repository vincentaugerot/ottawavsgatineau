using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class TransitCommuteTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.TeleworkDaysPerWeek.ShouldBe(ValidTeleworkDaysPerWeek);
        value.ShouldBe(Valid());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void Refuses_telework_days_outside_0_to_5(int days)
    {
        Should.Throw<DomainException>(() => Create(days));
    }

    // A round trip each day at the office, 52 weeks: 3 days give 312 fares, 5 days 520, 5 days of telework none.
    [Theory]
    [InlineData(0, 5, 520)]
    [InlineData(2, 3, 312)]
    [InlineData(3, 2, 208)]
    [InlineData(5, 0, 0)]
    public void Goes_to_the_office_the_days_it_does_not_telework_a_round_trip_each(int telework, int office, int trips)
    {
        var commute = Create(telework);

        commute.OfficeDaysPerWeek.ShouldBe(office);
        commute.TripsPerYear.ShouldBe(trips);
    }

    // A valid TransitCommute, built anew at each call from the valid value of each field below.
    private static TransitCommute Valid() => Create(ValidTeleworkDaysPerWeek);

    private static TransitCommute Create(int teleworkDaysPerWeek) =>
        new(teleworkDaysPerWeek);

    private static int ValidTeleworkDaysPerWeek => 2;
}
