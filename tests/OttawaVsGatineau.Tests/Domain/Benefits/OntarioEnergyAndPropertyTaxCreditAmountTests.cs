using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Benefits;
using static OttawaVsGatineau.Tests.Domain.Benefits.BenefitsSamples;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

public sealed class OntarioEnergyAndPropertyTaxCreditAmountTests
{
    [Fact]
    public void Its_credit_is_both_components_less_the_reduction_and_its_trace_is_on_the_worksheet()
    {
        var amount = new OntarioEnergyAndPropertyTaxCreditAmount(Dollars(3600m), Dollars(300m), Dollars(430m), Dollars(100m));

        amount.Credit.ShouldBe(Dollars(630m));
        amount.Trace.Steps.Select(step => (step.LineId, step.FormLine)).ShouldBe(
        [
            ("benefits.ontario-energy-property.occupancy-cost", "étape 1"),
            ("benefits.ontario-energy-property.energy-component", "étape 2"),
            ("benefits.ontario-energy-property.property-tax-component", "étape 3"),
            ("benefits.ontario-energy-property.reduction", "étape 4, lignes B et C"),
            ("benefits.ontario-energy-property.credit", "étape 4, ligne D"),
        ]);
        amount.Trace.Steps.ShouldAllBe(step => step.Form == "oeptc-worksheet");
        new OntarioEnergyAndPropertyTaxCreditAmount(Dollars(3600m), Dollars(300m), Dollars(430m), Dollars(1000m)).Credit.ShouldBe(Dollars(0m));
    }

    [Fact]
    public void Refuses_a_component_above_the_occupancy_cost_and_negative_amounts()
    {
        Should.Throw<DomainException>(() => new OntarioEnergyAndPropertyTaxCreditAmount(Dollars(-1m), Dollars(0m), Dollars(0m), Dollars(0m)));
        Should.Throw<DomainException>(() => new OntarioEnergyAndPropertyTaxCreditAmount(Dollars(200m), Dollars(201m), Dollars(0m), Dollars(0m)))
            .Message.ShouldContain("energy component");
        Should.Throw<DomainException>(() => new OntarioEnergyAndPropertyTaxCreditAmount(Dollars(200m), Dollars(0m), Dollars(201m), Dollars(0m)))
            .Message.ShouldContain("property tax component");
        Should.Throw<DomainException>(() => new OntarioEnergyAndPropertyTaxCreditAmount(Dollars(200m), Dollars(0m), Dollars(0m), Dollars(-1m)));
        Should.Throw<DomainException>(() => new OntarioEnergyAndPropertyTaxCreditAmount(Dollars(200m), null!, Dollars(0m), Dollars(0m)));
    }
}
