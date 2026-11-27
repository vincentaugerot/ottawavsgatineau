using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class QuebecVehicleFeesTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Registration.ShouldBe(ValidRegistration);
        value.RegistrationTax.ShouldBe(ValidRegistrationTax);
        value.RegistrationReductions.ShouldBe(ValidRegistrationReductions);
        value.DriversLicence.ShouldBe(ValidDriversLicence);
        value.InsurancePremium.ShouldBe(ValidInsurancePremium);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_RegistrationReductions()
    {
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, null!, ValidDriversLicence, ValidInsurancePremium));
    }

    [Fact]
    public void Refuses_a_missing_value_in_RegistrationReductions()
    {
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, [default!], ValidDriversLicence, ValidInsurancePremium));
    }

    [Fact]
    public void Refuses_a_missing_or_negative_amount()
    {
        var negative = new Money(-1m);
        Should.Throw<DomainException>(() => Create(null!, ValidRegistrationTax, ValidRegistrationReductions, ValidDriversLicence, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(negative, ValidRegistrationTax, ValidRegistrationReductions, ValidDriversLicence, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(ValidRegistration, negative, ValidRegistrationReductions, ValidDriversLicence, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, ValidRegistrationReductions, negative, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, ValidRegistrationReductions, ValidDriversLicence, negative));
    }

    [Fact]
    public void Refuses_reductions_that_overlap_or_are_out_of_order()
    {
        var first = new RegistrationReduction(new EffectivePeriod(2026, 9, 2027, 8), new Money(50m));
        var overlapping = new RegistrationReduction(new EffectivePeriod(2027, 8, 2027, 12), new Money(10m));

        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, [first, overlapping], ValidDriversLicence, ValidInsurancePremium));
        Should.Throw<DomainException>(() => Create(ValidRegistration, ValidRegistrationTax, [overlapping, first], ValidDriversLicence, ValidInsurancePremium));
    }

    // 50 $ over September 2026 to August 2027: 16.67 $ a car in 2026 (4/12, rounded once a car), 33.33 $ in 2027, none in 2028; with a
    // later reduction of 12 $ from October to December 2027, 33.33 $ + 3 $ = 36.33 $ in 2027; none without reduction.
    [Theory]
    [InlineData(2026, 16.67)]
    [InlineData(2027, 33.33)]
    [InlineData(2028, 0)]
    public void Counts_the_reduction_of_a_car_by_the_months_of_its_period_in_the_year(int year, decimal reduction)
    {
        Valid().RegistrationReductionIn(year).ShouldBe(new Money(reduction));
    }

    [Fact]
    public void Adds_the_share_of_each_reduction_then_rounds_once()
    {
        var later = new RegistrationReduction(new EffectivePeriod(2027, 10, 2027, 12), new Money(12m));

        Create(ValidRegistration, ValidRegistrationTax, [.. ValidRegistrationReductions, later], ValidDriversLicence, ValidInsurancePremium)
            .RegistrationReductionIn(2027).ShouldBe(new Money(36.33m));
        Create(ValidRegistration, ValidRegistrationTax, [], ValidDriversLicence, ValidInsurancePremium).RegistrationReductionIn(2026).ShouldBe(Money.Zero);
    }

    [Fact]
    public void Never_reduces_the_registration_below_zero()
    {
        Create(new Money(10m), ValidRegistrationTax, ValidRegistrationReductions, ValidDriversLicence, ValidInsurancePremium)
            .RegistrationReductionIn(2027).ShouldBe(new Money(10m));
    }

    [Fact]
    public void Gives_the_year_of_a_car_with_its_licence_or_without()
    {
        var car = new Car(10000);

        TransportationSamples.QuebecFees().CarYearOf(2026, car, true, 8m, 1.6m)
            .ShouldBe(new GatineauCarYear(new Money(250m), new Money(90m), new Money(20m), new Money(50m), new Money(1000m), new Money(1280m)));
        TransportationSamples.QuebecFees().CarYearOf(2026, car, false, 8m, 1.6m).DriversLicence.ShouldBe(Money.Zero);
    }

    // A valid QuebecVehicleFees, built anew at each call from the valid value of each field below.
    private static QuebecVehicleFees Valid() => Create(ValidRegistration, ValidRegistrationTax, ValidRegistrationReductions, ValidDriversLicence, ValidInsurancePremium);

    private static QuebecVehicleFees Create(Money registration, Money registrationTax, IEnumerable<RegistrationReduction> registrationReductions, Money driversLicence, Money insurancePremium) =>
        new(registration, registrationTax, registrationReductions, driversLicence, insurancePremium);

    private static Money ValidRegistration => new(247.41m);
    private static Money ValidRegistrationTax => new(90m);
    private static RegistrationReduction[] ValidRegistrationReductions => [new(new EffectivePeriod(2026, 9, 2027, 8), new Money(50m))];
    private static Money ValidDriversLicence => new(50.23m);
    private static Money ValidInsurancePremium => new(1067m);
}
