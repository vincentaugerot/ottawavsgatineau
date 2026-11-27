using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class OttawaCarYearTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Registration.ShouldBe(ValidRegistration);
        value.DriversLicence.ShouldBe(ValidDriversLicence);
        value.Insurance.ShouldBe(ValidInsurance);
        value.Fuel.ShouldBe(ValidFuel);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        var negative = new Money(-0.01m);
        Should.Throw<DomainException>(() => Create(null!, ValidDriversLicence, ValidInsurance, ValidFuel));
        Should.Throw<DomainException>(() => Create(negative, ValidDriversLicence, ValidInsurance, ValidFuel));
        Should.Throw<DomainException>(() => Create(ValidRegistration, negative, ValidInsurance, ValidFuel));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidDriversLicence, negative, ValidFuel));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidDriversLicence, ValidInsurance, negative));
    }

    [Fact]
    public void Totals_its_lines()
    {
        Valid().Total.ShouldBe(new Money(4122.12m));
    }

    // A valid OttawaCarYear, built anew at each call from the valid value of each field below.
    private static OttawaCarYear Valid() => Create(ValidRegistration, ValidDriversLicence, ValidInsurance, ValidFuel);

    private static OttawaCarYear Create(Money registration, Money driversLicence, Money insurance, Money fuel) =>
        new(registration, driversLicence, insurance, fuel);

    private static Money ValidRegistration => Money.Zero;
    private static Money ValidDriversLicence => new(18m);
    private static Money ValidInsurance => new(2218m);
    private static Money ValidFuel => new(1886.12m);
}
