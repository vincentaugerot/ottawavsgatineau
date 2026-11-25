using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class CanadaWorkersBenefitAmountTests
{
    [Fact]
    public void Its_benefit_is_the_phase_in_less_the_reduction_and_its_trace_is_on_schedule_6()
    {
        var amount = new CanadaWorkersBenefitAmount(Dollars(30000m), Dollars(30000m), Dollars(1600m), Dollars(750m));

        amount.Benefit.ShouldBe(Dollars(850m));
        amount.Trace.Steps.Select(step => (step.LineId, step.FormLine)).ShouldBe(
        [
            ("benefits.workers.working-income", "étape 1, partie A, ligne 6 (puis ligne 16)"),
            ("benefits.workers.adjusted-net-income", "étape 1, partie B, ligne 15 (puis ligne 23)"),
            ("benefits.workers.phase-in", "étape 2, lignes 16 à 22"),
            ("benefits.workers.reduction", "étape 2, lignes 23 à 27"),
            ("benefits.workers.benefit", "étape 2, ligne 28 (puis T1, ligne 45300)"),
        ]);
        amount.Trace.Steps.ShouldAllBe(step => step.Form == "t1-schedule-6");
        new CanadaWorkersBenefitAmount(Dollars(40000m), Dollars(40000m), Dollars(1600m), Dollars(2250m)).Benefit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => new CanadaWorkersBenefitAmount(Dollars(-1m), Dollars(0m), Dollars(0m), Dollars(0m))).Message.ShouldContain("working income");
        Should.Throw<DomainException>(() => new CanadaWorkersBenefitAmount(Dollars(0m), null!, Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new CanadaWorkersBenefitAmount(Dollars(0m), Dollars(0m), Dollars(-1m), Dollars(0m)));
        Should.Throw<DomainException>(() => new CanadaWorkersBenefitAmount(Dollars(0m), Dollars(0m), Dollars(0m), Dollars(-1m)));
    }
}
