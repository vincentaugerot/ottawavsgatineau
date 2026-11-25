using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class QuebecContributionAmountsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Plan.ShouldBe(ValidPlan);
        value.PensionDeduction.ShouldBe(ValidPensionDeduction);
        value.OutsideQuebecQpipPremium.ShouldBe(ValidOutsideQuebecQpipPremium);
        value.OutsideQuebecQpipPremiumAmount.ShouldBe(Dollars(138.13m));
        value.ShouldBe(Valid());
        QppDeduction(1127m).OutsideQuebecQpipPremiumAmount.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Names_the_deduction_of_each_plan_under_the_line_identifiers_and_labels_of_the_reference_cases()
    {
        var qpp = QppDeduction(1127m).PensionDeduction;

        (qpp.LineId, qpp.Label).ShouldBe(("quebec.qpp-deduction", "Déduction pour cotisation au RRQ"));
        (ValidPensionDeduction.LineId, ValidPensionDeduction.Label).ShouldBe(("quebec.cpp-deduction", "Déduction pour les cotisations supplémentaires au RPC"));
        (ValidOutsideQuebecQpipPremium!.LineId, ValidOutsideQuebecQpipPremium.Label)
            .ShouldBe(("qpip.outside-quebec-premium", "Cotisation au RQAP pour un emploi hors du Québec"));
    }

    [Fact]
    public void Refuses_a_plan_that_is_not_one_a_missing_deduction_and_steps_of_another_line()
    {
        Should.Throw<DomainException>(() => Create((PensionPlan)3, ValidPensionDeduction, null)).Message.ShouldContain("is not a plan");
        Should.Throw<DomainException>(() => Create(ValidPlan, null!, null)).Message.ShouldContain("quebec.cpp-deduction");
        Should.Throw<DomainException>(() => Create(PensionPlan.Qpp, ValidPensionDeduction, null)).Message.ShouldContain("quebec.qpp-deduction");
        Should.Throw<DomainException>(() => Create(ValidPlan, ValidPensionDeduction, ValidPensionDeduction)).Message.ShouldContain("qpip.outside-quebec-premium");
    }

    [Fact]
    public void Refuses_a_negative_amount()
    {
        var negative = QuebecContributionAmounts.OutsideQuebecQpipPremiumStep("tp1-schedule-r", "partie B, ligne 44 (puis TP-1, 439)", Dollars(-0.01m));

        Should.Throw<DomainException>(() => Create(ValidPlan, ValidPensionDeduction, negative)).Message.ShouldContain("negative");
    }

    // A valid QuebecContributionAmounts, built anew at each call from the valid value of each field below.
    private static QuebecContributionAmounts Valid() => Create(ValidPlan, ValidPensionDeduction, ValidOutsideQuebecQpipPremium);

    private static QuebecContributionAmounts Create(PensionPlan plan, ComputationStep pensionDeduction, ComputationStep? outsideQuebecQpipPremium) =>
        new(plan, pensionDeduction, outsideQuebecQpipPremium);

    // The amounts of the commuter of 85 000 $ in 2026: the deduction of the LE-35 and the QPIP of schedule R.
    private static PensionPlan ValidPlan => PensionPlan.Cpp;
    private static ComputationStep ValidPensionDeduction =>
        QuebecContributionAmounts.PensionDeductionStep(PensionPlan.Cpp, "le35", "partie 1.4, ligne 79 (puis TP-1, 248)", Dollars(1127m));
    private static ComputationStep? ValidOutsideQuebecQpipPremium =>
        QuebecContributionAmounts.OutsideQuebecQpipPremiumStep("tp1-schedule-r", "partie B, ligne 44 (puis TP-1, 439)", Dollars(138.13m));
}
