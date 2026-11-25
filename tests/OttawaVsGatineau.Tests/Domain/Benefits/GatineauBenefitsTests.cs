using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class GatineauBenefitsTests
{
    private static readonly CanadaChildBenefitAmount CanadaChildAmount = new(Dollars(13000m), Dollars(2600m));

    private static readonly GroceriesBenefitAmount GroceriesAmount = new(Dollars(800m), Dollars(400m), Dollars(0m), Dollars(0m));

    private static readonly SolidarityCreditAmount CoupleSolidarity = new(true, Dollars(700m), Dollars(1200m), Dollars(600m), Dollars(1300m));

    private static readonly WorkPremiumAmount CouplePremium = new(true, Dollars(30000m), Dollars(4100m), Dollars(1000m));

    [Fact]
    public void Its_total_adds_every_benefit_and_its_trace_follows_the_order_of_the_cases()
    {
        var benefits = new GatineauBenefits(Dollars(52000m), CanadaChildAmount, GroceriesAmount, Dollars(50000m), CoupleSolidarity, CouplePremium, Dollars(120m));

        // 10 400 $ + 1 200 $ + 1 300 $ + 3 100 $ + 120 $.
        benefits.Total.ShouldBe(Dollars(16120m));
        benefits.Trace.Steps.Select(step => step.LineId.Split('.')[1]).Distinct().ShouldBe(
            ["adjusted-family-net-income", "canada-child", "groceries", "quebec-family-income", "solidarity", "work-premium", "school-supplies", "total"]);
        var familyIncome = benefits.Trace.Step("benefits.quebec-family-income");
        familyIncome.Amount.ShouldBe(Dollars(50000m));
        (familyIncome.Form, familyIncome.FormLine).ShouldBe(("tp1-schedule-p", "partie C, ligne 54"));
        benefits.Trace.Step("benefits.school-supplies").Amount.ShouldBe(Dollars(120m));
        benefits.Trace.Step("benefits.total").Amount.ShouldBe(Dollars(16120m));
    }

    [Fact]
    public void An_adult_alone_reads_its_family_income_on_line_52_and_has_no_school_supplies_without_a_child_of_their_ages()
    {
        var alone = new GatineauBenefits(
            Dollars(30000m),
            null,
            new GroceriesBenefitAmount(Dollars(400m), null, Dollars(200m), Dollars(0m)),
            Dollars(29000m),
            new SolidarityCreditAmount(false, Dollars(520m), Dollars(750m), Dollars(0m), Dollars(1270m)),
            new WorkPremiumAmount(false, Dollars(30000m), Dollars(1113.60m), Dollars(1700m)),
            null);

        alone.Total.ShouldBe(Dollars(600m + 1270m));
        alone.Trace.Step("benefits.quebec-family-income").FormLine.ShouldBe("partie C, ligne 54 (ligne 52)");
        alone.Trace.FindStep("benefits.school-supplies").ShouldBeNull();
        alone.Trace.Steps.ShouldNotContain(step => step.LineId.StartsWith("benefits.canada-child.", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_school_supplies_without_children_situations_that_differ_and_missing_benefits()
    {
        Should.Throw<DomainException>(() => new GatineauBenefits(Dollars(1m), null, GroceriesAmount, Dollars(1m), CoupleSolidarity, CouplePremium, Dollars(120m)));
        Should.Throw<DomainException>(() => new GatineauBenefits(Dollars(1m), CanadaChildAmount, GroceriesAmount, Dollars(1m), CoupleSolidarity, CouplePremium, Dollars(0m)));
        Should.Throw<DomainException>(() => new GatineauBenefits(
            Dollars(1m), null, GroceriesAmount, Dollars(1m), CoupleSolidarity, new WorkPremiumAmount(false, Dollars(0m), Dollars(0m), Dollars(0m)), null))
            .Message.ShouldContain("same situation");
        Should.Throw<DomainException>(() => new GatineauBenefits(Dollars(-1m), null, GroceriesAmount, Dollars(1m), CoupleSolidarity, CouplePremium, null));
        Should.Throw<DomainException>(() => new GatineauBenefits(Dollars(1m), null, GroceriesAmount, Dollars(-1m), CoupleSolidarity, CouplePremium, null));
        Should.Throw<DomainException>(() => new GatineauBenefits(Dollars(1m), null, null!, Dollars(1m), CoupleSolidarity, CouplePremium, null));
        Should.Throw<DomainException>(() => new GatineauBenefits(Dollars(1m), null, GroceriesAmount, Dollars(1m), null!, CouplePremium, null));
        Should.Throw<DomainException>(() => new GatineauBenefits(Dollars(1m), null, GroceriesAmount, Dollars(1m), CoupleSolidarity, null!, null));
    }
}
