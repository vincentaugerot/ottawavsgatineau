using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class OttawaPropertyTaxTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.ValuationIndex.ShouldBe(ValidValuationIndex);
        value.ComparisonIndex.ShouldBe(ValidComparisonIndex);
        value.MunicipalRate.ShouldBe(ValidMunicipalRate);
        value.EducationRate.ShouldBe(ValidEducationRate);
        value.SolidWasteCharge.ShouldBe(ValidSolidWasteCharge);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Brings_a_price_back_to_its_assessed_value_by_the_ratio_of_the_indexes_rounded_once_to_the_cent()
    {
        HomeSamples.OttawaTax().AssessedValueOf(new Money(500_000m)).ShouldBe(new Money(400_000m));
        new OttawaPropertyTax(99.0m, 161.9m, ValidMunicipalRate, ValidEducationRate, ValidSolidWasteCharge).AssessedValueOf(new Money(750_000m)).ShouldBe(new Money(458_616.43m));
        Should.Throw<DomainException>(() => HomeSamples.OttawaTax().AssessedValueOf(Money.Zero));
    }

    [Fact]
    public void Refuses_an_index_not_above_zero_and_a_negative_waste_charge()
    {
        Should.Throw<DomainException>(() => Create(0m, ValidComparisonIndex, ValidMunicipalRate, ValidEducationRate, ValidSolidWasteCharge));
        Should.Throw<DomainException>(() => Create(ValidValuationIndex, -1m, ValidMunicipalRate, ValidEducationRate, ValidSolidWasteCharge));
        Should.Throw<DomainException>(() => Create(ValidValuationIndex, ValidComparisonIndex, null!, ValidEducationRate, ValidSolidWasteCharge));
        Should.Throw<DomainException>(() => Create(ValidValuationIndex, ValidComparisonIndex, ValidMunicipalRate, ValidEducationRate, new Money(-1m)));
    }

    // A valid OttawaPropertyTax, built anew at each call from the valid value of each field below.
    private static OttawaPropertyTax Valid() => Create(ValidValuationIndex, ValidComparisonIndex, ValidMunicipalRate, ValidEducationRate, ValidSolidWasteCharge);

    private static OttawaPropertyTax Create(decimal valuationIndex, decimal comparisonIndex, Rate municipalRate, Rate educationRate, Money solidWasteCharge) =>
        new(valuationIndex, comparisonIndex, municipalRate, educationRate, solidWasteCharge);

    private static decimal ValidValuationIndex => 1.5m;
    private static decimal ValidComparisonIndex => 1.5m;
    private static Rate ValidMunicipalRate => new(0.01m);
    private static Rate ValidEducationRate => new(0.002m);
    private static Money ValidSolidWasteCharge => new(200m);
}
