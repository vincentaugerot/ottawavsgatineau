using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class GatineauCarYearTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Registration.ShouldBe(ValidRegistration);
        value.RegistrationTax.ShouldBe(ValidRegistrationTax);
        value.RegistrationReduction.ShouldBe(ValidRegistrationReduction);
        value.DriversLicence.ShouldBe(ValidDriversLicence);
        value.Insurance.ShouldBe(ValidInsurance);
        value.Fuel.ShouldBe(ValidFuel);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        var negative = new Money(-0.01m);
        Should.Throw<DomainException>(() => Create(null!, ValidRegistrationTax, ValidRegistrationReduction, ValidDriversLicence, ValidInsurance, ValidFuel));
        Should.Throw<DomainException>(() => Create(negative, ValidRegistrationTax, ValidRegistrationReduction, ValidDriversLicence, ValidInsurance, ValidFuel));
        Should.Throw<DomainException>(() => Create(ValidRegistration, negative, ValidRegistrationReduction, ValidDriversLicence, ValidInsurance, ValidFuel));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, negative, ValidDriversLicence, ValidInsurance, ValidFuel));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, ValidRegistrationReduction, negative, ValidInsurance, ValidFuel));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, ValidRegistrationReduction, ValidDriversLicence, negative, ValidFuel));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, ValidRegistrationReduction, ValidDriversLicence, ValidInsurance, negative));
    }

    [Fact]
    public void Refuses_a_reduction_above_the_registration()
    {
        Should.Throw<DomainException>(() => Create(new Money(10m), ValidRegistrationTax, new Money(10.01m), ValidDriversLicence, ValidInsurance, ValidFuel));
    }

    // 247.41 + 90 - 16.67 + 50.23 + 1 067 + 1 966.97 = 3 404.94 $.
    [Fact]
    public void Totals_its_lines_the_reduction_taken_off()
    {
        Valid().Total.ShouldBe(new Money(3404.94m));
    }

    // A valid GatineauCarYear, built anew at each call from the valid value of each field below.
    private static GatineauCarYear Valid() => Create(ValidRegistration, ValidRegistrationTax, ValidRegistrationReduction, ValidDriversLicence, ValidInsurance, ValidFuel);

    private static GatineauCarYear Create(Money registration, Money registrationTax, Money registrationReduction, Money driversLicence, Money insurance, Money fuel) =>
        new(registration, registrationTax, registrationReduction, driversLicence, insurance, fuel);

    private static Money ValidRegistration => new(247.41m);
    private static Money ValidRegistrationTax => new(90m);
    private static Money ValidRegistrationReduction => new(16.67m);
    private static Money ValidDriversLicence => new(50.23m);
    private static Money ValidInsurance => new(1067m);
    private static Money ValidFuel => new(1966.97m);
}
