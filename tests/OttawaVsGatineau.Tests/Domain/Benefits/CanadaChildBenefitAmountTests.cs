using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class CanadaChildBenefitAmountTests
{
    [Fact]
    public void Its_benefit_is_the_maximum_less_the_reduction_never_negative_and_its_trace_has_the_lines_of_the_cases()
    {
        var amount = new CanadaChildBenefitAmount(Dollars(13000m), Dollars(2600m));

        amount.Benefit.ShouldBe(Dollars(10400m));
        amount.Trace.Steps.Select(step => (step.LineId, step.Amount)).ShouldBe(
        [
            ("benefits.canada-child.base-amount", Dollars(13000m)),
            ("benefits.canada-child.reduction", Dollars(2600m)),
            ("benefits.canada-child.benefit", Dollars(10400m)),
        ]);
        amount.Trace.Steps.ShouldAllBe(step => step.Form == null && step.FormLine == null);
        new CanadaChildBenefitAmount(Dollars(7000m), Dollars(9400m)).Benefit.ShouldBe(Dollars(0m));
        amount.ShouldBe(new CanadaChildBenefitAmount(Dollars(13000m), Dollars(2600m)));
    }

    [Fact]
    public void Refuses_a_maximum_that_is_not_positive_and_a_negative_reduction()
    {
        Should.Throw<DomainException>(() => new CanadaChildBenefitAmount(Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new CanadaChildBenefitAmount(null!, Dollars(0m)));
        Should.Throw<DomainException>(() => new CanadaChildBenefitAmount(Dollars(1m), Dollars(-1m)));
        Should.Throw<DomainException>(() => new CanadaChildBenefitAmount(Dollars(1m), null!));
    }
}
