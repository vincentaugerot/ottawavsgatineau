using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// What the cars of a household of Ottawa cost in a year (data/reference-cases/README.md, car.*): each line the sum, over its cars, of
// the amount of one car, rounded once to the cent; car.total their sum. Its trace holds the lines of the cases, in their order, without a
// form: the plate, the driver's licences, the insurance, the gasoline, then the total.
public sealed record OttawaCarsCost
{
    public const string RegistrationLine = "car.registration";
    public const string RegistrationTaxLine = "car.registration-tax";
    public const string RegistrationReductionLine = "car.registration-reduction";
    public const string DriversLicenceLine = "car.drivers-licence";
    public const string InsuranceLine = "car.insurance";
    public const string FuelLine = "car.fuel";
    public const string TotalLine = "car.total";

    // The labels of the lines, those of the table of data/reference-cases/README.md before their explanation.
    public const string RegistrationLabel = "Immatriculation des autos du foyer : à Ottawa, le renouvellement de la plaque de l'Ontario ; à Gatineau, l'immatriculation de la SAAQ avec sa contribution d'assurance";
    public const string RegistrationTaxLabel = "Taxe de la Ville de Gatineau sur l'immatriculation des autos";
    public const string RegistrationReductionLabel = "Réduction de l'immatriculation du Québec, comptée au mois de sa période qui tombe dans l'année, retranchée du total";
    public const string DriversLicenceLabel = "Permis de conduire, un par auto, au plus un par adulte";
    public const string InsuranceLabel = "Assurance automobile estimée, la prime moyenne de la province par auto";
    public const string FuelLabel = "Carburant des autos : le kilométrage de chacune, la consommation d'une voiture à essence et le prix du litre";
    public const string TotalLabel = "Auto : ce que les autos du foyer coûtent dans l'année";

    public OttawaCarsCost(IEnumerable<OttawaCarYear> cars)
    {
        if (cars is null)
            throw new DomainException("Cars cannot be missing.");
        if (cars.Contains(default!))
            throw new DomainException("Cars cannot hold a missing value.");
        if (!cars.Any())
            throw new DomainException("What the cars of a household cost needs one car at least.");

        Cars = cars.ToList().AsReadOnly();
    }

    public IReadOnlyList<OttawaCarYear> Cars { get; }

    public Money Registration => Sum(car => car.Registration);
    public Money DriversLicence => Sum(car => car.DriversLicence);
    public Money Insurance => Sum(car => car.Insurance);
    public Money Fuel => Sum(car => car.Fuel);
    public Money Total => Registration + DriversLicence + Insurance + Fuel;

    public ComputationTrace Trace => new(
    [
        new ComputationStep(RegistrationLine, RegistrationLabel, null, null, Registration),
        new ComputationStep(DriversLicenceLine, DriversLicenceLabel, null, null, DriversLicence),
        new ComputationStep(InsuranceLine, InsuranceLabel, null, null, Insurance),
        new ComputationStep(FuelLine, FuelLabel, null, null, Fuel),
        new ComputationStep(TotalLine, TotalLabel, null, null, Total),
    ]);

    private Money Sum(Func<OttawaCarYear, Money> line) => Cars.Aggregate(Money.Zero, (total, car) => total + line(car));

    // A record compares a list by reference: OttawaCarsCost compares the elements of its lists, in their order, so that two
    // OttawaCarsCost built from equal lists are equal.
    public bool Equals(OttawaCarsCost? other) =>
        other is not null
        && Cars.SequenceEqual(other.Cars);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in Cars)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
