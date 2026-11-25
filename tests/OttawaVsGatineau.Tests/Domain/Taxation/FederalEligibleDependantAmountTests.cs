using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalEligibleDependantAmountTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = FederalEligibleDependantAmount();

        value.Base.ShouldBe(BasicPersonalAmount());
        value.ShouldBe(FederalEligibleDependantAmount());
    }

    [Fact]
    public void Refuses_a_missing_base()
    {
        Should.Throw<DomainException>(() => new FederalEligibleDependantAmount(null!)).Message.ShouldContain("maximum");
    }

    // Schedule 5, line 30400: the base for the net income of the claimant, less the net income of the dependant, never negative.
    [Theory]
    [InlineData(50000, 0, 15000)]
    [InlineData(50000, 4000, 11000)]
    [InlineData(50000, 15000, 0)]
    [InlineData(50000, 16000, 0)]
    [InlineData(200000, 0, 14000)]
    [InlineData(300000, 0, 13000)]
    public void Is_the_base_of_the_net_income_of_the_claimant_less_that_of_the_dependant(decimal claimant, decimal dependant, decimal expected)
    {
        FederalEligibleDependantAmount().For(Dollars(claimant), Dollars(dependant)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_net_income()
    {
        Should.Throw<DomainException>(() => FederalEligibleDependantAmount().For(null!, Money.Zero)).Message.ShouldContain("net income");
        Should.Throw<DomainException>(() => FederalEligibleDependantAmount().For(Money.Zero, null!)).Message.ShouldContain("net income");
        Should.Throw<DomainException>(() => FederalEligibleDependantAmount().For(Money.Zero, Dollars(-1m))).Message.ShouldContain("negative");
    }
}
