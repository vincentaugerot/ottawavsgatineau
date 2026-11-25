using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class CanadaWorkersBenefitAmountsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var amounts = new CanadaWorkersBenefitAmounts(Dollars(1600m), Dollars(25000m));

        amounts.Maximum.ShouldBe(Dollars(1600m));
        amounts.ReductionThreshold.ShouldBe(Dollars(25000m));
        amounts.ShouldBe(new CanadaWorkersBenefitAmounts(Dollars(1600m), Dollars(25000m)));
    }

    [Fact]
    public void Refuses_a_maximum_or_a_threshold_that_is_missing_or_not_positive()
    {
        Should.Throw<DomainException>(() => new CanadaWorkersBenefitAmounts(Dollars(0m), Dollars(25000m))).Message.ShouldContain("maximum");
        Should.Throw<DomainException>(() => new CanadaWorkersBenefitAmounts(null!, Dollars(25000m)));
        Should.Throw<DomainException>(() => new CanadaWorkersBenefitAmounts(Dollars(1600m), Dollars(0m))).Message.ShouldContain("threshold");
        Should.Throw<DomainException>(() => new CanadaWorkersBenefitAmounts(Dollars(1600m), null!));
    }
}
