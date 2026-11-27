using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// What one car costs a household of Ottawa in a year (data/reference-cases/README.md, car.*): the renewal of its plate, the yearly share
// of the driver's licence that it carries (none for a car beyond the adults of the household), its estimated insurance premium and its
// gasoline, each rounded once to the cent.
public sealed record OttawaCarYear
{
    public OttawaCarYear(Money registration, Money driversLicence, Money insurance, Money fuel)
    {
        foreach (var (amount, name) in new[] { (registration, "registration"), (driversLicence, "driver's licence"), (insurance, "insurance"), (fuel, "fuel") })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {name} of a car in Ottawa, {amount}, is missing or negative.");
        }

        Registration = registration;
        DriversLicence = driversLicence;
        Insurance = insurance;
        Fuel = fuel;
    }

    public Money Registration { get; }
    public Money DriversLicence { get; }
    public Money Insurance { get; }
    public Money Fuel { get; }

    public Money Total => Registration + DriversLicence + Insurance + Fuel;
}
