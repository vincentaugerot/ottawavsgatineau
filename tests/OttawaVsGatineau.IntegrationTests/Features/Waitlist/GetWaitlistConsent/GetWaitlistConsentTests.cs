using System.Net;
using System.Net.Http.Json;
using OttawaVsGatineau.Features.Waitlist;
using OttawaVsGatineau.Features.Waitlist.GetWaitlistConsent;

namespace OttawaVsGatineau.IntegrationTests.Features.Waitlist.GetWaitlistConsent;

public sealed class GetWaitlistConsentTests(PostgresDatabase database)
{
    private const string Route = WaitlistModule.Route + "/consent";

    [Fact]
    public async Task Computes_its_dto()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var dto = await response.Content.ReadFromJsonAsync<WaitlistConsentDto>(TestContext.Current.CancellationToken);
        dto.ShouldNotBeNull();
        dto.Version.ShouldBe(WaitlistConsent.CurrentVersion);
        dto.Texts.Select(text => text.Language).ShouldBe(["fr", "en"]);
        dto.Texts[0].Text.ShouldBe(WaitlistConsent.TextOf(WaitlistConsent.CurrentVersion, "fr"));
        dto.Texts[1].Text.ShouldBe(WaitlistConsent.TextOf(WaitlistConsent.CurrentVersion, "en"));
    }

    // The JSON as the site reads it: the version, then the text of each language under its code.
    [Fact]
    public async Task Writes_the_version_and_each_text_under_its_language()
    {
        await using var app = new AppFactory(database);

        var json = await app.CreateClient().GetStringAsync(Route, TestContext.Current.CancellationToken);

        json.ShouldStartWith("{\"version\":\"1\",\"texts\":[{\"language\":\"fr\",\"text\":\"J’accepte qu’Ottawa vs Gatineau garde mon courriel");
    }
}
