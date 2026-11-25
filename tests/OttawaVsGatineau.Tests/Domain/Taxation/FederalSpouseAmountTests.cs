using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalSpouseAmountTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = FederalSpouseAmount();

        value.Base.ShouldBe(BasicPersonalAmount());
        value.ShouldBe(FederalSpouseAmount());
    }

    [Fact]
    public void Refuses_a_missing_base()
    {
        Should.Throw<DomainException>(() => new FederalSpouseAmount(null!)).Message.ShouldContain("maximum");
    }

    // Schedule 5, lines 1 to 5: the base for the net income of the claimant less the net income of the spouse, never negative.
    [Theory]
    [InlineData(100000, 0, 15000)]
    [InlineData(100000, 4000, 11000)]
    [InlineData(100000, 15000, 0)]
    [InlineData(100000, 20000, 0)]
    [InlineData(200000, 4000, 10000)]
    [InlineData(300000, 4000, 9000)]
    public void Is_the_base_for_the_net_income_of_the_claimant_less_the_net_income_of_the_spouse(decimal claimant, decimal spouse, decimal expected)
    {
        FederalSpouseAmount().For(Dollars(claimant), Dollars(spouse)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_missing_net_income()
    {
        Should.Throw<DomainException>(() => FederalSpouseAmount().For(null!, Money.Zero));
        Should.Throw<DomainException>(() => FederalSpouseAmount().For(Money.Zero, null!));
    }
}
