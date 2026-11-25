using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.TaxationSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class OntarioCommuterContributionsTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Qpp.ShouldBe(ValidQpp);
        value.Ei.ShouldBe(ValidEi);
        value.Qpip.ShouldBe(ValidQpip);
        value.RequiredPremium.ShouldBe(ValidRequiredPremium);
        value.EarningsAboveMinimum.ShouldBe(ValidEarningsAboveMinimum);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Counts_ei_and_the_qpip_together_on_the_t2204_and_refunds_what_exceeds_ei_at_the_rate_outside_quebec()
    {
        // 75 000 $: 845 $ + 375 $ = 1 220 $ withheld (line 9); line 8 nil; 1 220 $ − 1 040 $ = 180 $ (line 13), refunded (line 15);
        // line 16, the least of 63 000 $, 1 220 $ and 1 040 $.
        var value = Valid();

        value.Withheld.ShouldBe(Dollars(1220m));
        value.Overpayment.ShouldBe(Dollars(180m));
        value.FederalEiAmount.ShouldBe(Dollars(1040m));
        value.Total.ShouldBe(Dollars(3524.50m + 665m + 200m + 1040m));
    }

    [Fact]
    public void Refunds_every_premium_at_or_under_the_minimum_of_insurable_earnings()
    {
        // 1 500 $: 19,50 $ + 7,50 $ = 27 $ withheld, line 7 nil, so line 8 is 27 $ and everything is refunded; line 16 nil.
        var value = OntarioCommuterPayroll().ContributionsOn(Dollars(1500m));

        value.Overpayment.ShouldBe(Dollars(27m));
        value.FederalEiAmount.ShouldBe(Money.Zero);
        value.Total.ShouldBe(Money.Zero);
    }

    [Fact]
    public void Gives_the_federal_income_tax_its_amounts_on_the_rc381_and_the_t2204()
    {
        Valid().FederalAmounts.ShouldBe(new FederalContributionAmounts(
            PensionPlan.Qpp,
            FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Qpp, "rc381-page-9", "partie 3b, ligne 93 (puis T1, 22215)", Dollars(865m)),
            FederalContributionAmounts.BaseAmountStep(PensionPlan.Qpp, "rc381-page-8", "partie 3b, ligne 81 (puis T1, 30800)", Dollars(3524.50m)),
            FederalContributionAmounts.EiPremiumStep("t2204", "ligne 16 (puis T1, 31200)", Dollars(1040m)),
            null));
    }

    [Fact]
    public void Traces_the_qpp_on_the_rc381_and_ei_and_the_qpip_with_their_overpayment_on_the_t2204()
    {
        Valid().Trace.Steps.Select(step => (step.LineId, step.Form, step.FormLine, step.Amount)).ShouldBe(
        [
            ("qpp.contributory-earnings", "rc381-page-6", "partie 3, ligne 38", Dollars(66500m)),
            ("qpp.second-contributory-earnings", "rc381-page-6", "partie 3, ligne 35", Dollars(5000m)),
            ("qpp.base", "rc381-page-6", "partie 3, ligne 42", Dollars(3524.50m)),
            ("qpp.first-enhancement", "rc381-page-6", "partie 3, ligne 43", Dollars(665m)),
            ("qpp.second-enhancement", "rc381-page-6", "partie 3, ligne 46", Dollars(200m)),
            ("ei.insurable-earnings", "t2204", "ligne 1 (case 24 du T4)", Dollars(65000m)),
            ("ei.premium", "t2204", "ligne 4 (case 18 du T4)", Dollars(845m)),
            ("qpip.insurable-earnings", "t2204", "ligne 4 (case 56 du T4)", Dollars(75000m)),
            ("qpip.premium", "t2204", "ligne 4 (case 55 du T4)", Dollars(375m)),
            ("ei.overpayment", "t2204", "ligne 15 (puis T1, 45000)", Dollars(180m)),
        ]);
    }

    [Fact]
    public void Refuses_missing_values_negative_amounts_and_earnings_above_the_minimum_above_the_insurable_earnings()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidEi, ValidQpip, ValidRequiredPremium, ValidEarningsAboveMinimum)).Message.ShouldContain("QPP");
        Should.Throw<DomainException>(() => Create(ValidQpp, null!, ValidQpip, ValidRequiredPremium, ValidEarningsAboveMinimum)).Message.ShouldContain("EI premium");
        Should.Throw<DomainException>(() => Create(ValidQpp, ValidEi, null!, ValidRequiredPremium, ValidEarningsAboveMinimum)).Message.ShouldContain("QPIP");
        Should.Throw<DomainException>(() => Create(ValidQpp, ValidEi, ValidQpip, Dollars(-1m), ValidEarningsAboveMinimum)).Message.ShouldContain("negative");
        Should.Throw<DomainException>(() => Create(ValidQpp, ValidEi, ValidQpip, ValidRequiredPremium, null!)).Message.ShouldContain("missing or negative");
        Should.Throw<DomainException>(() => Create(ValidQpp, ValidEi, ValidQpip, ValidRequiredPremium, Dollars(65000.01m))).Message.ShouldContain("above the insurable earnings");
    }

    // A valid OntarioCommuterContributions, built anew at each call from the valid value of each field below.
    private static OntarioCommuterContributions Valid() => Create(ValidQpp, ValidEi, ValidQpip, ValidRequiredPremium, ValidEarningsAboveMinimum);

    private static OntarioCommuterContributions Create(QppContributions qpp, EiPremium ei, QpipPremium qpip, Money requiredPremium, Money earningsAboveMinimum) =>
        new(qpp, ei, qpip, requiredPremium, earningsAboveMinimum);

    // The reverse case of 75 000 $ on the parameters of the tests.
    private static QppContributions ValidQpp => Qpp().ContributionsOn(Dollars(75000m));
    private static EiPremium ValidEi => QuebecEi().PremiumOn(Dollars(75000m));
    private static QpipPremium ValidQpip => Qpip().PremiumOn(Dollars(75000m));
    private static Money ValidRequiredPremium => Dollars(1040m);
    private static Money ValidEarningsAboveMinimum => Dollars(63000m);
}
