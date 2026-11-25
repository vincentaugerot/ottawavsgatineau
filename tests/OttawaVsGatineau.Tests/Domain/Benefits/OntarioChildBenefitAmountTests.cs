using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class OntarioChildBenefitAmountTests
{
    [Fact]
    public void Its_benefit_is_the_maximum_less_the_reduction_never_negative_and_its_trace_has_the_lines_of_the_cases()
    {
        var amount = new OntarioChildBenefitAmount(Dollars(3400m), Dollars(400m));

        amount.Benefit.ShouldBe(Dollars(3000m));
        amount.Trace.Steps.Select(step => step.LineId).ShouldBe(
            ["benefits.ontario-child.base-amount", "benefits.ontario-child.reduction", "benefits.ontario-child.benefit"]);
        amount.Trace.Step("benefits.ontario-child.benefit").Amount.ShouldBe(Dollars(3000m));
        new OntarioChildBenefitAmount(Dollars(1700m), Dollars(2800m)).Benefit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_a_maximum_that_is_not_positive_and_a_negative_reduction()
    {
        Should.Throw<DomainException>(() => new OntarioChildBenefitAmount(Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new OntarioChildBenefitAmount(Dollars(1m), Dollars(-1m)));
        Should.Throw<DomainException>(() => new OntarioChildBenefitAmount(Dollars(1m), null!));
    }
}
