using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class OttawaBenefitsTests
{
    private static readonly CanadaChildBenefitAmount CanadaChildAmount = new(Dollars(13000m), Dollars(2600m));

    private static readonly GroceriesBenefitAmount GroceriesAmount = new(Dollars(400m), Dollars(600m), Dollars(200m), Dollars(250m));

    private static readonly CanadaWorkersBenefitAmount WorkersAmount = new(Dollars(32000m), Dollars(32000m), Dollars(2800m), Dollars(300m));

    private static readonly OntarioChildBenefitAmount OntarioChildAmount = new(Dollars(3400m), Dollars(400m));

    private static readonly OntarioSalesTaxCreditAmount SalesTaxAmount = new(Dollars(1200m), Dollars(160m));

    private static readonly OntarioEnergyAndPropertyTaxCreditAmount EnergyPropertyAmount = new(Dollars(3600m), Dollars(300m), Dollars(430m), Dollars(100m));

    [Fact]
    public void Its_total_adds_every_benefit_and_its_trace_follows_the_order_of_the_cases()
    {
        var benefits = new OttawaBenefits(Dollars(50000m), CanadaChildAmount, GroceriesAmount, WorkersAmount, OntarioChildAmount, SalesTaxAmount, EnergyPropertyAmount);

        // 10 400 $ + 950 $ + 2 500 $ + 3 000 $ + 1 040 $ + 630 $.
        benefits.Total.ShouldBe(Dollars(18520m));
        var lines = benefits.Trace.Steps.Select(step => step.LineId).ToArray();
        lines[0].ShouldBe("benefits.adjusted-family-net-income");
        lines[^1].ShouldBe("benefits.total");
        lines.Select(line => line.Split('.')[1]).Distinct().ShouldBe(
            ["adjusted-family-net-income", "canada-child", "groceries", "workers", "ontario-child", "ontario-sales-tax", "ontario-energy-property", "total"]);
        benefits.Trace.Step("benefits.adjusted-family-net-income").Amount.ShouldBe(Dollars(50000m));
        benefits.Trace.Step("benefits.total").Amount.ShouldBe(Dollars(18520m));
    }

    [Fact]
    public void Without_children_nor_rent_it_has_neither_child_benefit_nor_the_energy_and_property_tax_credit()
    {
        var benefits = new OttawaBenefits(Dollars(50000m), null, GroceriesAmount, WorkersAmount, null, SalesTaxAmount, null);

        benefits.Total.ShouldBe(Dollars(950m + 2500m + 1040m));
        benefits.Trace.Steps.ShouldNotContain(step => step.LineId.StartsWith("benefits.canada-child.", StringComparison.Ordinal));
        benefits.Trace.Steps.ShouldNotContain(step => step.LineId.StartsWith("benefits.ontario-child.", StringComparison.Ordinal));
        benefits.Trace.Steps.ShouldNotContain(step => step.LineId.StartsWith("benefits.ontario-energy-property.", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_one_child_benefit_without_the_other_a_negative_income_and_a_missing_benefit()
    {
        Should.Throw<DomainException>(() => new OttawaBenefits(Dollars(1m), CanadaChildAmount, GroceriesAmount, WorkersAmount, null, SalesTaxAmount, null));
        Should.Throw<DomainException>(() => new OttawaBenefits(Dollars(1m), null, GroceriesAmount, WorkersAmount, OntarioChildAmount, SalesTaxAmount, null));
        Should.Throw<DomainException>(() => new OttawaBenefits(Dollars(-1m), null, GroceriesAmount, WorkersAmount, null, SalesTaxAmount, null));
        Should.Throw<DomainException>(() => new OttawaBenefits(Dollars(1m), null, null!, WorkersAmount, null, SalesTaxAmount, null));
        Should.Throw<DomainException>(() => new OttawaBenefits(Dollars(1m), null, GroceriesAmount, null!, null, SalesTaxAmount, null));
        Should.Throw<DomainException>(() => new OttawaBenefits(Dollars(1m), null, GroceriesAmount, WorkersAmount, null, null!, null));
    }
}
