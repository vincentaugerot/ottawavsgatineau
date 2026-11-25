using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioEligibleDependantAmountTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = OntarioEligibleDependantAmount();

        value.BaseAmount.ShouldBe(Dollars(12000m));
        value.Maximum.ShouldBe(Dollars(11000m));
        value.ShouldBe(OntarioEligibleDependantAmount());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount_and_a_maximum_above_the_base_amount()
    {
        Should.Throw<DomainException>(() => new OntarioEligibleDependantAmount(null!, Dollars(11000m))).Message.ShouldContain("base amount");
        Should.Throw<DomainException>(() => new OntarioEligibleDependantAmount(Dollars(-1m), Money.Zero)).Message.ShouldContain("base amount");
        Should.Throw<DomainException>(() => new OntarioEligibleDependantAmount(Dollars(12000m), null!)).Message.ShouldContain("maximum");
        Should.Throw<DomainException>(() => new OntarioEligibleDependantAmount(Dollars(12000m), Dollars(-1m))).Message.ShouldContain("maximum");
        Should.Throw<DomainException>(() => new OntarioEligibleDependantAmount(Dollars(12000m), Dollars(12000.01m))).Message.ShouldContain("above its base amount");
    }

    // ON428, line 58160 (lines 14 to 16): the lesser of the maximum and the base amount less the net income of the dependant.
    [Theory]
    [InlineData(0, 11000)]
    [InlineData(1000, 11000)]
    [InlineData(1000.01, 10999.99)]
    [InlineData(12000, 0)]
    [InlineData(13000, 0)]
    public void Is_the_base_amount_less_the_net_income_of_the_dependant_up_to_its_maximum(decimal dependant, decimal expected)
    {
        OntarioEligibleDependantAmount().For(Dollars(dependant)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_net_income()
    {
        Should.Throw<DomainException>(() => OntarioEligibleDependantAmount().For(null!)).Message.ShouldContain("net income");
        Should.Throw<DomainException>(() => OntarioEligibleDependantAmount().For(Dollars(-1m))).Message.ShouldContain("net income");
    }
}
