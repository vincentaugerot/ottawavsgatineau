using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// What the cars of a household of Gatineau cost in a year (data/reference-cases/README.md, car.*): each line the sum, over its cars, of
// the amount of one car, rounded once to the cent; car.total their sum, the reduction taken off. Its trace holds the lines of the cases,
// in their order, without a form, under the identifiers and labels of OttawaCarsCost.
public sealed record GatineauCarsCost
{
    public GatineauCarsCost(IEnumerable<GatineauCarYear> cars)
    {
        if (cars is null)
            throw new DomainException("Cars cannot be missing.");
        if (cars.Contains(default!))
            throw new DomainException("Cars cannot hold a missing value.");
        if (!cars.Any())
            throw new DomainException("What the cars of a household cost needs one car at least.");

        Cars = cars.ToList().AsReadOnly();
    }

    public IReadOnlyList<GatineauCarYear> Cars { get; }

    public Money Registration => Sum(car => car.Registration);
    public Money RegistrationTax => Sum(car => car.RegistrationTax);
    public Money RegistrationReduction => Sum(car => car.RegistrationReduction);
    public Money DriversLicence => Sum(car => car.DriversLicence);
    public Money Insurance => Sum(car => car.Insurance);
    public Money Fuel => Sum(car => car.Fuel);
    public Money Total => Registration + RegistrationTax - RegistrationReduction + DriversLicence + Insurance + Fuel;

    public ComputationTrace Trace => new(
    [
        new ComputationStep(OttawaCarsCost.RegistrationLine, OttawaCarsCost.RegistrationLabel, null, null, Registration),
        new ComputationStep(OttawaCarsCost.RegistrationTaxLine, OttawaCarsCost.RegistrationTaxLabel, null, null, RegistrationTax),
        new ComputationStep(OttawaCarsCost.RegistrationReductionLine, OttawaCarsCost.RegistrationReductionLabel, null, null, RegistrationReduction),
        new ComputationStep(OttawaCarsCost.DriversLicenceLine, OttawaCarsCost.DriversLicenceLabel, null, null, DriversLicence),
        new ComputationStep(OttawaCarsCost.InsuranceLine, OttawaCarsCost.InsuranceLabel, null, null, Insurance),
        new ComputationStep(OttawaCarsCost.FuelLine, OttawaCarsCost.FuelLabel, null, null, Fuel),
        new ComputationStep(OttawaCarsCost.TotalLine, OttawaCarsCost.TotalLabel, null, null, Total),
    ]);

    private Money Sum(Func<GatineauCarYear, Money> line) => Cars.Aggregate(Money.Zero, (total, car) => total + line(car));

    // A record compares a list by reference: GatineauCarsCost compares the elements of its lists, in their order, so that two
    // GatineauCarsCost built from equal lists are equal.
    public bool Equals(GatineauCarsCost? other) =>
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
