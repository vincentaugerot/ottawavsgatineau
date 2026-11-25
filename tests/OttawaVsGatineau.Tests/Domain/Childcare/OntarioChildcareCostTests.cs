using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class OntarioChildcareCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Cost();

        value.Fees.ShouldBe(Dollars(11484m));
        value.FamilyIncome.ShouldBe(Dollars(138358m));
        value.Credit.ShouldBe(Dollars(803.88m));
        value.ShouldBe(Cost());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount_and_a_credit_above_the_fees()
    {
        Should.Throw<DomainException>(() => new OntarioChildcareCost(Dollars(-1m), Money.Zero, Money.Zero)).Message.ShouldContain("fees");
        Should.Throw<DomainException>(() => new OntarioChildcareCost(Money.Zero, null!, Money.Zero)).Message.ShouldContain("family income");
        Should.Throw<DomainException>(() => new OntarioChildcareCost(Money.Zero, Money.Zero, Dollars(-1m))).Message.ShouldContain("credit");
        Should.Throw<DomainException>(() => new OntarioChildcareCost(Dollars(100m), Money.Zero, Dollars(100.01m))).Message.ShouldContain("above the fees");
    }

    [Fact]
    public void Costs_the_fees_less_the_credit_and_traces_its_lines()
    {
        var cost = Cost();

        cost.Total.ShouldBe(Dollars(10680.12m));
        cost.Trace.Steps.Select(step => step.LineId).ShouldBe(
            [OntarioChildcareCost.FeesLine, OntarioChildcareCost.FamilyIncomeLine, OntarioChildcareCost.CreditLine, OntarioChildcareCost.TotalLine]);
        cost.Trace.Step(OntarioChildcareCost.TotalLine).Amount.ShouldBe(cost.Total);
        cost.Trace.Step(OntarioChildcareCost.CreditLine).Form.ShouldBe(OntarioChildcareCost.CreditForm);
    }

    private static OntarioChildcareCost Cost() => new(Dollars(11484m), Dollars(138358m), Dollars(803.88m));
}
