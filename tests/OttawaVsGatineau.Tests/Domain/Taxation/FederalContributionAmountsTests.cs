using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class FederalContributionAmountsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Plan.ShouldBe(ValidPlan);
        value.EnhancedDeduction.ShouldBe(ValidEnhancedDeduction);
        value.BaseAmount.ShouldBe(ValidBaseAmount);
        value.EiPremium.ShouldBe(ValidEiPremium);
        value.ParentalInsurance.ShouldBe(ValidParentalInsurance);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Computes_the_credit_amounts_of_the_contributions_and_their_steps_in_the_order_of_the_t1()
    {
        var value = Valid();

        value.ParentalInsuranceAmount.ShouldBe(Dollars(365.50m));
        value.CreditAmounts.ShouldBe(Dollars(3519.45m + 895.70m + 365.50m));
        value.CreditSteps.ShouldBe([ValidBaseAmount, ValidEiPremium, ValidParentalInsurance!]);

        var outsideQuebec = CppAmounts(1127m, 3519.45m, 1123.07m);
        outsideQuebec.ParentalInsuranceAmount.ShouldBe(Money.Zero);
        outsideQuebec.CreditAmounts.ShouldBe(Dollars(3519.45m + 1123.07m));
        outsideQuebec.CreditSteps.Select(step => step.LineId).ShouldBe(["federal.cpp-base-amount", "federal.ei-premium-amount"]);
    }

    [Fact]
    public void Names_the_steps_of_each_plan_under_the_line_identifiers_and_labels_of_the_reference_cases()
    {
        var cpp = FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Cpp, "rc381-page-9", "partie 3b, ligne 93 (puis T1, 22215)", Dollars(1127m));
        var qpp = FederalContributionAmounts.BaseAmountStep(PensionPlan.Qpp, "rc381-page-8", "partie 3b, ligne 81 (puis T1, 30800)", Dollars(3768.30m));

        (cpp.LineId, cpp.Label, cpp.Form, cpp.FormLine, cpp.Amount)
            .ShouldBe(("federal.cpp-enhanced-deduction", "Déduction pour les cotisations bonifiées au RPC", "rc381-page-9", "partie 3b, ligne 93 (puis T1, 22215)", Dollars(1127m)));
        (qpp.LineId, qpp.Label).ShouldBe(("federal.qpp-base-amount", "Cotisations de base au RRQ pour les revenus d'emploi"));
        FederalContributionAmounts.QpipOutsideQuebecStep("t1-schedule-10", "partie B, ligne 17 (puis T1, 31210)", Dollars(365.50m)).Label
            .ShouldBe("Cotisations au RPAP à payer sur le revenu d'emploi");
    }

    [Fact]
    public void Refuses_a_plan_that_is_not_one()
    {
        Should.Throw<DomainException>(() => Create((PensionPlan)3, ValidEnhancedDeduction, ValidBaseAmount, ValidEiPremium, ValidParentalInsurance))
            .Message.ShouldContain("is not a plan");
    }

    [Fact]
    public void Refuses_missing_steps_and_steps_of_another_plan_or_another_line()
    {
        Should.Throw<DomainException>(() => Create(ValidPlan, null!, ValidBaseAmount, ValidEiPremium, null)).Message.ShouldContain("federal.qpp-enhanced-deduction");
        Should.Throw<DomainException>(() => Create(ValidPlan, ValidEnhancedDeduction, null!, ValidEiPremium, null)).Message.ShouldContain("federal.qpp-base-amount");
        Should.Throw<DomainException>(() => Create(ValidPlan, ValidEnhancedDeduction, ValidBaseAmount, null!, null)).Message.ShouldContain("federal.ei-premium-amount");
        var cppDeduction = FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Cpp, "t1", "22215", Dollars(1127m));
        Should.Throw<DomainException>(() => Create(ValidPlan, cppDeduction, ValidBaseAmount, ValidEiPremium, null)).Message.ShouldContain("federal.cpp-enhanced-deduction");
        Should.Throw<DomainException>(() => Create(ValidPlan, ValidEnhancedDeduction, ValidBaseAmount, ValidEiPremium, ValidEiPremium))
            .Message.ShouldContain("premium of the QPIP");
    }

    [Fact]
    public void Refuses_a_negative_amount()
    {
        var negative = FederalContributionAmounts.EiPremiumStep("t1", "31200", Dollars(-0.01m));

        Should.Throw<DomainException>(() => Create(ValidPlan, ValidEnhancedDeduction, ValidBaseAmount, negative, ValidParentalInsurance))
            .Message.ShouldContain("negative");
    }

    // A valid FederalContributionAmounts, built anew at each call from the valid value of each field below.
    private static FederalContributionAmounts Valid() => Create(ValidPlan, ValidEnhancedDeduction, ValidBaseAmount, ValidEiPremium, ValidParentalInsurance);

    private static FederalContributionAmounts Create(PensionPlan plan, ComputationStep enhancedDeduction, ComputationStep baseAmount, ComputationStep eiPremium, ComputationStep? parentalInsurance) =>
        new(plan, enhancedDeduction, baseAmount, eiPremium, parentalInsurance);

    // The amounts of the employee in Quebec of 85 000 $ in 2026, on schedule 8 of Quebec.
    private static PensionPlan ValidPlan => PensionPlan.Qpp;
    private static ComputationStep ValidEnhancedDeduction =>
        FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Qpp, "t1-schedule-8", "partie 2b, ligne 47 (puis T1, 22215)", Dollars(1127m));
    private static ComputationStep ValidBaseAmount =>
        FederalContributionAmounts.BaseAmountStep(PensionPlan.Qpp, "t1-schedule-8", "partie 2b, ligne 35 (puis T1, 30800)", Dollars(3519.45m));
    private static ComputationStep ValidEiPremium => FederalContributionAmounts.EiPremiumStep("t1", "31200", Dollars(895.70m));
    private static ComputationStep? ValidParentalInsurance => FederalContributionAmounts.QpipPremiumStep("t1", "31205", Dollars(365.50m));
}
