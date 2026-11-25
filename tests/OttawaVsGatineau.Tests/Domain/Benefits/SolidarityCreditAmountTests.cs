using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class SolidarityCreditAmountTests
{
    [Fact]
    public void Its_trace_reads_the_QST_component_on_the_part_of_schedule_D_of_its_situation()
    {
        var alone = new SolidarityCreditAmount(false, Dollars(520m), Dollars(750m), Dollars(0m), Dollars(1270m));
        var couple = new SolidarityCreditAmount(true, Dollars(700m), Dollars(1200m), Dollars(600m), Dollars(1300m));

        alone.Trace.Steps.Select(step => step.LineId).ShouldBe(
        [
            "benefits.solidarity.qst-component", "benefits.solidarity.housing-component", "benefits.solidarity.reduction", "benefits.solidarity.credit",
        ]);
        alone.Trace.Step("benefits.solidarity.qst-component").FormLine.ShouldBe("partie A, ligne 12");
        couple.Trace.Step("benefits.solidarity.qst-component").FormLine.ShouldBe("partie B, ligne 40");
        couple.Trace.Step("benefits.solidarity.housing-component").FormLine.ShouldBe("partie A, lignes 32 et 33");
        couple.Trace.Step("benefits.solidarity.housing-component").Form.ShouldBe("tp1-schedule-d");
        couple.Trace.Step("benefits.solidarity.reduction").Form.ShouldBeNull();
        couple.Trace.Step("benefits.solidarity.credit").Amount.ShouldBe(Dollars(1300m));
        alone.ShouldNotBe(new SolidarityCreditAmount(true, Dollars(520m), Dollars(750m), Dollars(0m), Dollars(1270m)));
    }

    [Fact]
    public void Refuses_a_credit_above_its_components_or_below_them_less_the_reduction_and_missing_components()
    {
        Should.Throw<DomainException>(() => new SolidarityCreditAmount(false, Dollars(520m), Dollars(750m), Dollars(0m), Dollars(1270.01m)));
        Should.Throw<DomainException>(() => new SolidarityCreditAmount(false, Dollars(520m), Dollars(750m), Dollars(100m), Dollars(1169.99m)))
            .Message.ShouldContain("below its two components");
        Should.Throw<DomainException>(() => new SolidarityCreditAmount(false, Dollars(0m), Dollars(750m), Dollars(0m), Dollars(750m)));
        Should.Throw<DomainException>(() => new SolidarityCreditAmount(false, Dollars(520m), Dollars(0m), Dollars(0m), Dollars(520m)));
        Should.Throw<DomainException>(() => new SolidarityCreditAmount(false, Dollars(520m), Dollars(750m), Dollars(-1m), Dollars(1270m)));
        Should.Throw<DomainException>(() => new SolidarityCreditAmount(false, Dollars(520m), Dollars(750m), Dollars(0m), null!));
        new SolidarityCreditAmount(false, Dollars(520m), Dollars(100m), Dollars(600m), Dollars(220m)).Credit.ShouldBe(Dollars(220m));
    }
}
