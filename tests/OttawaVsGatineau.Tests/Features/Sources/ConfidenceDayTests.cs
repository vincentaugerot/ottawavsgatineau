using Microsoft.Extensions.Time.Testing;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The day of the confidence levels is the day in Ottawa, not that of UTC.
public sealed class ConfidenceDayTests
{
    [Fact]
    public void Is_the_day_in_Ottawa_of_the_instant_of_the_clock()
    {
        // TestInstants.Start is 2100-01-04 at 09:00 UTC, 04:00 in Ottawa (UTC-5 in January): the day starts there at 05:00 UTC.
        ConfidenceDay.Of(new FakeTimeProvider(TestInstants.Start)).ShouldBe(new DateOnly(2100, 1, 4));
        ConfidenceDay.Of(new FakeTimeProvider(TestInstants.Start.AddHours(-4))).ShouldBe(new DateOnly(2100, 1, 4));
        ConfidenceDay.Of(new FakeTimeProvider(TestInstants.Start.AddHours(-4).AddTicks(-1))).ShouldBe(new DateOnly(2100, 1, 3));
    }
}
