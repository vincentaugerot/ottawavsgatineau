namespace OttawaVsGatineau.IntegrationTests.Features.Comparison.GetHouseholdArchetypes;

// The responses of GET /comparisons/archetypes kept byte for byte (task 5.2, ApiResponses): the eight archetypes of 2026 and its 400.
public sealed class GetHouseholdArchetypesResponsesTests(PostgresDatabase database)
{
    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(
            database,
            typeof(GetHouseholdArchetypesResponsesTests),
            [
                ApiRequest.Get("archetypes-2026", "/comparisons/archetypes?year=2026"),
                ApiRequest.Get("400-year-missing", "/comparisons/archetypes"),
                ApiRequest.Get("400-year-not-covered", "/comparisons/archetypes?year=1999"),
            ]);
}
