using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioIncomeTaxTests
{
    // The amounts of an income of 30 000 $ in 2026, where the low-income tax credit exceeds the tax it reduces.
    private static OntarioIncomeTax Sample(decimal taxReduction = 0m, decimal healthPremium = 300m, PensionPlan plan = PensionPlan.Cpp) => new(
        plan: plan,
        taxOnTaxableIncome: Dollars(1501.62m),
        basicPersonalAmount: Dollars(12989m),
        pensionBaseAmount: Dollars(1311.75m),
        eiPremiumAmount: Dollars(489m),
        nonRefundableCredits: Dollars(746.88m),
        surtax: Money.Zero,
        taxReduction: Dollars(taxReduction),
        lowIncomeTaxCreditMaximum: Dollars(875m),
        adjustedNetIncome: Dollars(29735m),
        lowIncomeTaxCreditReduction: Money.Zero,
        healthPremium: Dollars(healthPremium));

    [Fact]
    public void Holds_its_amounts_and_equals_another_with_the_same()
    {
        var tax = Sample();

        tax.TaxOnTaxableIncome.ShouldBe(Dollars(1501.62m));
        tax.BasicPersonalAmount.ShouldBe(Dollars(12989m));
        tax.Plan.ShouldBe(PensionPlan.Cpp);
        tax.PensionBaseAmount.ShouldBe(Dollars(1311.75m));
        tax.EiPremiumAmount.ShouldBe(Dollars(489m));
        tax.NonRefundableCredits.ShouldBe(Dollars(746.88m));
        tax.Surtax.ShouldBe(Money.Zero);
        tax.TaxReduction.ShouldBe(Money.Zero);
        tax.LowIncomeTaxCreditMaximum.ShouldBe(Dollars(875m));
        tax.AdjustedNetIncome.ShouldBe(Dollars(29735m));
        tax.LowIncomeTaxCreditReduction.ShouldBe(Money.Zero);
        tax.HealthPremium.ShouldBe(Dollars(300m));
        tax.ShouldBe(Sample());
        tax.ShouldNotBe(Sample(healthPremium: 0m));
        tax.ShouldNotBe(Sample(plan: PensionPlan.Qpp));
    }

    [Fact]
    public void Computes_each_line_after_the_credits_down_to_the_ontario_tax()
    {
        var tax = Sample();

        tax.CreditAmounts.ShouldBe(Dollars(14789.75m));
        tax.BasicTax.ShouldBe(Dollars(754.74m));
        tax.TaxBeforeReduction.ShouldBe(Dollars(754.74m));
        tax.TaxAfterReduction.ShouldBe(Dollars(754.74m));
        tax.LowIncomeTaxCredit.ShouldBe(Dollars(875m));
        tax.TaxAfterLowIncomeTaxCredit.ShouldBe(Money.Zero);
        tax.LowIncomeTaxCreditUsed.ShouldBe(Dollars(754.74m));
        tax.Tax.ShouldBe(Dollars(300m));
    }

    [Fact]
    public void Subtracts_the_tax_reduction_before_the_low_income_tax_credit()
    {
        var tax = Sample(taxReduction: 100m);

        tax.TaxAfterReduction.ShouldBe(Dollars(654.74m));
        tax.LowIncomeTaxCreditUsed.ShouldBe(Dollars(654.74m));
        tax.Tax.ShouldBe(Dollars(300m));
    }

    [Fact]
    public void Never_gives_a_negative_basic_tax_nor_a_negative_credit()
    {
        var tax = new OntarioIncomeTax(PensionPlan.Cpp, Dollars(100m), Dollars(12989m), Money.Zero, Money.Zero, Dollars(655.94m), Money.Zero, Money.Zero,
            Dollars(100m), Dollars(40000m), Dollars(375m), Money.Zero);

        tax.BasicTax.ShouldBe(Money.Zero);
        tax.LowIncomeTaxCredit.ShouldBe(Money.Zero);
        tax.LowIncomeTaxCreditUsed.ShouldBe(Money.Zero);
        tax.Tax.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => new OntarioIncomeTax(PensionPlan.Cpp, Dollars(-1m), Dollars(12989m), Money.Zero, Money.Zero, Money.Zero, Money.Zero,
            Money.Zero, Money.Zero, Money.Zero, Money.Zero, Money.Zero)).Message.ShouldContain("tax on the taxable income");
        Should.Throw<DomainException>(() => new OntarioIncomeTax(PensionPlan.Cpp, Dollars(100m), Dollars(12989m), Money.Zero, Money.Zero, Money.Zero, Money.Zero,
            Money.Zero, Money.Zero, Money.Zero, Money.Zero, null!)).Message.ShouldContain("health premium");
    }

    [Fact]
    public void Refuses_a_pension_plan_that_is_not_one()
    {
        Should.Throw<DomainException>(() => Sample(plan: (PensionPlan)3)).Message.ShouldContain("not a plan");
    }

    [Fact]
    public void Traces_the_base_contributions_to_the_qpp_under_their_own_line()
    {
        var step = Sample(plan: PensionPlan.Qpp).Trace.Steps[2];

        (step.LineId, step.Label, step.Form, step.FormLine, step.Amount)
            .ShouldBe(("ontario.qpp-base-amount", "Cotisations de base au RRQ", "on428", "58240 (ligne 19)", Dollars(1311.75m)));
    }

    [Fact]
    public void Refuses_a_tax_reduction_above_the_tax_before_it()
    {
        Should.Throw<DomainException>(() => Sample(taxReduction: 754.75m)).Message.ShouldContain("tax reduction");
    }

    [Fact]
    public void Traces_its_eighteen_lines_on_the_on428_and_its_schedule_on428_a()
    {
        Sample().Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("ontario.tax-on-taxable-income", "on428", "partie A, ligne 8 (puis 51)", Dollars(1501.62m)),
            ("ontario.basic-personal-amount", "on428", "58040 (ligne 9)", Dollars(12989m)),
            ("ontario.cpp-base-amount", "on428", "58240 (ligne 19)", Dollars(1311.75m)),
            ("ontario.ei-premium-amount", "on428", "58300 (ligne 21)", Dollars(489m)),
            ("ontario.credit-amounts", "on428", "58800 (ligne 44)", Dollars(14789.75m)),
            ("ontario.non-refundable-credits", "on428", "58840 (ligne 46), puis 61500 (ligne 50)", Dollars(746.88m)),
            ("ontario.basic-tax", "on428", "partie C, ligne 53 (puis 61, 62 et 65)", Dollars(754.74m)),
            ("ontario.surtax", "on428", "partie C, lignes 66 à 68", Money.Zero),
            ("ontario.tax-before-reduction", "on428", "partie C, ligne 69 (puis 71 et 73)", Dollars(754.74m)),
            ("ontario.tax-reduction", "on428", "partie C, lignes 74 à 80", Money.Zero),
            ("ontario.tax-after-reduction", "on428", "partie C, ligne 81 (puis 83 et 84)", Dollars(754.74m)),
            ("ontario.lift.maximum", "on428-a", "ligne 5 (puis 14)", Dollars(875m)),
            ("ontario.lift.adjusted-net-income", "on428-a", "ligne 13 (puis 15)", Dollars(29735m)),
            ("ontario.lift.reduction", "on428-a", "partie A, ligne 19", Money.Zero),
            ("ontario.lift.credit", "on428-a", "partie A, ligne 20 (puis ON428, 62140, ligne 85)", Dollars(875m)),
            ("ontario.tax-after-lift", "on428", "partie C, ligne 86 (puis 88)", Money.Zero),
            ("ontario.health-premium", "on428", "partie C, ligne 89 et sa grille", Dollars(300m)),
            ("ontario.tax", "on428", "partie C, ligne 90 (puis T1, 42800)", Dollars(300m)),
        ]);
    }
}
