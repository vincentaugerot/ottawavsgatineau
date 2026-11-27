using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// A car of the household (docs/product/spec.md, section 3; data/reference-cases/README.md, cars): the kilometres it drives in a year,
// telework included, the same on both sides of the river (rule of task 3.12: no source gives the distance of a trip, and a mileage
// computed from the telework days would be an invented value). A passenger car on gasoline, without a record of its driver (task 3.10).
public sealed record Car
{
    // The most kilometres a year of a car that the simulator compares: a bound of the form, not a cited value.
    public const int MaximumAnnualKilometres = 100_000;

    public Car(int annualKilometres)
    {
        if (annualKilometres is < 1 or > MaximumAnnualKilometres)
            throw new DomainException($"The annual mileage of a car, {annualKilometres} km, is not a whole number of kilometres between 1 and {MaximumAnnualKilometres}.");

        AnnualKilometres = annualKilometres;
    }

    public int AnnualKilometres { get; }

    // The gasoline of the year at that consumption, in litres per 100 km, and that price of a litre, taxes included: the kilometres times
    // the consumption over 100 times the price, rounded once to the cent, half up (data/reference-cases/README.md, car.fuel).
    public Money FuelCost(decimal litresPer100Kilometres, decimal pricePerLitre)
    {
        if (litresPer100Kilometres <= 0m)
            throw new DomainException($"The consumption of a car, {litresPer100Kilometres} L/100 km, is not above zero.");
        if (pricePerLitre <= 0m)
            throw new DomainException($"The price of a litre of gasoline, {pricePerLitre} $, is not above zero.");

        return Money.RoundedToCentHalfUp(AnnualKilometres * litresPer100Kilometres / 100m * pricePerLitre);
    }
}
