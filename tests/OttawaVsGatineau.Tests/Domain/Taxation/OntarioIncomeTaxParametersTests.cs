using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioIncomeTaxParametersTests
{
    [Fact]
    public void Holds_its_parameters_and_equals_another_with_the_same()
    {
        var parameters = OntarioIncomeTax();

        parameters.Year.ShouldBe(2026);
        parameters.Brackets.ShouldBe(OntarioBrackets());
        parameters.NonRefundableCreditRate.ShouldBe(new Rate(0.05m));
        parameters.BasicPersonalAmount.ShouldBe(Dollars(12000m));
        parameters.Surtax.ShouldBe(Surtax());
        parameters.HealthPremium.ShouldBe(HealthPremium());
        parameters.TaxReduction.ShouldBe(TaxReduction());
        parameters.LowIncomeTaxCredit.ShouldBe(LowIncomeTaxCredit());
        parameters.ShouldBe(OntarioIncomeTax());
        parameters.ShouldNotBe(new OntarioIncomeTaxParameters(2026, OntarioBrackets(), new Rate(0.05m), Dollars(12001m), Surtax(), HealthPremium(), TaxReduction(), LowIncomeTaxCredit()));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2100)]
    public void Refuses_a_year_outside_the_century(int year)
    {
        Should.Throw<DomainException>(() =>
            new OntarioIncomeTaxParameters(year, OntarioBrackets(), new Rate(0.05m), Dollars(12000m), Surtax(), HealthPremium(), TaxReduction(), LowIncomeTaxCredit()));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_basic_personal_amount()
    {
        Should.Throw<DomainException>(() =>
            new OntarioIncomeTaxParameters(2026, OntarioBrackets(), new Rate(0.05m), Dollars(-1m), Surtax(), HealthPremium(), TaxReduction(), LowIncomeTaxCredit()));
        Should.Throw<DomainException>(() =>
            new OntarioIncomeTaxParameters(2026, OntarioBrackets(), new Rate(0.05m), null!, Surtax(), HealthPremium(), TaxReduction(), LowIncomeTaxCredit()));
    }

    [Fact]
    public void Refuses_each_missing_parameter()
    {
        Should.Throw<DomainException>(() => new OntarioIncomeTaxParameters(2026, null!, new Rate(0.05m), Dollars(12000m), Surtax(), HealthPremium(), TaxReduction(), LowIncomeTaxCredit()));
        Should.Throw<DomainException>(() => new OntarioIncomeTaxParameters(2026, OntarioBrackets(), null!, Dollars(12000m), Surtax(), HealthPremium(), TaxReduction(), LowIncomeTaxCredit()));
        Should.Throw<DomainException>(() => new OntarioIncomeTaxParameters(2026, OntarioBrackets(), new Rate(0.05m), Dollars(12000m), null!, HealthPremium(), TaxReduction(), LowIncomeTaxCredit()));
        Should.Throw<DomainException>(() => new OntarioIncomeTaxParameters(2026, OntarioBrackets(), new Rate(0.05m), Dollars(12000m), Surtax(), null!, TaxReduction(), LowIncomeTaxCredit()));
        Should.Throw<DomainException>(() => new OntarioIncomeTaxParameters(2026, OntarioBrackets(), new Rate(0.05m), Dollars(12000m), Surtax(), HealthPremium(), null!, LowIncomeTaxCredit()));
        Should.Throw<DomainException>(() => new OntarioIncomeTaxParameters(2026, OntarioBrackets(), new Rate(0.05m), Dollars(12000m), Surtax(), HealthPremium(), TaxReduction(), null!));
    }

    [Fact]
    public void Computes_the_tax_on_the_federal_taxable_income_with_the_health_premium_and_no_credit_left()
    {
        // Net income 59 500 $: 2 500 $ + 9 500 $ x 0,10 = 3 450 $, less (12 000 $ + 2 800 $ + 900 $) x 0,05 = 785 $; the credit is
        // reduced to zero; the premium of the tier above 48 000 $ reaches its maximum.
        var tax = OntarioIncomeTax().TaxOn(Federal(60000m, 500m, 2800m, 900m));

        tax.TaxOnTaxableIncome.ShouldBe(Dollars(3450m));
        tax.NonRefundableCredits.ShouldBe(Dollars(785m));
        tax.BasicTax.ShouldBe(Dollars(2665m));
        tax.Surtax.ShouldBe(Money.Zero);
        tax.TaxReduction.ShouldBe(Money.Zero);
        tax.LowIncomeTaxCreditMaximum.ShouldBe(Dollars(800m));
        tax.AdjustedNetIncome.ShouldBe(Dollars(59500m));
        tax.LowIncomeTaxCreditReduction.ShouldBe(Dollars(1475m));
        tax.LowIncomeTaxCredit.ShouldBe(Money.Zero);
        tax.HealthPremium.ShouldBe(Dollars(600m));
        tax.Tax.ShouldBe(Dollars(3265m));
    }

    [Fact]
    public void Adds_the_amount_for_an_eligible_dependant_to_the_credits_and_the_part_for_the_children_to_the_tax_reduction()
    {
        // The same net income of 59 500 $ with an amount for an eligible dependant of 11 000 $ (line 58160): credits 785 $ + 550 $ =
        // 1 335 $, basic tax 2 115 $; the reduction of a parent of two children, (300 $ + 1 000 $) × 2 = 2 600 $, less the tax: 485 $.
        var tax = OntarioIncomeTax().TaxOn(Federal(60000m, 500m, 2800m, 900m), new OntarioClaims(null, null, Dollars(11000m), Dollars(1000m)));

        tax.NonRefundableCredits.ShouldBe(Dollars(1335m));
        tax.BasicTax.ShouldBe(Dollars(2115m));
        tax.TaxReduction.ShouldBe(Dollars(485m));
        tax.EligibleDependantAmount.ShouldBe(Dollars(11000m));
        tax.Trace.Step(OttawaVsGatineau.Domain.Taxation.OntarioIncomeTax.EligibleDependantAmountLine).Amount.ShouldBe(Dollars(11000m));
    }

    [Fact]
    public void Gives_a_person_alone_the_same_tax_whatever_the_overload()
    {
        var federal = Federal(60000m, 500m, 2800m, 900m);

        OntarioIncomeTax().TaxOn(federal, OntarioClaims.Alone).ShouldBe(OntarioIncomeTax().TaxOn(federal));
        OntarioIncomeTax().TaxOn(federal, OntarioClaims.Alone).Trace.FindStep(OttawaVsGatineau.Domain.Taxation.OntarioIncomeTax.EligibleDependantAmountLine).ShouldBeNull();
    }

    [Fact]
    public void Refuses_missing_claims_and_claims_of_a_couple_on_the_federal_tax_of_a_person_without_spouse()
    {
        Should.Throw<DomainException>(() => OntarioIncomeTax().TaxOn(Federal(60000m, 500m, 2800m, 900m), (OntarioClaims)null!)).Message.ShouldContain("Alone");
        Should.Throw<DomainException>(() => OntarioIncomeTax().TaxOn(Federal(60000m, 500m, 2800m, 900m), new OntarioClaims(Money.Zero, Dollars(60000m), null, null)))
            .Message.ShouldContain("adult of a couple");
    }

    [Fact]
    public void Computes_the_surtax_on_the_basic_tax()
    {
        // Net income 149 000 $: 12 400 $ less 805 $ = 11 595 $; (11 595 $ - 5 000 $) x 0,20 + (11 595 $ - 7 000 $) x 0,36 = 2 973,20 $.
        var tax = OntarioIncomeTax().TaxOn(Federal(150000m, 1000m, 3000m, 1100m));

        tax.BasicTax.ShouldBe(Dollars(11595m));
        tax.Surtax.ShouldBe(Dollars(2973.20m));
        tax.TaxBeforeReduction.ShouldBe(Dollars(14568.20m));
        tax.Tax.ShouldBe(Dollars(15168.20m));
    }

    [Fact]
    public void Reduces_a_small_tax_to_zero_and_limits_the_credit_to_the_employment_income()
    {
        // Net income 15 000 $: 750 $ less 637 $ = 113 $, all reduced; the credit is 5 % of 15 000 $, 750 $; no health premium.
        var tax = OntarioIncomeTax().TaxOn(Federal(15000m, 0m, 500m, 240m));

        tax.BasicTax.ShouldBe(Dollars(113m));
        tax.TaxReduction.ShouldBe(Dollars(113m));
        tax.TaxAfterReduction.ShouldBe(Money.Zero);
        tax.LowIncomeTaxCreditMaximum.ShouldBe(Dollars(750m));
        tax.LowIncomeTaxCredit.ShouldBe(Dollars(750m));
        tax.HealthPremium.ShouldBe(Money.Zero);
        tax.Tax.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Subtracts_a_credit_partly_reduced_by_the_adjusted_net_income()
    {
        // Net income 32 000 $: 1 600 $ less 700 $ = 900 $; the credit, 800 $ less (32 000 $ - 30 000 $) x 0,05 = 700 $, leaves 200 $.
        var tax = OntarioIncomeTax().TaxOn(Federal(32000m, 0m, 1500m, 500m));

        tax.BasicTax.ShouldBe(Dollars(900m));
        tax.LowIncomeTaxCreditReduction.ShouldBe(Dollars(100m));
        tax.LowIncomeTaxCredit.ShouldBe(Dollars(700m));
        tax.TaxAfterLowIncomeTaxCredit.ShouldBe(Dollars(200m));
        tax.HealthPremium.ShouldBe(Dollars(300m));
        tax.Tax.ShouldBe(Dollars(500m));
    }

    [Fact]
    public void Refuses_a_missing_federal_income_tax_and_that_of_a_resident_of_quebec()
    {
        Should.Throw<DomainException>(() => OntarioIncomeTax().TaxOn(null!));
        var quebecResident = new FederalIncomeTax(
            Province.Quebec, Dollars(1000m), QppAmounts(0m, 0m, 0m, 0m), Money.Zero, Dollars(15000m), false, Dollars(1000m), Money.Zero);
        Should.Throw<DomainException>(() => OntarioIncomeTax().TaxOn(quebecResident)).Message.ShouldContain("resident of Ontario");
    }

    [Fact]
    public void Credits_the_base_contributions_to_the_qpp_of_the_reverse_case_like_those_to_the_cpp()
    {
        var federal = new FederalIncomeTax(
            Province.Ontario,
            Dollars(75000m),
            OntarioCommuterPayroll().ContributionsOn(Dollars(75000m)).FederalAmounts,
            Money.Zero,
            Dollars(15000m),
            false,
            Dollars(1500m),
            Money.Zero);
        var tax = OntarioIncomeTax().TaxOn(federal);

        tax.Plan.ShouldBe(PensionPlan.Qpp);
        tax.PensionBaseAmount.ShouldBe(Dollars(3524.50m));
        tax.EiPremiumAmount.ShouldBe(Dollars(1040m));
        tax.CreditAmounts.ShouldBe(Dollars(12000m + 3524.50m + 1040m));
        tax.Trace.Steps.ShouldContain(step => step.LineId == "ontario.qpp-base-amount");
    }

    // A federal income tax whose only amounts that the Ontario tax reads are these: the employment income, the deduction that gives
    // the net and taxable income, the base CPP contributions and the EI premium.
    private static FederalIncomeTax Federal(decimal employmentIncome, decimal cppEnhancedDeduction, decimal cppBaseAmount, decimal eiPremium) => new(
        Province.Ontario,
        Dollars(employmentIncome),
        CppAmounts(cppEnhancedDeduction, cppBaseAmount, eiPremium),
        Money.Zero,
        Dollars(15000m),
        false,
        Money.Min(Dollars(1500m), Dollars(employmentIncome)),
        Money.Zero);
}
