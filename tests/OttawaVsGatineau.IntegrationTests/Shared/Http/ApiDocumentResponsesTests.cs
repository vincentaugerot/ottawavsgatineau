namespace OttawaVsGatineau.IntegrationTests.Shared.Http;

// The OpenAPI document kept byte for byte (task 5.2, ApiResponses), from which the site generates the types of the API (web/src/api/schema.ts).
public sealed class ApiDocumentResponsesTests(PostgresDatabase database)
{
    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(
            database,
            typeof(ApiDocumentResponsesTests),
            [
                ApiRequest.Get("openapi-v1", "/openapi/v1.json"),
            ]);
}
