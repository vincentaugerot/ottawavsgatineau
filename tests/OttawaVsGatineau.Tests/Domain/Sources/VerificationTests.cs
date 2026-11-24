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
    [InlineData(VerificationStatus.Disputed, Verifier.Maintainer)]
    public void Holds_its_status_who_set_it_and_when(VerificationStatus status, Verifier by)
    {
        var verification = new Verification(status, by, On);

        verification.Status.ShouldBe(status);
        verification.By.ShouldBe(by);
        verification.On.ShouldBe(On);
        verification.ShouldBe(new Verification(status, by, On));
        verification.ShouldNotBe(new Verification(status, by, On.AddDays(1)));
    }

    [Theory]
    [InlineData(VerificationStatus.CounterChecked)]
    [InlineData(VerificationStatus.Reviewed)]
    [InlineData(VerificationStatus.Disputed)]
    public void Refuses_a_status_of_the_maintainer_set_by_an_agent(VerificationStatus status)
    {
        Should.Throw<DomainException>(() => new Verification(status, Verifier.Agent, On));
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
    public void Is_confirmed_by_the_maintainer_once_cross_checked_or_reviewed(VerificationStatus status, bool confirmed)
    {
        SourcesSamples.Verification(status).IsConfirmedByMaintainer.ShouldBe(confirmed);
    }
}
