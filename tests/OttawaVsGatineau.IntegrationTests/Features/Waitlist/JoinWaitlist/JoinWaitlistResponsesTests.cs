namespace OttawaVsGatineau.IntegrationTests.Features.Waitlist.JoinWaitlist;

// The 400 of POST /waitlist kept byte for byte (task 5.2, ApiResponses), each answered before the database: a sign-up that the database records answers with the address it was sent, which its own tests check.
public sealed class JoinWaitlistResponsesTests(PostgresDatabase database)
{
    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(
            database,
            typeof(JoinWaitlistResponsesTests),
            [
                ApiRequest.Post("400-every-field-missing", "/waitlist", "{}"),
                ApiRequest.Post("400-email-malformed", "/waitlist", """{ "email": "nobody", "language": "fr", "consentVersion": "1" }"""),
                ApiRequest.Post("400-language-unknown", "/waitlist", """{ "email": "nobody@example.com", "language": "de", "consentVersion": "1" }"""),
                ApiRequest.Post("400-consent-version-unknown", "/waitlist", """{ "email": "nobody@example.com", "language": "fr", "consentVersion": "0" }"""),
            ]);
}
