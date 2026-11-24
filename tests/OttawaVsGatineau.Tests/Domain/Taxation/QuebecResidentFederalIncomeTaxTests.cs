using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecResidentFederalIncomeTaxTests
{
    private static readonly decimal[] SampleAmounts = [75000m, 865m, 9827m, 15000m, 3524.50m, 845m, 375m, 1500m, 2124.45m, 1155.38m];

    private static QuebecResidentFederalIncomeTax Sample(bool reduced = false) => Build([.. SampleAmounts.Select(amount => (Money?)Dollars(amount))], reduced);

    [Fact]
    public void Holds_its_amounts_and_computes_the_lines_that_follow_from_them()
    {
        var tax = Sample();

        tax.EmploymentIncome.ShouldBe(Dollars(75000m));
        tax.QppEnhancedDeduction.ShouldBe(Dollars(865m));
        tax.NetIncome.ShouldBe(Dollars(74135m));
        tax.TaxableIncome.ShouldBe(Dollars(74135m));
        tax.TaxOnTaxableIncome.ShouldBe(Dollars(9827m));
        tax.BasicPersonalAmount.ShouldBe(Dollars(15000m));
        tax.BasicPersonalAmountReduced.ShouldBeFalse();
        tax.QppBaseAmount.ShouldBe(Dollars(3524.50m));
        tax.EiPremiumAmount.ShouldBe(Dollars(845m));
        tax.QpipPremiumAmount.ShouldBe(Dollars(375m));
        tax.CanadaEmploymentAmount.ShouldBe(Dollars(1500m));
        tax.CreditAmounts.ShouldBe(Dollars(21244.50m));
        tax.NonRefundableCredits.ShouldBe(Dollars(2124.45m));
        tax.BasicTax.ShouldBe(Dollars(7702.55m));
        tax.NetTax.ShouldBe(Dollars(7702.55m));
        tax.QuebecAbatement.ShouldBe(Dollars(1155.38m));
        tax.TaxAfterAbatement.ShouldBe(Dollars(6547.17m));
        tax.ShouldBe(Sample());
    }

    [Fact]
    public void Traces_its_fifteen_lines_on_the_t1_of_a_resident_of_quebec_and_its_schedule_8()
    {
        Sample().Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("federal.employment-income", "t1", "10100", Dollars(75000m)),
            ("federal.qpp-enhanced-deduction", "t1-schedule-8", "partie 2b, ligne 47 (puis T1, 22215)", Dollars(865m)),
            ("federal.net-income", "t1", "23600", Dollars(74135m)),
            ("federal.taxable-income", "t1", "26000", Dollars(74135m)),
            ("federal.tax-on-taxable-income", "t1", "étape 5, partie A, ligne 77 (puis 40400)", Dollars(9827m)),
            ("federal.basic-personal-amount", "t1", "30000", Dollars(15000m)),
            ("federal.qpp-base-amount", "t1-schedule-8", "partie 2b, ligne 35 (puis T1, 30800)", Dollars(3524.50m)),
            ("federal.ei-premium-amount", "t1", "31200", Dollars(845m)),
            ("federal.qpip-premium-amount", "t1", "31205", Dollars(375m)),
            ("federal.canada-employment-amount", "t1", "31260", Dollars(1500m)),
            ("federal.credit-amounts", "t1", "33500", Dollars(21244.50m)),
            ("federal.non-refundable-credits", "t1", "33800 (puis 35000)", Dollars(2124.45m)),
            ("federal.basic-tax", "t1", "42900", Dollars(7702.55m)),
            ("federal.net-tax", "t1", "42000", Dollars(7702.55m)),
            ("federal.quebec-abatement", "t1", "44000", Dollars(1155.38m)),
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
    [InlineData(8)]
    [InlineData(9)]
    public void Refuses_a_missing_or_negative_amount(int index)
    {
        Money?[] amounts = [.. SampleAmounts.Select(amount => (Money?)Dollars(amount))];

        amounts[index] = null;
        Should.Throw<DomainException>(() => Build(amounts));
        amounts[index] = Dollars(-0.01m);
        Should.Throw<DomainException>(() => Build(amounts)).Message.ShouldContain("negative");
    }

    [Fact]
    public void Refuses_a_deduction_or_a_canada_employment_amount_above_the_employment_income_and_an_abatement_above_the_basic_tax()
    {
        Money?[] deduction = [Dollars(1000m), Dollars(1000.01m), Money.Zero, Dollars(15000m), Money.Zero, Money.Zero, Money.Zero, Dollars(1000m), Money.Zero, Money.Zero];
        Should.Throw<DomainException>(() => Build(deduction)).Message.ShouldContain("above the employment income");

        Money?[] employmentAmount = [Dollars(1000m), Money.Zero, Money.Zero, Dollars(15000m), Money.Zero, Money.Zero, Money.Zero, Dollars(1000.01m), Money.Zero, Money.Zero];
        Should.Throw<DomainException>(() => Build(employmentAmount)).Message.ShouldContain("above the employment income");

        Money?[] abatement = [.. SampleAmounts.Select(amount => (Money?)Dollars(amount))];
        abatement[9] = Dollars(7702.56m);
        Should.Throw<DomainException>(() => Build(abatement)).Message.ShouldContain("above the basic federal tax");
    }

    private static QuebecResidentFederalIncomeTax Build(Money?[] amounts, bool reduced = false) =>
        new(amounts[0]!, amounts[1]!, amounts[2]!, amounts[3]!, reduced, amounts[4]!, amounts[5]!, amounts[6]!, amounts[7]!, amounts[8]!, amounts[9]!);
}
