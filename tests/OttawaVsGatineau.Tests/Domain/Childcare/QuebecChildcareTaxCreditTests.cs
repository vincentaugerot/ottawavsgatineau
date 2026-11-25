using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class QuebecChildcareTaxCreditTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        QuebecCredit().ExpenseLimitUnder7.ShouldBe(Dollars(12000m));
        QuebecCredit().Rates.ShouldBe(QuebecRates());
        QuebecCredit().ShouldBe(QuebecCredit());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_limit_and_missing_rates()
    {
        Should.Throw<DomainException>(() => new QuebecChildcareTaxCredit(Dollars(-1m), QuebecRates())).Message.ShouldContain("limit");
        Should.Throw<DomainException>(() => new QuebecChildcareTaxCredit(Dollars(12000m), null!)).Message.ShouldContain("needs its rates");
    }

    // Schedule C, line 85: the lesser of the expenses and of the limit of the children.
    [Theory]
    [InlineData(10000, 1, 10000)]
    [InlineData(16704, 1, 12000)]
    [InlineData(30798, 2, 24000)]
    [InlineData(5000, 0, 0)]
    public void Limits_the_eligible_expenses_to_the_limit_of_the_children(decimal expenses, int children, decimal expected)
    {
        QuebecCredit().EligibleExpenses(Dollars(expenses), children).ShouldBe(Dollars(expected));
    }

    // Lines 92 and 94: the rate of the family income times the eligible expenses, rounded to the cent.
    [Theory]
    [InlineData(20000, 10000, 7800)]
    [InlineData(60000, 12000, 8400)]
    [InlineData(135458, 25050, 16783.50)]
    public void Is_the_rate_of_the_family_income_times_the_eligible_expenses(decimal income, decimal expenses, decimal expected)
    {
        QuebecCredit().For(Dollars(income), Dollars(expenses)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_negative_expenses_or_children()
    {
        Should.Throw<DomainException>(() => QuebecCredit().EligibleExpenses(Dollars(-1m), 1)).Message.ShouldContain("expenses");
        Should.Throw<DomainException>(() => QuebecCredit().EligibleExpenses(Money.Zero, -1)).Message.ShouldContain("children");
        Should.Throw<DomainException>(() => QuebecCredit().For(Dollars(20000m), Dollars(-1m))).Message.ShouldContain("eligible expenses");
    }
}
