using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class WorkPremiumAmountTests
{
    [Fact]
    public void Its_credit_is_the_premium_less_the_reduction_and_its_trace_is_on_schedule_P()
    {
        var alone = new WorkPremiumAmount(false, Dollars(15000m), Dollars(1113.60m), Dollars(300m));
        var couple = new WorkPremiumAmount(true, Dollars(30000m), Dollars(4100m), Dollars(5000m));

        alone.Credit.ShouldBe(Dollars(813.60m));
        couple.Credit.ShouldBe(Dollars(0m));
        alone.Trace.Steps.Select(step => (step.LineId, step.FormLine)).ShouldBe(
        [
            ("benefits.work-premium.work-income", "partie A, ligne 29 (puis partie E, ligne 64)"),
            ("benefits.work-premium.before-reduction", "partie E, lignes 64 à 76"),
            ("benefits.work-premium.reduction", "partie E, lignes 78 à 83"),
            ("benefits.work-premium.credit", "partie E, ligne 84 (puis 87, 89 et 90 ; TP-1, ligne 456)"),
        ]);
        alone.Trace.Steps.ShouldAllBe(step => step.Form == "tp1-schedule-p");
        couple.Trace.Step("benefits.work-premium.work-income").FormLine.ShouldBe("partie A, lignes 29 et 49 (puis partie E, ligne 64)");
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => new WorkPremiumAmount(false, Dollars(-1m), Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new WorkPremiumAmount(false, Dollars(0m), Dollars(-1m), Dollars(0m)));
        Should.Throw<DomainException>(() => new WorkPremiumAmount(false, Dollars(0m), Dollars(0m), Dollars(-1m)));
        Should.Throw<DomainException>(() => new WorkPremiumAmount(false, null!, Dollars(0m), Dollars(0m)));
    }
}
