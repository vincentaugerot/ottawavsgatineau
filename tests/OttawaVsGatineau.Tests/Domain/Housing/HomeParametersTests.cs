using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HomeParametersTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Year.ShouldBe(ValidYear);
        value.OttawaPropertyTax.ShouldBe(ValidOttawaPropertyTax);
        value.OttawaWater.ShouldBe(ValidOttawaWater);
        value.OttawaHouseEnergy.ShouldBe(ValidOttawaHouseEnergy);
        value.OntarioLandTransferTax.ShouldBe(ValidOntarioLandTransferTax);
        value.GatineauPropertyTax.ShouldBe(ValidGatineauPropertyTax);
        value.QuebecSchoolTax.ShouldBe(ValidQuebecSchoolTax);
        value.GatineauHouseEnergy.ShouldBe(ValidGatineauHouseEnergy);
        value.GatineauTransferDuties.ShouldBe(ValidGatineauTransferDuties);
        value.PropertyAccessCredit.ShouldBe(ValidPropertyAccessCredit);
        value.HomeBuyersCredits.ShouldBe(ValidHomeBuyersCredits);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_part_a_year_out_of_its_bounds_and_water_rates_or_school_years_that_do_not_cover_the_year()
    {
        Should.Throw<DomainException>(() => Create(1999, ValidOttawaPropertyTax, ValidOttawaWater, ValidOttawaHouseEnergy, ValidOntarioLandTransferTax, ValidGatineauPropertyTax, ValidQuebecSchoolTax, ValidGatineauHouseEnergy, ValidGatineauTransferDuties, ValidPropertyAccessCredit, ValidHomeBuyersCredits));
        Should.Throw<DomainException>(() => Create(ValidYear, null!, ValidOttawaWater, ValidOttawaHouseEnergy, ValidOntarioLandTransferTax, ValidGatineauPropertyTax, ValidQuebecSchoolTax, ValidGatineauHouseEnergy, ValidGatineauTransferDuties, ValidPropertyAccessCredit, ValidHomeBuyersCredits))
            .Message.ShouldContain("property tax of Ottawa");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidOttawaPropertyTax, ValidOttawaWater, ValidOttawaHouseEnergy, ValidOntarioLandTransferTax, ValidGatineauPropertyTax, ValidQuebecSchoolTax, ValidGatineauHouseEnergy, ValidGatineauTransferDuties, ValidPropertyAccessCredit, null!))
            .Message.ShouldContain("first home");
        Should.Throw<DomainException>(() => Create(2027, ValidOttawaPropertyTax, ValidOttawaWater, ValidOttawaHouseEnergy, ValidOntarioLandTransferTax, ValidGatineauPropertyTax, ValidQuebecSchoolTax, ValidGatineauHouseEnergy, ValidGatineauTransferDuties, ValidPropertyAccessCredit, ValidHomeBuyersCredits))
            .Message.ShouldContain("water rates of Ottawa");
        Should.Throw<DomainException>(() => Create(ValidYear, ValidOttawaPropertyTax, ValidOttawaWater, ValidOttawaHouseEnergy, ValidOntarioLandTransferTax, ValidGatineauPropertyTax, new QuebecSchoolTax(new Money(25_000m), [HomeSamples.SchoolTax().Periods[0]]), ValidGatineauHouseEnergy, ValidGatineauTransferDuties, ValidPropertyAccessCredit, ValidHomeBuyersCredits))
            .Message.ShouldContain("school tax of Quebec");
    }

    [Fact]
    public void Costs_the_purchase_in_Ottawa_the_land_transfer_tax_and_for_a_first_home_its_refund_and_the_federal_credit()
    {
        Valid().OttawaPurchase(HomeSamples.House(), new Money(4_000m)).ShouldBe(new HomePurchase(new Money(9_000m), null, null, null));
        Valid().OttawaPurchase(HomeSamples.House(firstHome: true), new Money(4_000m))
            .ShouldBe(new HomePurchase(new Money(9_000m), new Money(2_000m), new Money(1_500m), null));
        Valid().OttawaPurchase(HomeSamples.House(firstHome: true), new Money(600m)).FederalHomeBuyersCredit.ShouldBe(new Money(600m));
    }

    [Fact]
    public void Costs_the_purchase_in_Gatineau_the_transfer_duties_and_for_a_first_home_the_credit_for_the_access_to_property_and_both_credits()
    {
        Valid().GatineauPurchase(HomeSamples.House(), new Money(4_000m), new Money(4_000m)).ShouldBe(new HomePurchase(new Money(13_000m), null, null, null));
        Valid().GatineauPurchase(HomeSamples.House(firstHome: true), new Money(4_000m), new Money(4_000m))
            .ShouldBe(new HomePurchase(new Money(13_000m), new Money(5_875m), new Money(1_252.50m), new Money(1_400m)));
        Valid().GatineauPurchase(HomeSamples.House(firstHome: true), new Money(4_000m), Money.Zero).QuebecHomeBuyersCredit.ShouldBe(Money.Zero);
    }

    // A valid HomeParameters, built anew at each call from the valid value of each field below.
    private static HomeParameters Valid() => Create(ValidYear, ValidOttawaPropertyTax, ValidOttawaWater, ValidOttawaHouseEnergy, ValidOntarioLandTransferTax, ValidGatineauPropertyTax, ValidQuebecSchoolTax, ValidGatineauHouseEnergy, ValidGatineauTransferDuties, ValidPropertyAccessCredit, ValidHomeBuyersCredits);

    private static HomeParameters Create(int year, OttawaPropertyTax ottawaPropertyTax, OttawaWaterTariff ottawaWater, EnergyUse ottawaHouseEnergy, OntarioLandTransferTax ontarioLandTransferTax, GatineauPropertyTax gatineauPropertyTax, QuebecSchoolTax quebecSchoolTax, EnergyUse gatineauHouseEnergy, GatineauTransferDuties gatineauTransferDuties, PropertyAccessCredit propertyAccessCredit, HomeBuyersCredits homeBuyersCredits) =>
        new(year, ottawaPropertyTax, ottawaWater, ottawaHouseEnergy, ontarioLandTransferTax, gatineauPropertyTax, quebecSchoolTax, gatineauHouseEnergy, gatineauTransferDuties, propertyAccessCredit, homeBuyersCredits);

    private static int ValidYear => HousingSamples.Year;
    private static OttawaPropertyTax ValidOttawaPropertyTax => HomeSamples.OttawaTax();
    private static OttawaWaterTariff ValidOttawaWater => HomeSamples.Water();
    private static EnergyUse ValidOttawaHouseEnergy => HousingSamples.OttawaEnergyUse();
    private static OntarioLandTransferTax ValidOntarioLandTransferTax => HomeSamples.LandTransferTax();
    private static GatineauPropertyTax ValidGatineauPropertyTax => HomeSamples.GatineauTax();
    private static QuebecSchoolTax ValidQuebecSchoolTax => HomeSamples.SchoolTax();
    private static EnergyUse ValidGatineauHouseEnergy => HousingSamples.GatineauEnergyUse();
    private static GatineauTransferDuties ValidGatineauTransferDuties => HomeSamples.TransferDuties();
    private static PropertyAccessCredit ValidPropertyAccessCredit => HomeSamples.AccessCredit();
    private static HomeBuyersCredits ValidHomeBuyersCredits => HomeSamples.Credits();
}
