using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Childcare.ChildcareSamples;

namespace OttawaVsGatineau.Tests.Domain.Childcare;

public sealed class ChildcareExpenseDeductionTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Deduction();

        value.AnnualLimitUnder7.ShouldBe(Dollars(8000m));
        value.EarnedIncomeNumerator.ShouldBe(2);
        value.EarnedIncomeDenominator.ShouldBe(3);
        value.ShouldBe(Deduction());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_limit_and_a_fraction_outside_0_to_1()
    {
        Should.Throw<DomainException>(() => new ChildcareExpenseDeduction(null!, 2, 3)).Message.ShouldContain("annual limit");
        Should.Throw<DomainException>(() => new ChildcareExpenseDeduction(Dollars(-1m), 2, 3)).Message.ShouldContain("annual limit");
        Should.Throw<DomainException>(() => new ChildcareExpenseDeduction(Dollars(8000m), 0, 3)).Message.ShouldContain("fraction");
        Should.Throw<DomainException>(() => new ChildcareExpenseDeduction(Dollars(8000m), 2, 0)).Message.ShouldContain("fraction");
        Should.Throw<DomainException>(() => new ChildcareExpenseDeduction(Dollars(8000m), 4, 3)).Message.ShouldContain("fraction");
    }

    // T778, part B, line 7: the lesser of the fees, of the limit of the children and of two thirds of the earned income.
    [Theory]
    [InlineData(5000, 1, 55000, 5000)]
    [InlineData(16704, 1, 55000, 8000)]
    [InlineData(30798, 2, 55000, 16000)]
    [InlineData(30798, 2, 20000, 13333.33)]
    [InlineData(30798, 2, 10000.01, 6666.67)]
    [InlineData(5000, 0, 55000, 0)]
    [InlineData(5000, 1, 0, 0)]
    public void Is_the_lesser_of_the_fees_the_limit_of_the_children_and_the_fraction_of_the_earned_income(
        decimal fees, int children, decimal earned, decimal expected)
    {
        Deduction().For(Dollars(fees), children, Dollars(earned)).ShouldBe(Dollars(expected));
    }

    [Fact]
    public void Refuses_missing_or_negative_fees_children_or_earned_income()
    {
        Should.Throw<DomainException>(() => Deduction().For(Dollars(-1m), 1, Money.Zero)).Message.ShouldContain("expenses paid");
        Should.Throw<DomainException>(() => Deduction().For(Money.Zero, -1, Money.Zero)).Message.ShouldContain("children");
        Should.Throw<DomainException>(() => Deduction().For(Money.Zero, 1, null!)).Message.ShouldContain("earned income");
    }
}
