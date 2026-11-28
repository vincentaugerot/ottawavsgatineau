namespace OttawaVsGatineau.IntegrationTests.Features.Sources.GetBeyondMoney;

// The responses of GET /sources/beyond-money kept byte for byte (task 5.2, ApiResponses): the points of 2026 and the 400 of a year.
public sealed class GetBeyondMoneyResponsesTests(PostgresDatabase database)
{
    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(
            database,
            typeof(GetBeyondMoneyResponsesTests),
            [
                ApiRequest.Get("beyond-money-2026", "/sources/beyond-money?year=2026"),
                ApiRequest.Get("400-year-missing", "/sources/beyond-money"),
                ApiRequest.Get("400-year-without-points", "/sources/beyond-money?year=1999"),
            ]);
}
