using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class OntarioVehicleFeesTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.PlateRenewal.ShouldBe(ValidPlateRenewal);
        value.DriversLicenceFee.ShouldBe(ValidDriversLicenceFee);
        value.DriversLicenceValidityYears.ShouldBe(ValidDriversLicenceValidityYears);
        value.InsurancePremium.ShouldBe(ValidInsurancePremium);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidDriversLicenceFee, ValidDriversLicenceValidityYears, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(new Money(-1m), ValidDriversLicenceFee, ValidDriversLicenceValidityYears, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(ValidPlateRenewal, null!, ValidDriversLicenceValidityYears, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(ValidPlateRenewal, new Money(-1m), ValidDriversLicenceValidityYears, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(ValidPlateRenewal, ValidDriversLicenceFee, ValidDriversLicenceValidityYears, null!));
        Should.Throw<DomainException>(() => Create(ValidPlateRenewal, ValidDriversLicenceFee, ValidDriversLicenceValidityYears, new Money(-1m)));
    }

    [Fact]
    public void Refuses_a_licence_valid_less_than_one_year()
    {
        Should.Throw<DomainException>(() => Create(ValidPlateRenewal, ValidDriversLicenceFee, 0, ValidInsurancePremium));
    }

    // 90 $ for five years: 18 $ a year; 100 $ for three years, 33.33 $.
    [Theory]
    [InlineData(90, 5, 18)]
    [InlineData(100, 3, 33.33)]
    public void Spreads_the_licence_over_the_years_it_is_valid(decimal fee, int years, decimal perYear)
    {
        Create(ValidPlateRenewal, new Money(fee), years, ValidInsurancePremium).DriversLicencePerYear.ShouldBe(new Money(perYear));
    }

    [Fact]
    public void Gives_the_year_of_a_car_with_its_licence_or_without()
    {
        var car = new Car(10000);

        TransportationSamples.OntarioFees().CarYearOf(car, true, 8m, 1.5m)
            .ShouldBe(new OttawaCarYear(new Money(10m), new Money(20m), new Money(2000m), new Money(1200m)));
        TransportationSamples.OntarioFees().CarYearOf(car, false, 8m, 1.5m).DriversLicence.ShouldBe(Money.Zero);
    }

    // A valid OntarioVehicleFees, built anew at each call from the valid value of each field below.
    private static OntarioVehicleFees Valid() => Create(ValidPlateRenewal, ValidDriversLicenceFee, ValidDriversLicenceValidityYears, ValidInsurancePremium);

    private static OntarioVehicleFees Create(Money plateRenewal, Money driversLicenceFee, int driversLicenceValidityYears, Money insurancePremium) =>
        new(plateRenewal, driversLicenceFee, driversLicenceValidityYears, insurancePremium);

    private static Money ValidPlateRenewal => Money.Zero;
    private static Money ValidDriversLicenceFee => new(90m);
    private static int ValidDriversLicenceValidityYears => 5;
    private static Money ValidInsurancePremium => new(2218m);
}
