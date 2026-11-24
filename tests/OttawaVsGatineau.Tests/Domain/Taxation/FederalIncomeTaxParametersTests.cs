using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalIncomeTaxParametersTests
{
    [Fact]
    public void Holds_its_year_its_brackets_its_credit_rate_and_its_amounts()
    {
        var parameters = FederalIncomeTax();

        parameters.Year.ShouldBe(2026);
        parameters.Brackets.ShouldBe(Brackets());
        parameters.NonRefundableCreditRate.ShouldBe(new Rate(0.10m));
        parameters.BasicPersonalAmount.ShouldBe(BasicPersonalAmount());
        parameters.CanadaEmploymentAmount.ShouldBe(Dollars(1500m));
        parameters.ShouldBe(FederalIncomeTax());
        parameters.ShouldNotBe(new FederalIncomeTaxParameters(2027, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m)));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_years_of_the_data(int year)
    {
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(year, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m)))
            .Message.ShouldContain("between 2000 and 2099");
    }

    [Fact]
    public void Refuses_a_missing_value()
    {
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, null!, new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m)))
            .Message.ShouldContain("brackets");
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), null!, BasicPersonalAmount(), Dollars(1500m)))
            .Message.ShouldContain("non-refundable credits");
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), new Rate(0.10m), null!, Dollars(1500m)))
            .Message.ShouldContain("basic personal amount");
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), new Rate(0.10m), BasicPersonalAmount(), null!))
            .Message.ShouldContain("Canada employment amount");
    }

    [Fact]
    public void Refuses_a_negative_canada_employment_amount()
    {
        Should.Throw<DomainException>(() => new FederalIncomeTaxParameters(2026, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(-1m)))
            .Message.ShouldContain("negative");
    }

    [Fact]
    public void Computes_the_federal_income_tax_on_the_employment_income_and_its_contributions()
    {
        // Contributions on 75 000 $: base 3 325 $, deduction 665 $ + 200 $ = 865 $, EI 1 040 $. Net income 74 135 $; tax
        // 5 000 $ + 24 135 $ × 0,20 = 9 827 $; credit amounts 15 000 $ + 3 325 $ + 1 040 $ + 1 500 $ = 20 865 $, credits 2 086,50 $.
        var tax = TaxOn(75000m);

        tax.ShouldBe(new FederalIncomeTax(
            Dollars(75000m), Dollars(865m), Dollars(9827m), Dollars(15000m), false, Dollars(3325m), Dollars(1040m), Dollars(1500m), Dollars(2086.50m)));
        tax.NetIncome.ShouldBe(Dollars(74135m));
        tax.BasicTax.ShouldBe(Dollars(7740.50m));
    }

    [Fact]
    public void Limits_the_canada_employment_amount_to_the_employment_income_and_never_gives_a_negative_tax()
    {
        // 1 000 $, under the CPP exemption: no CPP, EI 16 $, tax 100 $, credits (15 000 $ + 16 $ + 1 000 $) × 0,10 = 1 601,60 $.
        var tax = TaxOn(1000m);

        tax.CppEnhancedDeduction.ShouldBe(Money.Zero);
        tax.CanadaEmploymentAmount.ShouldBe(Dollars(1000m));
        tax.NonRefundableCredits.ShouldBe(Dollars(1601.60m));
        tax.BasicTax.ShouldBe(Money.Zero);
        tax.NetTax.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Reduces_the_basic_personal_amount_on_the_net_income()
    {
        // Net income of 300 000 $ − 1 065 $ = 298 935 $, above the end of the reduction: the minimum, 13 000 $.
        var tax = TaxOn(300000m);

        tax.NetIncome.ShouldBe(Dollars(298935m));
        tax.BasicPersonalAmount.ShouldBe(Dollars(13000m));
        tax.BasicPersonalAmountReduced.ShouldBeTrue();
        tax.TaxOnTaxableIncome.ShouldBe(Dollars(74680.50m));
        tax.BasicTax.ShouldBe(Dollars(72794m));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_income_and_missing_contributions()
    {
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(null!, Contributions(1000m)));
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(-1m), Contributions(1000m))).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(1000m), null!)).Message.ShouldContain("payroll contributions");
    }

    [Fact]
    public void Refuses_contributions_whose_deduction_is_above_the_employment_income()
    {
        Should.Throw<DomainException>(() => FederalIncomeTax().TaxOn(Dollars(100m), Contributions(75000m)))
            .Message.ShouldContain("above the employment income");
    }

    private static PayrollContributions Contributions(decimal income) =>
        new FederalPayrollParameters(2026, Cpp(), Ei()).ContributionsOn(Dollars(income));

    private static FederalIncomeTax TaxOn(decimal income) => FederalIncomeTax().TaxOn(Dollars(income), Contributions(income));
}
