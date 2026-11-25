using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class OntarioSalesTaxCreditAmountTests
{
    [Fact]
    public void Its_credit_is_the_amount_less_the_reduction_never_negative_and_its_trace_has_the_lines_of_the_cases()
    {
        var amount = new OntarioSalesTaxCreditAmount(Dollars(1200m), Dollars(160m));

        amount.Credit.ShouldBe(Dollars(1040m));
        amount.Trace.Steps.Select(step => step.LineId).ShouldBe(
            ["benefits.ontario-sales-tax.base-amount", "benefits.ontario-sales-tax.reduction", "benefits.ontario-sales-tax.credit"]);
        new OntarioSalesTaxCreditAmount(Dollars(400m), Dollars(2800m)).Credit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_an_amount_that_is_not_positive_and_a_negative_reduction()
    {
        Should.Throw<DomainException>(() => new OntarioSalesTaxCreditAmount(Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new OntarioSalesTaxCreditAmount(Dollars(1m), Dollars(-1m)));
        Should.Throw<DomainException>(() => new OntarioSalesTaxCreditAmount(null!, Dollars(0m)));
    }
}
