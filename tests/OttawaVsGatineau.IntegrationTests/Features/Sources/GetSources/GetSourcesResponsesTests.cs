namespace OttawaVsGatineau.IntegrationTests.Features.Sources.GetSources;

// The responses of GET /sources kept byte for byte (task 5.2, ApiResponses): the sources of 2026 and their citations, the confidence of the day at ApiResponses.Instant, by year, and a 400.
public sealed class GetSourcesResponsesTests(PostgresDatabase database)
{
    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(
            database,
            typeof(GetSourcesResponsesTests),
            [
                ApiRequest.Get("sources-2026", "/sources?year=2026"),
                ApiRequest.Get("400-status-unknown", "/sources?year=2026&status=lost"),
            ]);
}
