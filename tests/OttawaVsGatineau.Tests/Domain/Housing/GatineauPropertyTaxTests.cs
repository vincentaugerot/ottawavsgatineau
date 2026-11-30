using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class GatineauPropertyTaxTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.ComparativeFactor.ShouldBe(ValidComparativeFactor);
        value.SchoolComparativeFactor.ShouldBe(ValidSchoolComparativeFactor);
        value.BaseRate.ShouldBe(ValidBaseRate);
        value.TransitRate.ShouldBe(ValidTransitRate);
        value.DebtRate.ShouldBe(ValidDebtRate);
        value.ResidualMaterialsCharge.ShouldBe(ValidResidualMaterialsCharge);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Divides_a_price_by_the_comparative_factor_and_gives_the_base_of_the_school_tax_and_of_the_transfer_duties()
    {
        var tax = HomeSamples.GatineauTax();

        tax.AssessedValueOf(new Money(500_000m)).ShouldBe(new Money(400_000m));
        tax.UniformValueOf(new Money(400_000m)).ShouldBe(new Money(400_000m));
        tax.TransferBaseOf(new Money(500_000m), new Money(400_000m)).ShouldBe(new Money(500_000m));
        tax.TransferBaseOf(new Money(450_000m), new Money(400_000m)).ShouldBe(new Money(500_000m));
        new GatineauPropertyTax(1.02m, 1m, ValidBaseRate, ValidTransitRate, ValidDebtRate, ValidResidualMaterialsCharge).AssessedValueOf(new Money(475_000m)).ShouldBe(new Money(465_686.27m));
    }

    [Fact]
    public void Refuses_a_factor_not_above_zero_a_missing_rate_and_a_negative_charge()
    {
        Should.Throw<DomainException>(() => Create(0m, ValidSchoolComparativeFactor, ValidBaseRate, ValidTransitRate, ValidDebtRate, ValidResidualMaterialsCharge));
        Should.Throw<DomainException>(() => Create(ValidComparativeFactor, 0m, ValidBaseRate, ValidTransitRate, ValidDebtRate, ValidResidualMaterialsCharge));
        Should.Throw<DomainException>(() => Create(ValidComparativeFactor, ValidSchoolComparativeFactor, ValidBaseRate, null!, ValidDebtRate, ValidResidualMaterialsCharge));
        Should.Throw<DomainException>(() => Create(ValidComparativeFactor, ValidSchoolComparativeFactor, ValidBaseRate, ValidTransitRate, ValidDebtRate, new Money(-1m)));
    }

    // A valid GatineauPropertyTax, built anew at each call from the valid value of each field below.
    private static GatineauPropertyTax Valid() => Create(ValidComparativeFactor, ValidSchoolComparativeFactor, ValidBaseRate, ValidTransitRate, ValidDebtRate, ValidResidualMaterialsCharge);

    private static GatineauPropertyTax Create(decimal comparativeFactor, decimal schoolComparativeFactor, Rate baseRate, Rate transitRate, Rate debtRate, Money residualMaterialsCharge) =>
        new(comparativeFactor, schoolComparativeFactor, baseRate, transitRate, debtRate, residualMaterialsCharge);

    private static decimal ValidComparativeFactor => 1.5m;
    private static decimal ValidSchoolComparativeFactor => 1.5m;
    private static Rate ValidBaseRate => new(0.01m);
    private static Rate ValidTransitRate => new(0.001m);
    private static Rate ValidDebtRate => new(0.0005m);
    private static Money ValidResidualMaterialsCharge => new(150m);
}
