using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class GatineauHomeCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.AssessedValue.ShouldBe(ValidAssessedValue);
        value.MunicipalTax.ShouldBe(ValidMunicipalTax);
        value.TransitTax.ShouldBe(ValidTransitTax);
        value.DebtTax.ShouldBe(ValidDebtTax);
        value.SchoolTax.ShouldBe(ValidSchoolTax);
        value.Waste.ShouldBe(ValidWaste);
        value.Electricity.ShouldBe(ValidElectricity);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Totals_the_property_tax_and_the_municipal_services_apart_from_the_energy_and_traces_them_under_the_lines_of_the_cases()
    {
        var cost = Valid();

        cost.PropertyTotal.ShouldBe(new Money(4_000m + 400m + 200m + 562.50m + 150m));
        cost.Energy.ShouldBe(HousingSamples.HydroQuebecBillWithHeating().Total);
        cost.PropertyTrace.Steps.Select(step => step.LineId).ShouldBe(
        [
            OttawaHomeCost.AssessedValueLine, OttawaHomeCost.MunicipalTaxLine, OttawaHomeCost.TransitTaxLine, OttawaHomeCost.DebtTaxLine,
            OttawaHomeCost.SchoolTaxLine, OttawaHomeCost.WasteLine, OttawaHomeCost.TotalLine,
        ]);
        cost.EnergyTrace.Step(OttawaHousingCost.EnergyLine).Amount.ShouldBe(cost.Energy);
    }

    [Fact]
    public void Refuses_a_negative_amount_and_a_missing_bill()
    {
        Should.Throw<DomainException>(() => Create(ValidAssessedValue, ValidMunicipalTax, new Money(-1m), ValidDebtTax, ValidSchoolTax, ValidWaste, ValidElectricity));
        Should.Throw<DomainException>(() => Create(ValidAssessedValue, ValidMunicipalTax, ValidTransitTax, ValidDebtTax, ValidSchoolTax, ValidWaste, null!));
    }

    // A valid GatineauHomeCost, built anew at each call from the valid value of each field below.
    private static GatineauHomeCost Valid() => Create(ValidAssessedValue, ValidMunicipalTax, ValidTransitTax, ValidDebtTax, ValidSchoolTax, ValidWaste, ValidElectricity);

    private static GatineauHomeCost Create(Money assessedValue, Money municipalTax, Money transitTax, Money debtTax, Money schoolTax, Money waste, HydroQuebecBill electricity) =>
        new(assessedValue, municipalTax, transitTax, debtTax, schoolTax, waste, electricity);

    private static Money ValidAssessedValue => new(400_000m);
    private static Money ValidMunicipalTax => new(4_000m);
    private static Money ValidTransitTax => new(400m);
    private static Money ValidDebtTax => new(200m);
    private static Money ValidSchoolTax => new(562.50m);
    private static Money ValidWaste => new(150m);
    private static HydroQuebecBill ValidElectricity => HousingSamples.HydroQuebecBillWithHeating();
}
