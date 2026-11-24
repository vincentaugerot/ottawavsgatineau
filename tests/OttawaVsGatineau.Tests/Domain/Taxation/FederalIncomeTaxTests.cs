using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalIncomeTaxTests
{
    private static FederalIncomeTax Sample(bool reduced = false) => new(
        employmentIncome: Dollars(85000m),
        cppEnhancedDeduction: Dollars(1127m),
        taxOnTaxableIncome: Dollars(13389.97m),
        basicPersonalAmount: Dollars(16452m),
        basicPersonalAmountReduced: reduced,
        cppBaseAmount: Dollars(3519.45m),
        eiPremiumAmount: Dollars(1123.07m),
        canadaEmploymentAmount: Dollars(1501m),
        nonRefundableCredits: Dollars(3163.37m));

    [Fact]
    public void Holds_its_amounts_and_equals_another_with_the_same()
    {
        var tax = Sample();

        tax.EmploymentIncome.ShouldBe(Dollars(85000m));
        tax.CppEnhancedDeduction.ShouldBe(Dollars(1127m));
        tax.TaxOnTaxableIncome.ShouldBe(Dollars(13389.97m));
        tax.BasicPersonalAmount.ShouldBe(Dollars(16452m));
        tax.BasicPersonalAmountReduced.ShouldBeFalse();
        tax.CppBaseAmount.ShouldBe(Dollars(3519.45m));
        tax.EiPremiumAmount.ShouldBe(Dollars(1123.07m));
        tax.CanadaEmploymentAmount.ShouldBe(Dollars(1501m));
        tax.NonRefundableCredits.ShouldBe(Dollars(3163.37m));
        tax.ShouldBe(Sample());
        tax.ShouldNotBe(Sample(reduced: true));
    }

    [Fact]
    public void Computes_the_net_income_the_taxable_income_the_credit_amounts_and_the_tax()
    {
        var tax = Sample();

        tax.NetIncome.ShouldBe(Dollars(83873m));
        tax.TaxableIncome.ShouldBe(Dollars(83873m));
        tax.CreditAmounts.ShouldBe(Dollars(22595.52m));
        tax.BasicTax.ShouldBe(Dollars(10226.60m));
        tax.NetTax.ShouldBe(Dollars(10226.60m));
    }

    [Fact]
    public void Never_gives_a_negative_tax()
    {
        var tax = new FederalIncomeTax(Dollars(1000m), Money.Zero, Dollars(100m), Dollars(15000m), false, Money.Zero, Dollars(16m), Dollars(1000m), Dollars(1601.60m));

        tax.BasicTax.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Traces_its_thirteen_lines_on_the_t1()
    {
        Sample().Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("federal.employment-income", "t1", "10100", Dollars(85000m)),
            ("federal.cpp-enhanced-deduction", "t1", "22215", Dollars(1127m)),
            ("federal.net-income", "t1", "23600", Dollars(83873m)),
            ("federal.taxable-income", "t1", "26000", Dollars(83873m)),
            ("federal.tax-on-taxable-income", "t1", "étape 5, partie A, ligne 76 (puis 40400)", Dollars(13389.97m)),
            ("federal.basic-personal-amount", "t1", "30000", Dollars(16452m)),
            ("federal.cpp-base-amount", "t1", "30800", Dollars(3519.45m)),
            ("federal.ei-premium-amount", "t1", "31200", Dollars(1123.07m)),
            ("federal.canada-employment-amount", "t1", "31260", Dollars(1501m)),
            ("federal.credit-amounts", "t1", "33500", Dollars(22595.52m)),
            ("federal.non-refundable-credits", "t1", "33800 (puis 35000)", Dollars(3163.37m)),
            ("federal.basic-tax", "t1", "42900", Dollars(10226.60m)),
            ("federal.net-tax", "t1", "42000", Dollars(10226.60m)),
        ]);
    }

    [Fact]
    public void Traces_a_reduced_basic_personal_amount_on_the_federal_worksheet()
    {
        var step = Sample(reduced: true).Trace.Step("federal.basic-personal-amount");

        step.Form.ShouldBe("t1-federal-worksheet");
        step.FormLine.ShouldBe("ligne 30000, lignes 1 à 11 (puis T1, 30000)");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void Refuses_a_missing_or_negative_amount(int index)
    {
        Money?[] amounts = [Dollars(85000m), Dollars(1127m), Dollars(13389.97m), Dollars(16452m), Dollars(3519.45m), Dollars(1123.07m), Dollars(1501m), Dollars(3163.37m)];

        amounts[index] = null;
        Should.Throw<DomainException>(() => Build(amounts));
        amounts[index] = Dollars(-0.01m);
        Should.Throw<DomainException>(() => Build(amounts)).Message.ShouldContain("negative");
    }

    [Fact]
    public void Refuses_a_deduction_or_a_canada_employment_amount_above_the_employment_income()
    {
        Should.Throw<DomainException>(() => new FederalIncomeTax(Dollars(1000m), Dollars(1000.01m), Money.Zero, Dollars(15000m), false, Money.Zero, Money.Zero, Money.Zero, Money.Zero))
            .Message.ShouldContain("deduction");
        Should.Throw<DomainException>(() => new FederalIncomeTax(Dollars(1000m), Money.Zero, Money.Zero, Dollars(15000m), false, Money.Zero, Money.Zero, Dollars(1000.01m), Money.Zero))
            .Message.ShouldContain("Canada employment amount");
    }

    private static FederalIncomeTax Build(Money?[] amounts) =>
        new(amounts[0]!, amounts[1]!, amounts[2]!, amounts[3]!, false, amounts[4]!, amounts[5]!, amounts[6]!, amounts[7]!);
}
