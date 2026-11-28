namespace OttawaVsGatineau.IntegrationTests.Features.Waitlist.GetWaitlistConsent;

// The response of GET /waitlist/consent kept byte for byte (task 5.2, ApiResponses): the version of the text of consent and its texts.
public sealed class GetWaitlistConsentResponsesTests(PostgresDatabase database)
{
    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(
            database,
            typeof(GetWaitlistConsentResponsesTests),
            [
                ApiRequest.Get("consent", "/waitlist/consent"),
            ]);
}
