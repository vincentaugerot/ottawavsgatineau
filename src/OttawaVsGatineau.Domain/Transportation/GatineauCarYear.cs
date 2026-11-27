using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// What one car costs a household of Gatineau in a year (data/reference-cases/README.md, car.*): its registration with the insurance
// contribution of the SAAQ, the tax of the City on it, the reduction of the registration counted by the months of its period in the year,
// positive and taken off the total, the driver's licence that it carries (none for a car beyond the adults of the household), its
// estimated insurance premium and its gasoline, each rounded once to the cent.
public sealed record GatineauCarYear
{
    public GatineauCarYear(Money registration, Money registrationTax, Money registrationReduction, Money driversLicence, Money insurance, Money fuel)
    {
        foreach (var (amount, name) in new[]
                 {
                     (registration, "registration"), (registrationTax, "registration tax"), (registrationReduction, "reduction of the registration"),
                     (driversLicence, "driver's licence"), (insurance, "insurance"), (fuel, "fuel"),
                 })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {name} of a car in Gatineau, {amount}, is missing or negative.");
        }

        if (registrationReduction > registration)
            throw new DomainException($"The reduction of the registration of a car, {registrationReduction}, is above the registration it reduces, {registration}.");

        Registration = registration;
        RegistrationTax = registrationTax;
        RegistrationReduction = registrationReduction;
        DriversLicence = driversLicence;
        Insurance = insurance;
        Fuel = fuel;
    }

    public Money Registration { get; }
    public Money RegistrationTax { get; }
    public Money RegistrationReduction { get; }
    public Money DriversLicence { get; }
    public Money Insurance { get; }
    public Money Fuel { get; }

    // Its lines less the reduction.
    public Money Total => Registration + RegistrationTax - RegistrationReduction + DriversLicence + Insurance + Fuel;
}
