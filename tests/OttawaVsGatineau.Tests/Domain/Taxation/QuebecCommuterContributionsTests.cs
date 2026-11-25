using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecCommuterContributionsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Cpp.ShouldBe(ValidCpp);
        value.Ei.ShouldBe(ValidEi);
        value.QuebecRatePremium.ShouldBe(ValidQuebecRatePremium);
        value.QpipPayable.ShouldBe(ValidQpipPayable);
        value.CppQuebecTaxTreatment.ShouldBe(ValidCppQuebecTaxTreatment);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Reconciles_ei_on_schedule_10_and_the_qpip_on_schedule_r_so_that_they_cost_what_they_cost_an_employee_in_quebec()
    {
        // 75 000 $: 1 040 $ of EI withheld, 845 $ at the rate in Quebec, 195 $ overpaid; the QPIP of 375 $ takes the whole overpayment,
        // none is refunded, and 375 $ − 195 $ = 180 $ remain at line 439.
        var value = Valid();

        value.Overpayment.ShouldBe(Dollars(195m));
        value.FederalEiAmount.ShouldBe(Dollars(845m));
        value.FederalQpipAmount.ShouldBe(Dollars(375m));
        value.NetOverpayment.ShouldBe(Money.Zero);
        value.OutsideQuebecQpipPremium.ShouldBe(Dollars(180m));
        value.QuebecDeduction.ShouldBe(Dollars(665m + 200m));
        value.Total.ShouldBe(Dollars(3325m + 665m + 200m + 845m + 375m));
    }

    [Fact]
    public void Refunds_what_the_qpip_does_not_take_of_the_overpayment()
    {
        // 1 500 $: 24 $ of EI withheld, none owed at or under 2 000 $ of insurable earnings, and no QPIP under 2 000 $ of income.
        var value = QuebecCommuterPayroll().ContributionsOn(Dollars(1500m));

        value.Overpayment.ShouldBe(Dollars(24m));
        value.FederalEiAmount.ShouldBe(Money.Zero);
        value.NetOverpayment.ShouldBe(Dollars(24m));
        value.OutsideQuebecQpipPremium.ShouldBe(Money.Zero);
        value.Total.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Gives_the_federal_and_quebec_income_taxes_their_amounts_on_the_rc381_schedule_10_the_le35_and_schedule_r()
    {
        var value = Valid();

        value.FederalAmounts.ShouldBe(new FederalContributionAmounts(
            PensionPlan.Cpp,
            FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Cpp, "rc381-page-9", "partie 3b, ligne 93 (puis T1, 22215)", Dollars(865m)),
            FederalContributionAmounts.BaseAmountStep(PensionPlan.Cpp, "rc381-page-8", "partie 3b, ligne 81 (puis T1, 30800)", Dollars(3325m)),
            FederalContributionAmounts.EiPremiumStep("t1-schedule-10", "partie C, ligne 24 (puis T1, 31200)", Dollars(845m)),
            FederalContributionAmounts.QpipOutsideQuebecStep("t1-schedule-10", "partie B, ligne 17 (puis T1, 31210)", Dollars(375m))));
        value.QuebecAmounts.ShouldBe(CppDeduction(865m, 180m));
        (value.NetOverpaymentStep.LineId, value.NetOverpaymentStep.Form, value.NetOverpaymentStep.FormLine)
            .ShouldBe(("ei.net-overpayment", "t1", "45100 (lignes 157 à 159)"));
    }

    [Fact]
    public void Traces_the_cpp_on_the_rc381_and_ei_with_its_overpayment_on_schedule_10()
    {
        Valid().Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("cpp.contributory-earnings", "rc381-page-5", "partie 3, ligne 18", Dollars(66500m)),
            ("cpp.second-contributory-earnings", "rc381-page-5", "partie 3, ligne 15", Dollars(5000m)),
            ("cpp.base", "rc381-page-5", "partie 3, ligne 22", Dollars(3325m)),
            ("cpp.first-enhancement", "rc381-page-5", "partie 3, ligne 23", Dollars(665m)),
            ("cpp.second-enhancement", "rc381-page-5", "partie 3, ligne 26", Dollars(200m)),
            ("ei.insurable-earnings", "t1-schedule-10", "partie C, ligne 18 (case 24 du T4)", Dollars(65000m)),
            ("ei.premium", "t1-schedule-10", "partie C, ligne 21 (case 18 du T4)", Dollars(1040m)),
            ("ei.overpayment", "t1-schedule-10", "partie C, ligne 23 (puis T1, 45000)", Dollars(195m)),
        ]);
    }

    [Fact]
    public void Refuses_missing_values_and_a_premium_at_the_rate_in_quebec_negative_or_above_the_premium_withheld()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidEi, ValidQuebecRatePremium, ValidQpipPayable, ValidCppQuebecTaxTreatment)).Message.ShouldContain("CPP");
        Should.Throw<DomainException>(() => Create(ValidCpp, null!, ValidQuebecRatePremium, ValidQpipPayable, ValidCppQuebecTaxTreatment)).Message.ShouldContain("EI premium withheld");
        Should.Throw<DomainException>(() => Create(ValidCpp, ValidEi, null!, ValidQpipPayable, ValidCppQuebecTaxTreatment)).Message.ShouldContain("missing or negative");
        Should.Throw<DomainException>(() => Create(ValidCpp, ValidEi, Dollars(-1m), ValidQpipPayable, ValidCppQuebecTaxTreatment)).Message.ShouldContain("missing or negative");
        Should.Throw<DomainException>(() => Create(ValidCpp, ValidEi, Dollars(1040.01m), ValidQpipPayable, ValidCppQuebecTaxTreatment)).Message.ShouldContain("above the premium withheld");
        Should.Throw<DomainException>(() => Create(ValidCpp, ValidEi, ValidQuebecRatePremium, null!, ValidCppQuebecTaxTreatment)).Message.ShouldContain("QPIP");
        Should.Throw<DomainException>(() => Create(ValidCpp, ValidEi, ValidQuebecRatePremium, ValidQpipPayable, null!)).Message.ShouldContain("tax treatment");
    }

    // A valid QuebecCommuterContributions, built anew at each call from the valid value of each field below.
    private static QuebecCommuterContributions Valid() => Create(ValidCpp, ValidEi, ValidQuebecRatePremium, ValidQpipPayable, ValidCppQuebecTaxTreatment);

    private static QuebecCommuterContributions Create(CppContributions cpp, EiPremium ei, Money quebecRatePremium, QpipPremium qpipPayable, QppQuebecTaxTreatment cppQuebecTaxTreatment) =>
        new(cpp, ei, quebecRatePremium, qpipPayable, cppQuebecTaxTreatment);

    // The commuter of 75 000 $ on the parameters of the tests.
    private static CppContributions ValidCpp => Cpp().ContributionsOn(Dollars(75000m));
    private static EiPremium ValidEi => Ei().PremiumOn(Dollars(75000m));
    private static Money ValidQuebecRatePremium => Dollars(845m);
    private static QpipPremium ValidQpipPayable => Qpip().PremiumOn(Dollars(75000m));
    private static QppQuebecTaxTreatment ValidCppQuebecTaxTreatment => QppQuebecTaxTreatment();
}
