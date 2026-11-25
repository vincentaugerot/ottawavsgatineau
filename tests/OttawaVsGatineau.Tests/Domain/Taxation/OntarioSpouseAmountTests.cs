using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioSpouseAmountTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = OntarioSpouseAmount();

        value.BaseAmount.ShouldBe(Dollars(12000m));
        value.Maximum.ShouldBe(Dollars(11000m));
        value.ShouldBe(OntarioSpouseAmount());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => new OntarioSpouseAmount(null!, Dollars(11000m))).Message.ShouldContain("base amount");
        Should.Throw<DomainException>(() => new OntarioSpouseAmount(Dollars(-1m), Dollars(0m))).Message.ShouldContain("base amount");
        Should.Throw<DomainException>(() => new OntarioSpouseAmount(Dollars(12000m), null!)).Message.ShouldContain("maximum");
        Should.Throw<DomainException>(() => new OntarioSpouseAmount(Dollars(12000m), Dollars(-1m))).Message.ShouldContain("maximum");
    }

    [Fact]
    public void Refuses_a_maximum_above_the_base_amount()
    {
        Should.Throw<DomainException>(() => new OntarioSpouseAmount(Dollars(12000m), Dollars(12000.01m))).Message.ShouldContain("above its base amount");
    }

    // ON428, lines 11 to 13: the lesser of the maximum and the base amount less the net income of the spouse, never negative.
    [Theory]
    [InlineData(0, 11000)]
    [InlineData(1000, 11000)]
    [InlineData(1000.01, 10999.99)]
    [InlineData(11915, 85)]
    [InlineData(12000, 0)]
    [InlineData(50000, 0)]
    public void Is_the_base_amount_less_the_net_income_of_the_spouse_up_to_its_maximum(decimal spouse, decimal expected)
    {
        OntarioSpouseAmount().For(Dollars(spouse)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_a_missing_net_income()
    {
        Should.Throw<DomainException>(() => OntarioSpouseAmount().For(null!));
    }
}
