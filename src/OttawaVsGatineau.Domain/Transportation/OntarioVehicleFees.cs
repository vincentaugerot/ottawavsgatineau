using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// What a car costs in Ontario apart from its gasoline (data/<year>/ontario/vehicle.json, task 3.11): the yearly renewal of the plate of a
// passenger car, the fee of a driver's licence and the years it is valid, and our estimate of the yearly insurance premium of a car
// (docs/methods/assurance-auto.md).
public sealed record OntarioVehicleFees
{
    public OntarioVehicleFees(Money plateRenewal, Money driversLicenceFee, int driversLicenceValidityYears, Money insurancePremium)
    {
        if (plateRenewal is null || plateRenewal < Money.Zero)
            throw new DomainException($"The renewal of the plate of a car in Ontario, {plateRenewal}, is missing or negative.");
        if (driversLicenceFee is null || driversLicenceFee < Money.Zero)
            throw new DomainException($"The fee of a driver's licence in Ontario, {driversLicenceFee}, is missing or negative.");
        if (driversLicenceValidityYears < 1)
            throw new DomainException($"A driver's licence of Ontario is valid {driversLicenceValidityYears} years, not one year at least.");
        if (insurancePremium is null || insurancePremium < Money.Zero)
            throw new DomainException($"The insurance premium of a car in Ontario, {insurancePremium}, is missing or negative.");

        PlateRenewal = plateRenewal;
        DriversLicenceFee = driversLicenceFee;
        DriversLicenceValidityYears = driversLicenceValidityYears;
        InsurancePremium = insurancePremium;
    }

    public Money PlateRenewal { get; }
    public Money DriversLicenceFee { get; }
    public int DriversLicenceValidityYears { get; }
    public Money InsurancePremium { get; }

    // The share of a year of a driver's licence, in an established year: its fee over the years it is valid, rounded once to the cent.
    public Money DriversLicencePerYear => Money.RoundedToCentHalfUp(DriversLicenceFee.Amount / DriversLicenceValidityYears);

    // The year of that car in Ottawa, with a driver's licence or not, at that consumption and that price of a litre.
    public OttawaCarYear CarYearOf(Car car, bool licensed, decimal litresPer100Kilometres, decimal pricePerLitre)
    {
        ArgumentNullException.ThrowIfNull(car);
        return new OttawaCarYear(
            PlateRenewal, licensed ? DriversLicencePerYear : Money.Zero, InsurancePremium, car.FuelCost(litresPer100Kilometres, pricePerLitre));
    }
}
