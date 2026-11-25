using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class CoupleParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Couple();

        value.Year.ShouldBe(2026);
        value.Federal.ShouldBe(FederalSpouseAmount());
        value.Ontario.ShouldBe(OntarioSpouseAmount());
        value.ShouldBe(Couple());
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_2000_to_2099(int year)
    {
        Should.Throw<DomainException>(() => new CoupleParameters(year, FederalSpouseAmount(), OntarioSpouseAmount())).Message.ShouldContain($"{year}");
    }

    [Fact]
    public void Refuses_a_missing_amount_for_a_spouse()
    {
        Should.Throw<DomainException>(() => new CoupleParameters(2026, null!, OntarioSpouseAmount())).Message.ShouldContain("federal");
        Should.Throw<DomainException>(() => new CoupleParameters(2026, FederalSpouseAmount(), null!)).Message.ShouldContain("Ontario");
    }

    // The adult of the highest net income claims the amount for its spouse, the first one on a tie.
    [Theory]
    [InlineData(50000, 10000, true)]
    [InlineData(50000, 50000, true)]
    [InlineData(10000, 50000, false)]
    public void The_adult_of_the_highest_net_income_claims_the_amount_the_first_on_a_tie(decimal first, decimal second, bool firstClaims)
    {
        CoupleParameters.FirstClaims(Dollars(first), Dollars(second)).ShouldBe(firstClaims);
    }

    [Fact]
    public void Gives_the_federal_amount_to_the_adult_who_claims_it_and_nothing_to_the_other()
    {
        Couple().FederalSpouseAmounts(Dollars(100000m), Dollars(4000m)).ShouldBe((Dollars(11000m), Money.Zero));
        Couple().FederalSpouseAmounts(Dollars(4000m), Dollars(100000m)).ShouldBe((Money.Zero, Dollars(11000m)));
        Couple().FederalSpouseAmounts(Dollars(50000m), Dollars(50000m)).ShouldBe((Money.Zero, Money.Zero));
    }

    [Fact]
    public void Gives_the_ontario_amount_to_the_adult_who_claims_it_and_nothing_to_the_other()
    {
        Couple().OntarioSpouseAmounts(Dollars(100000m), Dollars(4000m)).ShouldBe((Dollars(8000m), Money.Zero));
        Couple().OntarioSpouseAmounts(Dollars(4000m), Dollars(100000m)).ShouldBe((Money.Zero, Dollars(8000m)));
    }

    [Fact]
    public void Refuses_a_missing_net_income()
    {
        Should.Throw<DomainException>(() => CoupleParameters.FirstClaims(null!, Money.Zero));
        Should.Throw<DomainException>(() => CoupleParameters.FirstClaims(Money.Zero, null!));
    }
}
