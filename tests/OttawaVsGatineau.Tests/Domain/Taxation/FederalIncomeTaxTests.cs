using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalIncomeTaxTests
{
    private static FederalIncomeTax Sample(bool reduced = false, Province residence = Province.Ontario, FederalContributionAmounts? contributions = null) => new(
        residence: residence,
        employmentIncome: Dollars(85000m),
        contributions: contributions ?? CppAmounts(1127m, 3519.45m, 1123.07m),
        taxOnTaxableIncome: Dollars(13389.97m),
        basicPersonalAmount: Dollars(16452m),
        basicPersonalAmountReduced: reduced,
        canadaEmploymentAmount: Dollars(1501m),
        nonRefundableCredits: Dollars(3163.37m));

    [Fact]
    public void Holds_its_amounts_and_equals_another_with_the_same()
    {
        var tax = Sample();

        tax.Residence.ShouldBe(Province.Ontario);
        tax.EmploymentIncome.ShouldBe(Dollars(85000m));
        tax.Contributions.ShouldBe(CppAmounts(1127m, 3519.45m, 1123.07m));
        tax.EnhancedDeduction.ShouldBe(Dollars(1127m));
        tax.TaxOnTaxableIncome.ShouldBe(Dollars(13389.97m));
        tax.BasicPersonalAmount.ShouldBe(Dollars(16452m));
        tax.BasicPersonalAmountReduced.ShouldBeFalse();
        tax.PensionBaseAmount.ShouldBe(Dollars(3519.45m));
        tax.EiPremiumAmount.ShouldBe(Dollars(1123.07m));
        tax.ParentalInsuranceAmount.ShouldBe(Money.Zero);
        tax.CanadaEmploymentAmount.ShouldBe(Dollars(1501m));
        tax.NonRefundableCredits.ShouldBe(Dollars(3163.37m));
        tax.ShouldBe(Sample());
        tax.ShouldNotBe(Sample(reduced: true));
        tax.ShouldNotBe(Sample(residence: Province.Quebec));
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
    public void Counts_the_qpip_premium_of_a_resident_of_quebec_in_the_credit_amounts()
    {
        var tax = Sample(residence: Province.Quebec, contributions: QppAmounts(1127m, 3768.30m, 895.70m, 365.50m));

        tax.ParentalInsuranceAmount.ShouldBe(Dollars(365.50m));
        tax.CreditAmounts.ShouldBe(Dollars(16452m + 3768.30m + 895.70m + 365.50m + 1501m));
    }

    [Fact]
    public void Never_gives_a_negative_tax()
    {
        var tax = new FederalIncomeTax(
            Province.Ontario, Dollars(1000m), CppAmounts(0m, 0m, 16m), Dollars(100m), Dollars(15000m), false, Dollars(1000m), Dollars(1601.60m));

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
    public void Traces_the_amounts_of_the_contributions_on_the_forms_they_follow_and_part_a_of_a_resident_of_quebec_at_line_77()
    {
        var steps = Sample(residence: Province.Quebec, contributions: QppAmounts(1127m, 3768.30m, 895.70m, 365.50m)).Trace.Steps;

        steps.Select(step => step.LineId).ShouldBe(
        [
            "federal.employment-income", "federal.qpp-enhanced-deduction", "federal.net-income", "federal.taxable-income",
            "federal.tax-on-taxable-income", "federal.basic-personal-amount", "federal.qpp-base-amount", "federal.ei-premium-amount",
            "federal.qpip-premium-amount", "federal.canada-employment-amount", "federal.credit-amounts", "federal.non-refundable-credits",
            "federal.basic-tax", "federal.net-tax",
        ]);
        steps[1].Form.ShouldBe("t1-schedule-8");
        steps[4].FormLine.ShouldBe("étape 5, partie A, ligne 77 (puis 40400)");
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
    public void Refuses_a_missing_or_negative_amount(int index)
    {
        Money?[] amounts = [Dollars(85000m), Dollars(13389.97m), Dollars(16452m), Dollars(1501m), Dollars(3163.37m)];

        amounts[index] = null;
        Should.Throw<DomainException>(() => Build(amounts));
        amounts[index] = Dollars(-0.01m);
        Should.Throw<DomainException>(() => Build(amounts)).Message.ShouldContain("negative");
    }

    [Fact]
    public void Refuses_missing_contributions_and_a_province_of_residence_that_is_not_one()
    {
        Should.Throw<DomainException>(() => new FederalIncomeTax(Province.Ontario, Dollars(1000m), null!, Money.Zero, Dollars(15000m), false, Money.Zero, Money.Zero))
            .Message.ShouldContain("payroll contributions");
        Should.Throw<DomainException>(() => new FederalIncomeTax((Province)3, Dollars(1000m), CppAmounts(0m, 0m, 0m), Money.Zero, Dollars(15000m), false, Money.Zero, Money.Zero))
            .Message.ShouldContain("not a province");
    }

    [Fact]
    public void Refuses_a_deduction_or_a_canada_employment_amount_above_the_employment_income()
    {
        Should.Throw<DomainException>(() => new FederalIncomeTax(Province.Ontario, Dollars(1000m), CppAmounts(1000.01m, 0m, 0m), Money.Zero, Dollars(15000m), false, Money.Zero, Money.Zero))
            .Message.ShouldContain("deduction");
        Should.Throw<DomainException>(() => new FederalIncomeTax(Province.Ontario, Dollars(1000m), CppAmounts(0m, 0m, 0m), Money.Zero, Dollars(15000m), false, Dollars(1000.01m), Money.Zero))
            .Message.ShouldContain("Canada employment amount");
    }

    private static FederalIncomeTax Build(Money?[] amounts) =>
        new(Province.Ontario, amounts[0]!, CppAmounts(1127m, 3519.45m, 1123.07m), amounts[1]!, amounts[2]!, false, amounts[3]!, amounts[4]!);
}
