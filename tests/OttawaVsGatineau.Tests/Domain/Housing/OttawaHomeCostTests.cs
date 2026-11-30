using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class OttawaHomeCostTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.AssessedValue.ShouldBe(ValidAssessedValue);
        value.MunicipalTax.ShouldBe(ValidMunicipalTax);
        value.SchoolTax.ShouldBe(ValidSchoolTax);
        value.Waste.ShouldBe(ValidWaste);
        value.Water.ShouldBe(ValidWater);
        value.Electricity.ShouldBe(ValidElectricity);
        value.NaturalGas.ShouldBe(ValidNaturalGas);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Totals_the_property_tax_and_the_municipal_services_apart_from_the_energy_and_traces_them_under_the_lines_of_the_cases()
    {
        var cost = Valid();

        cost.PropertyTax.ShouldBe(new Money(4_800m));
        cost.PropertyTotal.ShouldBe(new Money(4_000m + 800m + 200m + 770.40m));
        cost.Energy.ShouldBe(HousingSamples.OttawaElectricityBill().Total + HousingSamples.EnbridgeBill().Total);
        cost.PropertyTrace.Steps.Select(step => step.LineId).ShouldBe(
        [
            OttawaHomeCost.AssessedValueLine, OttawaHomeCost.MunicipalTaxLine, OttawaHomeCost.SchoolTaxLine, OttawaHomeCost.WasteLine,
            OttawaWaterBill.FixedChargesLine, OttawaWaterBill.ConsumptionChargesLine, OttawaHomeCost.TotalLine,
        ]);
        cost.PropertyTrace.Step(OttawaHomeCost.TotalLine).Amount.ShouldBe(cost.PropertyTotal);
        cost.EnergyTrace.Step(OttawaHousingCost.EnergyLine).Amount.ShouldBe(cost.Energy);
    }

    [Fact]
    public void Refuses_a_negative_amount_and_a_missing_bill()
    {
        Should.Throw<DomainException>(() => Create(new Money(-1m), ValidMunicipalTax, ValidSchoolTax, ValidWaste, ValidWater, ValidElectricity, ValidNaturalGas));
        Should.Throw<DomainException>(() => Create(ValidAssessedValue, ValidMunicipalTax, ValidSchoolTax, ValidWaste, null!, ValidElectricity, ValidNaturalGas));
        Should.Throw<DomainException>(() => Create(ValidAssessedValue, ValidMunicipalTax, ValidSchoolTax, ValidWaste, ValidWater, ValidElectricity, null!));
    }

    // A valid OttawaHomeCost, built anew at each call from the valid value of each field below.
    private static OttawaHomeCost Valid() => Create(ValidAssessedValue, ValidMunicipalTax, ValidSchoolTax, ValidWaste, ValidWater, ValidElectricity, ValidNaturalGas);

    private static OttawaHomeCost Create(Money assessedValue, Money municipalTax, Money schoolTax, Money waste, OttawaWaterBill water, HydroOttawaBill electricity, NaturalGasBill naturalGas) =>
        new(assessedValue, municipalTax, schoolTax, waste, water, electricity, naturalGas);

    private static Money ValidAssessedValue => new(400_000m);
    private static Money ValidMunicipalTax => new(4_000m);
    private static Money ValidSchoolTax => new(800m);
    private static Money ValidWaste => new(200m);
    private static OttawaWaterBill ValidWater => HomeSamples.WaterBillOfTwo();
    private static HydroOttawaBill ValidElectricity => HousingSamples.OttawaElectricityBill();
    private static NaturalGasBill ValidNaturalGas => HousingSamples.EnbridgeBill();
}
