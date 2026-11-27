using OttawaVsGatineau.Features.Waitlist;

namespace OttawaVsGatineau.Tests.Features.Waitlist;

// A text of consent once served never changes: each sign-up stores the version that a person agreed to, so a new text is a new
// version. These tests pin every text, word for word: a test that fails here after a change of a text asks for a new version
// (WaitlistConsent.CurrentVersion), the old one kept, never for a new expected text.
public sealed class WaitlistConsentTests
{
    [Fact]
    public void Pins_the_text_of_version_1_in_each_language()
    {
        WaitlistConsent.TextOf("1", "fr").ShouldBe(
            "J’accepte qu’Ottawa vs Gatineau garde mon courriel et ma langue pour m’annoncer la sortie du rapport détaillé, comme le décrit la politique de confidentialité. Je peux retirer mon consentement en tout temps.");
        WaitlistConsent.TextOf("1", "en").ShouldBe(
            "I agree that Ottawa vs Gatineau keeps my email address and my language to tell me when the detailed report comes out, as the privacy policy describes. I can withdraw my consent at any time.");
    }

    [Fact]
    public void Knows_every_version_its_current_one_last()
    {
        WaitlistConsent.AllVersions.ShouldBe(["1"]);
        WaitlistConsent.AllVersions[^1].ShouldBe(WaitlistConsent.CurrentVersion);
    }

    [Fact]
    public void Has_a_text_of_every_version_in_every_language_without_an_em_dash()
    {
        foreach (var version in WaitlistConsent.AllVersions)
        {
            WaitlistConsent.IsVersion(version).ShouldBeTrue();
            foreach (var language in WaitlistNames.AllLanguages)
            {
                var text = WaitlistConsent.TextOf(version, language);
                text.ShouldNotBeNullOrWhiteSpace();
                text.ShouldNotContain("\u2014");
            }
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("2")]
    public void Knows_no_other_version(string? version)
    {
        WaitlistConsent.IsVersion(version).ShouldBeFalse();
        if (version is not null)
            Should.Throw<ArgumentException>(() => WaitlistConsent.TextOf(version, "fr"));
    }

    [Fact]
    public void Has_no_text_in_a_language_that_the_waitlist_does_not_know()
    {
        Should.Throw<ArgumentException>(() => WaitlistConsent.TextOf(WaitlistConsent.CurrentVersion, "es"));
    }
}
