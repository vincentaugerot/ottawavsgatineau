using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class CanadaChildBenefitReductionTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var reduction = new CanadaChildBenefitReduction(Percent(7m), Dollars(2800m), Percent(3m));

        reduction.FirstRate.ShouldBe(Percent(7m));
        reduction.SecondBaseAmount.ShouldBe(Dollars(2800m));
        reduction.SecondRate.ShouldBe(Percent(3m));
        reduction.ShouldBe(new CanadaChildBenefitReduction(Percent(7m), Dollars(2800m), Percent(3m)));
        reduction.ShouldNotBe(new CanadaChildBenefitReduction(Percent(7m), Dollars(2800.01m), Percent(3m)));
    }

    [Fact]
    public void Refuses_a_missing_value_or_a_negative_fixed_amount()
    {
        Should.Throw<DomainException>(() => new CanadaChildBenefitReduction(null!, Dollars(2800m), Percent(3m)));
        Should.Throw<DomainException>(() => new CanadaChildBenefitReduction(Percent(7m), null!, Percent(3m)));
        Should.Throw<DomainException>(() => new CanadaChildBenefitReduction(Percent(7m), Dollars(-1m), Percent(3m)));
        Should.Throw<DomainException>(() => new CanadaChildBenefitReduction(Percent(7m), Dollars(2800m), null!));
        new CanadaChildBenefitReduction(Percent(7m), Dollars(0m), Percent(3m)).SecondBaseAmount.ShouldBe(Dollars(0m));
    }
}
