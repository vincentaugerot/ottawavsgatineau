namespace OttawaVsGatineau.IntegrationTests.Features.Housing.GetNeighbourhoods;

// The responses of GET /housing/neighbourhoods kept byte for byte (task 5.2, ApiResponses): the neighbourhoods of 2026, their rents and their pairs, and the 400 of a year.
public sealed class GetNeighbourhoodsResponsesTests(PostgresDatabase database)
{
    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(
            database,
            typeof(GetNeighbourhoodsResponsesTests),
            [
                ApiRequest.Get("neighbourhoods-2026", "/housing/neighbourhoods?year=2026"),
                ApiRequest.Get("400-year-missing", "/housing/neighbourhoods"),
                ApiRequest.Get("400-year-not-covered", "/housing/neighbourhoods?year=1999"),
            ]);
}
