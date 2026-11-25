using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class QuebecChildcareCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Cost();

        value.Fees.ShouldBe(Dollars(30798m));
        value.EligibleExpenses.ShouldBe(Dollars(25050m));
        value.FamilyIncome.ShouldBe(Dollars(135458m));
        value.Credit.ShouldBe(Dollars(16783.50m));
        value.ShouldBe(Cost());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount_and_amounts_out_of_order()
    {
        Should.Throw<DomainException>(() => new QuebecChildcareCost(Dollars(-1m), Money.Zero, Money.Zero, Money.Zero)).Message.ShouldContain("fees");
        Should.Throw<DomainException>(() => new QuebecChildcareCost(Dollars(100m), Dollars(100.01m), Money.Zero, Money.Zero)).Message.ShouldContain("above the fees");
        Should.Throw<DomainException>(() => new QuebecChildcareCost(Money.Zero, Money.Zero, Dollars(-1m), Money.Zero)).Message.ShouldContain("family income");
        Should.Throw<DomainException>(() => new QuebecChildcareCost(Dollars(100m), Dollars(50m), Money.Zero, Dollars(50.01m))).Message.ShouldContain("above its eligible expenses");
    }

    [Fact]
    public void Costs_the_fees_less_the_credit_and_traces_its_lines()
    {
        var cost = Cost();

        cost.Total.ShouldBe(Dollars(14014.50m));
        cost.Trace.Steps.Select(step => step.LineId).ShouldBe(
        [
            QuebecChildcareCost.FeesLine, QuebecChildcareCost.EligibleExpensesLine, QuebecChildcareCost.FamilyIncomeLine,
            QuebecChildcareCost.CreditLine, QuebecChildcareCost.TotalLine,
        ]);
        cost.Trace.Step(QuebecChildcareCost.TotalLine).Amount.ShouldBe(cost.Total);
    }

    private static QuebecChildcareCost Cost() => new(Dollars(30798m), Dollars(25050m), Dollars(135458m), Dollars(16783.50m));
}
