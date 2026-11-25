using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecIncomeTaxParametersTests
{
    [Fact]
    public void Holds_its_year_its_brackets_its_credit_rate_and_its_amounts()
    {
        var parameters = QuebecIncomeTax();

        parameters.Year.ShouldBe(2026);
        parameters.Brackets.ShouldBe(QuebecBrackets());
        parameters.NonRefundableCreditRate.ShouldBe(new Rate(0.15m));
        parameters.BasicPersonalAmount.ShouldBe(Dollars(18000m));
        parameters.WorkerDeduction.ShouldBe(WorkerDeduction());
        parameters.LivingAloneAmount.ShouldBe(LivingAloneAmount());
        parameters.ShouldBe(QuebecIncomeTax());
        parameters.ShouldNotBe(new QuebecIncomeTaxParameters(2027, QuebecBrackets(), new Rate(0.15m), Dollars(18000m), WorkerDeduction(), LivingAloneAmount()));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_years_of_the_data(int year)
    {
        Should.Throw<DomainException>(() => new QuebecIncomeTaxParameters(year, QuebecBrackets(), new Rate(0.15m), Dollars(18000m), WorkerDeduction(), LivingAloneAmount()))
            .Message.ShouldContain("between 2000 and 2099");
    }

    [Fact]
    public void Refuses_a_missing_value_and_a_negative_basic_personal_amount()
    {
        Should.Throw<DomainException>(() => new QuebecIncomeTaxParameters(2026, null!, new Rate(0.15m), Dollars(18000m), WorkerDeduction(), LivingAloneAmount()))
            .Message.ShouldContain("brackets");
        Should.Throw<DomainException>(() => new QuebecIncomeTaxParameters(2026, QuebecBrackets(), null!, Dollars(18000m), WorkerDeduction(), LivingAloneAmount()))
            .Message.ShouldContain("non-refundable credits");
        Should.Throw<DomainException>(() => new QuebecIncomeTaxParameters(2026, QuebecBrackets(), new Rate(0.15m), null!, WorkerDeduction(), LivingAloneAmount()))
            .Message.ShouldContain("basic personal amount");
        Should.Throw<DomainException>(() => new QuebecIncomeTaxParameters(2026, QuebecBrackets(), new Rate(0.15m), Dollars(-1m), WorkerDeduction(), LivingAloneAmount()))
            .Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => new QuebecIncomeTaxParameters(2026, QuebecBrackets(), new Rate(0.15m), Dollars(18000m), null!, LivingAloneAmount()))
            .Message.ShouldContain("deduction for workers");
        Should.Throw<DomainException>(() => new QuebecIncomeTaxParameters(2026, QuebecBrackets(), new Rate(0.15m), Dollars(18000m), WorkerDeduction(), null!))
            .Message.ShouldContain("living alone");
    }

    [Fact]
    public void Computes_the_quebec_income_tax_on_the_employment_income_and_its_contributions()
    {
        // 75 000 $: deduction for workers 1 000 $ (the maximum), QPP 665 $ + 200 $ = 865 $; net income 73 135 $; tax
        // 7 500 $ + 23 135 $ × 0,20 = 12 127 $; reduction 33 135 $ × 0,20 = 6 627 $, no amount for a person living alone;
        // credits 18 000 $ × 0,15 = 2 700 $.
        var tax = TaxOn(75000m);

        tax.ShouldBe(new QuebecIncomeTax(
            Dollars(75000m), Dollars(1000m), QppDeduction(865m), Dollars(12127m), Dollars(18000m), Dollars(6627m), Money.Zero, Dollars(2700m)));
        tax.NetIncome.ShouldBe(Dollars(73135m));
        tax.TaxAfterCredits.ShouldBe(Dollars(9427m));
        tax.Tax.ShouldBe(Dollars(9427m));
    }

    [Theory]
    [InlineData(30000, 1000, 265, 28735, 4310.25, 0, 2000, 3000, 1310.25)]
    [InlineData(45000, 1000, 415, 43585, 6537.75, 717, 1283, 2892.45, 3645.30)]
    [InlineData(10000, 500, 65, 9435, 1415.25, 0, 2000, 3000, 0)]
    public void Gives_the_amount_for_a_person_living_alone_reduced_on_the_net_income_and_never_a_negative_tax(
        decimal income, decimal worker, decimal qpp, decimal net, decimal taxOn, decimal reduction, decimal livingAlone, decimal credits, decimal after)
    {
        var tax = TaxOn(income);

        tax.WorkerDeduction.ShouldBe(Dollars(worker));
        tax.PensionDeduction.ShouldBe(Dollars(qpp));
        tax.NetIncome.ShouldBe(Dollars(net));
        tax.TaxOnTaxableIncome.ShouldBe(Dollars(taxOn));
        tax.LivingAloneReduction.ShouldBe(Dollars(reduction));
        tax.LivingAloneAmount.ShouldBe(Dollars(livingAlone));
        tax.NonRefundableCredits.ShouldBe(Dollars(credits));
        tax.TaxAfterCredits.ShouldBe(Dollars(after));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_income_and_missing_contributions()
    {
        Should.Throw<DomainException>(() => QuebecIncomeTax().TaxOn(null!, Contributions(1000m)));
        Should.Throw<DomainException>(() => QuebecIncomeTax().TaxOn(Dollars(-1m), Contributions(1000m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => QuebecIncomeTax().TaxOn(Dollars(1000m), (QuebecPayrollContributions)null!)).Message.ShouldContain("payroll contributions");
        Should.Throw<DomainException>(() => QuebecIncomeTax().TaxOn(Dollars(1000m), (QuebecContributionAmounts)null!)).Message.ShouldContain("payroll contributions");
    }

    [Fact]
    public void Refuses_contributions_whose_deductions_are_above_the_employment_income()
    {
        Should.Throw<DomainException>(() => QuebecIncomeTax().TaxOn(Dollars(100m), Contributions(75000m)))
            .Message.ShouldContain("above the employment income");
    }

    private static QuebecPayrollContributions Contributions(decimal income) => QuebecPayroll().ContributionsOn(Dollars(income));

    private static QuebecIncomeTax TaxOn(decimal income) => QuebecIncomeTax().TaxOn(Dollars(income), Contributions(income));
}
