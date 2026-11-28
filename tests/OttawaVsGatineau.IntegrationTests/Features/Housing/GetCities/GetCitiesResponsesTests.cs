namespace OttawaVsGatineau.IntegrationTests.Features.Housing.GetCities;

// The responses of GET /housing/cities kept byte for byte (task 5.2, ApiResponses): the average of each city in 2026, and the 400 of a year.
public sealed class GetCitiesResponsesTests(PostgresDatabase database)
{
    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(
            database,
            typeof(GetCitiesResponsesTests),
            [
                ApiRequest.Get("cities-2026", "/housing/cities?year=2026"),
                ApiRequest.Get("400-year-missing", "/housing/cities"),
                ApiRequest.Get("400-year-not-covered", "/housing/cities?year=1999"),
            ]);
}
