using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// What a car costs in Gatineau apart from its gasoline (data/<year>/quebec/vehicle.json and gatineau/vehicle.json, task 3.11): the
// registration of a passenger car of the SAAQ with its insurance contribution, in a municipality served by public transit, the tax of
// the City of Gatineau on the registration, the reductions of the registration by period, in their order, the yearly driver's licence of
// the SAAQ without demerit points, and our estimate of the yearly premium of the private insurance of a car, the property damage
// (docs/methods/assurance-auto.md): the bodily injury is paid to the SAAQ with the registration and the licence.
public sealed record QuebecVehicleFees
{
    public QuebecVehicleFees(Money registration, Money registrationTax, IEnumerable<RegistrationReduction> registrationReductions, Money driversLicence, Money insurancePremium)
    {
        if (registrationReductions is null)
            throw new DomainException("RegistrationReductions cannot be missing.");
        if (registrationReductions.Contains(default!))
            throw new DomainException("RegistrationReductions cannot hold a missing value.");
        if (registration is null || registration < Money.Zero)
            throw new DomainException($"The registration of a car in Quebec, {registration}, is missing or negative.");
        if (registrationTax is null || registrationTax < Money.Zero)
            throw new DomainException($"The tax of Gatineau on the registration, {registrationTax}, is missing or negative.");
        if (driversLicence is null || driversLicence < Money.Zero)
            throw new DomainException($"The driver's licence of Quebec, {driversLicence}, is missing or negative.");
        if (insurancePremium is null || insurancePremium < Money.Zero)
            throw new DomainException($"The insurance premium of a car in Gatineau, {insurancePremium}, is missing or negative.");
        var reductions = registrationReductions.ToList();
        for (var index = 1; index < reductions.Count; index++)
        {
            var (previous, next) = (reductions[index - 1].Period, reductions[index].Period);
            if (next.FromYear * 12 + next.FromMonth <= previous.UntilYear * 12 + previous.UntilMonth)
                throw new DomainException(
                    $"The reduction {index} of the registration starts in {next.FromYear}-{next.FromMonth:00}, before the end of the one before, {previous.UntilYear}-{previous.UntilMonth:00}.");
        }

        Registration = registration;
        RegistrationTax = registrationTax;
        RegistrationReductions = reductions.AsReadOnly();
        DriversLicence = driversLicence;
        InsurancePremium = insurancePremium;
    }

    public Money Registration { get; }
    public Money RegistrationTax { get; }
    public IReadOnlyList<RegistrationReduction> RegistrationReductions { get; }
    public Money DriversLicence { get; }
    public Money InsurancePremium { get; }

    // The reduction of the registration of one car in that year: the share of each period in the year, rounded once to the cent, half
    // up, for each car (33.34 $ for two cars in 2026, not 33.33 $); at most the registration it reduces.
    public Money RegistrationReductionIn(int year) =>
        Money.Min(Money.RoundedToCentHalfUp(RegistrationReductions.Sum(reduction => reduction.PerCarIn(year))), Registration);

    // The year of that car in Gatineau, with a driver's licence or not, at that consumption and that price of a litre.
    public GatineauCarYear CarYearOf(int year, Car car, bool licensed, decimal litresPer100Kilometres, decimal pricePerLitre)
    {
        ArgumentNullException.ThrowIfNull(car);
        return new GatineauCarYear(
            Registration,
            RegistrationTax,
            RegistrationReductionIn(year),
            licensed ? DriversLicence : Money.Zero,
            InsurancePremium,
            car.FuelCost(litresPer100Kilometres, pricePerLitre));
    }

    // A record compares a list by reference: QuebecVehicleFees compares the elements of its lists, in their order, so that two
    // QuebecVehicleFees built from equal lists are equal.
    public bool Equals(QuebecVehicleFees? other) =>
        other is not null
        && Equals(Registration, other.Registration)
        && Equals(RegistrationTax, other.RegistrationTax)
        && RegistrationReductions.SequenceEqual(other.RegistrationReductions)
        && Equals(DriversLicence, other.DriversLicence)
        && Equals(InsurancePremium, other.InsurancePremium);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Registration);
        hash.Add(RegistrationTax);
        foreach (var item in RegistrationReductions)
            hash.Add(item);
        hash.Add(DriversLicence);
        hash.Add(InsurancePremium);
        return hash.ToHashCode();
    }
}
