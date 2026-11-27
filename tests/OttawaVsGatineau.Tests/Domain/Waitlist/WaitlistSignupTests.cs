using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Waitlist;

namespace OttawaVsGatineau.Tests.Domain.Waitlist;

public sealed class WaitlistSignupTests
{
    private static readonly DateTimeOffset ReceivedAt = new(2026, 11, 27, 18, 42, 0, TimeSpan.Zero);

    [Fact]
    public void Join_gives_the_new_WaitlistSignup_its_state()
    {
        var aggregate = Join();

        aggregate.Id.Value.ShouldNotBe(Guid.Empty);
        aggregate.Email.ShouldBe(new EmailAddress("jo@example.ca"));
        aggregate.Language.ShouldBe(WaitlistLanguage.French);
        aggregate.ConsentVersion.ShouldBe("1");
        aggregate.ReceivedAt.ShouldBe(ReceivedAt);
    }

    [Fact]
    public void Join_gives_each_WaitlistSignup_its_own_identifier()
    {
        Join().Id.ShouldNotBe(Join().Id);
    }

    [Fact]
    public void Join_keeps_the_instant_in_UTC()
    {
        var inOttawa = new DateTimeOffset(2026, 11, 27, 13, 42, 0, TimeSpan.FromHours(-5));

        var aggregate = Join(receivedAt: inOttawa);

        aggregate.ReceivedAt.ShouldBe(ReceivedAt);
        aggregate.ReceivedAt.Offset.ShouldBe(TimeSpan.Zero);
    }

    [Fact]
    public void Join_trims_the_version_of_the_consent()
    {
        Join(consentVersion: " 1 ").ConsentVersion.ShouldBe("1");
    }

    [Fact]
    public void Join_refuses_a_language_that_the_domain_does_not_define()
    {
        Should.Throw<DomainException>(() => Join(language: (WaitlistLanguage)7));
        Should.Throw<DomainException>(() => Join(language: default));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Join_refuses_a_sign_up_without_the_version_of_its_consent(string consentVersion)
    {
        Should.Throw<DomainException>(() => Join(consentVersion: consentVersion));
    }

    [Fact]
    public void Join_refuses_a_version_of_the_consent_longer_than_its_column()
    {
        Join(consentVersion: new string('1', WaitlistSignup.MaximumConsentVersionLength)).ConsentVersion.Length
            .ShouldBe(WaitlistSignup.MaximumConsentVersionLength);
        Should.Throw<DomainException>(() => Join(consentVersion: new string('1', WaitlistSignup.MaximumConsentVersionLength + 1)));
    }

    [Fact]
    public void Join_refuses_a_sign_up_without_its_instant()
    {
        Should.Throw<DomainException>(() => Join(receivedAt: default(DateTimeOffset)));
    }

    [Fact]
    public void Join_raises_no_event_since_no_email_is_sent()
    {
        Join().DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void DequeueDomainEvents_returns_the_raised_events_once_and_empties_the_list()
    {
        var aggregate = Join();
        var raised = aggregate.DomainEvents.ToArray();

        aggregate.DequeueDomainEvents().ShouldBe(raised);
        aggregate.DomainEvents.ShouldBeEmpty();
        aggregate.DequeueDomainEvents().ShouldBeEmpty();
    }

    private static WaitlistSignup Join(
        WaitlistLanguage language = WaitlistLanguage.French,
        string consentVersion = "1",
        DateTimeOffset? receivedAt = null) =>
        WaitlistSignup.Join(new EmailAddress("Jo@Example.ca"), language, consentVersion, receivedAt ?? ReceivedAt);
}
