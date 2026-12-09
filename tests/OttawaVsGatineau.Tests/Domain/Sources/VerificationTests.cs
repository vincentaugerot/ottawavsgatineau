using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class VerificationTests
{
    private static readonly DateOnly On = SourcesSamples.Today;

    [Theory]
    [InlineData(VerificationStatus.Captured, Verifier.Agent)]
    [InlineData(VerificationStatus.Captured, Verifier.Maintainer)]
    [InlineData(VerificationStatus.CounterChecked, Verifier.Maintainer)]
    [InlineData(VerificationStatus.Reviewed, Verifier.Maintainer)]
    public void Holds_its_status_who_set_it_and_when(VerificationStatus status, Verifier by)
    {
        var verification = new Verification(status, by, On);

        verification.Status.ShouldBe(status);
        verification.By.ShouldBe(by);
        verification.On.ShouldBe(On);
        verification.Note.ShouldBeNull();
        verification.ShouldBe(new Verification(status, by, On));
        verification.ShouldNotBe(new Verification(status, by, On.AddDays(1)));
    }

    [Theory]
    [InlineData(VerificationStatus.Captured, Verifier.Agent)]
    [InlineData(VerificationStatus.CounterChecked, Verifier.Maintainer)]
    [InlineData(VerificationStatus.Reviewed, Verifier.Maintainer)]
    [InlineData(VerificationStatus.Disputed, Verifier.Maintainer)]
    [InlineData(VerificationStatus.CounterChecked, Verifier.Agent)]
    [InlineData(VerificationStatus.Reviewed, Verifier.Agent)]
    [InlineData(VerificationStatus.Disputed, Verifier.Agent)]
    public void Holds_the_note_of_its_status(VerificationStatus status, Verifier by)
    {
        var verification = new Verification(status, by, On, "Le taux est au tableau 2 et non au tableau 1.");

        verification.Note.ShouldBe("Le taux est au tableau 2 et non au tableau 1.");
        verification.ShouldBe(new Verification(status, by, On, "Le taux est au tableau 2 et non au tableau 1."));
        verification.ShouldNotBe(new Verification(status, by, On, "Une autre note."));
    }

    [Fact]
    public void Refuses_a_dispute_without_its_note()
    {
        Should.Throw<DomainException>(() => new Verification(VerificationStatus.Disputed, Verifier.Maintainer, On))
            .Message.ShouldBe("A disputed citation needs a note that says what was not found in the source.");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Refuses_a_blank_note(string note)
    {
        Should.Throw<DomainException>(() => new Verification(VerificationStatus.CounterChecked, Verifier.Maintainer, On, note));
    }

    [Theory]
    [InlineData(VerificationStatus.CounterChecked)]
    [InlineData(VerificationStatus.Reviewed)]
    [InlineData(VerificationStatus.Disputed)]
    public void Refuses_a_second_reading_of_an_agent_that_does_not_name_itself(VerificationStatus status)
    {
        Should.Throw<DomainException>(() => new Verification(status, Verifier.Agent, On))
            .Message.ShouldBe(
                $"An agent that sets the verification status {status} names itself in its note: never the agent that captured the value.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void Refuses_an_unknown_status(int status)
    {
        Should.Throw<DomainException>(() => new Verification((VerificationStatus)status, Verifier.Maintainer, On));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void Refuses_an_unknown_verifier(int by)
    {
        Should.Throw<DomainException>(() => new Verification(VerificationStatus.Captured, (Verifier)by, On));
    }

    [Theory]
    [InlineData(VerificationStatus.Captured, false)]
    [InlineData(VerificationStatus.CounterChecked, true)]
    [InlineData(VerificationStatus.Reviewed, true)]
    [InlineData(VerificationStatus.Disputed, false)]
    public void Is_confirmed_once_cross_checked_or_reviewed(VerificationStatus status, bool confirmed)
    {
        SourcesSamples.Verification(status).IsConfirmed.ShouldBe(confirmed);
    }
}
