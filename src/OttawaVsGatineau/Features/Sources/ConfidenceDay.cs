namespace OttawaVsGatineau.Features.Sources;

// The day on which the API computes the confidence level it shows (docs/architecture.md, D3): the day in Ottawa (America/Toronto),
// where the households of the site live, from the TimeProvider of the application (HS010). It decides whether a current price is
// still valid, for the citations of GET /sources and for the lines of GET /comparisons alike.
public static class ConfidenceDay
{
    public static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");

    public static DateOnly Of(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), TimeZone).DateTime);
    }
}
