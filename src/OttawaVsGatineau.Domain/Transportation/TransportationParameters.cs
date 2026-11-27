using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// The parameters of the transportation of a year (tasks 3.11 and 3.12, translated by TransportationReference): what a car costs in
// Ontario and in Quebec apart from its gasoline, the consumption of a passenger car on gasoline (the same on both sides, decision 2 of the
// maintainer of 2026-11-26), the price of a litre of gasoline in Ottawa and in Gatineau, taxes included, and the adult fares of OC
// Transpo and of the STO, whose periods cover every month of the year.
public sealed record TransportationParameters
{
    public TransportationParameters(int year, OntarioVehicleFees ontarioVehicle, QuebecVehicleFees quebecVehicle, decimal fuelConsumptionLitresPer100Kilometres, decimal ottawaGasolinePricePerLitre, decimal gatineauGasolinePricePerLitre, TransitNetwork ottawaTransit, TransitNetwork gatineauTransit)
    {
        if (year is < 1 or > 9999)
            throw new DomainException($"The year {year} of the parameters of the transportation is not a year of the calendar.");
        if (fuelConsumptionLitresPer100Kilometres <= 0m)
            throw new DomainException($"The consumption of a car, {fuelConsumptionLitresPer100Kilometres} L/100 km, is not above zero.");
        if (ottawaGasolinePricePerLitre <= 0m)
            throw new DomainException($"The price of a litre of gasoline in Ottawa, {ottawaGasolinePricePerLitre} $, is not above zero.");
        if (gatineauGasolinePricePerLitre <= 0m)
            throw new DomainException($"The price of a litre of gasoline in Gatineau, {gatineauGasolinePricePerLitre} $, is not above zero.");
        if (ottawaTransit is null || !ottawaTransit.Covers(year))
            throw new DomainException($"The fares of OC Transpo are missing or their periods do not cover every month of {year}.");
        if (gatineauTransit is null || !gatineauTransit.Covers(year))
            throw new DomainException($"The fares of the STO are missing or their periods do not cover every month of {year}.");

        Year = year;
        OntarioVehicle = ontarioVehicle ?? throw new DomainException("The parameters of the transportation need what a car costs in Ontario.");
        QuebecVehicle = quebecVehicle ?? throw new DomainException("The parameters of the transportation need what a car costs in Quebec.");
        FuelConsumptionLitresPer100Kilometres = fuelConsumptionLitresPer100Kilometres;
        OttawaGasolinePricePerLitre = ottawaGasolinePricePerLitre;
        GatineauGasolinePricePerLitre = gatineauGasolinePricePerLitre;
        OttawaTransit = ottawaTransit;
        GatineauTransit = gatineauTransit;
    }

    public int Year { get; }
    public OntarioVehicleFees OntarioVehicle { get; }
    public QuebecVehicleFees QuebecVehicle { get; }
    public decimal FuelConsumptionLitresPer100Kilometres { get; }
    public decimal OttawaGasolinePricePerLitre { get; }
    public decimal GatineauGasolinePricePerLitre { get; }
    public TransitNetwork OttawaTransit { get; }
    public TransitNetwork GatineauTransit { get; }

    // What those cars of a household of that many adults cost in Ottawa: each car computed apart, a driver's licence per car, at most
    // one per adult (decision 4 of the maintainer of 2026-11-26).
    public OttawaCarsCost OttawaCars(IReadOnlyList<Car> cars, int adults) =>
        new(Checked(cars, adults).Select((car, index) => OntarioVehicle.CarYearOf(car, index < adults, FuelConsumptionLitresPer100Kilometres, OttawaGasolinePricePerLitre)));

    // What those cars of a household of that many adults cost in Gatineau, the same way.
    public GatineauCarsCost GatineauCars(IReadOnlyList<Car> cars, int adults) =>
        new(Checked(cars, adults).Select((car, index) => QuebecVehicle.CarYearOf(Year, car, index < adults, FuelConsumptionLitresPer100Kilometres, GatineauGasolinePricePerLitre)));

    // What public transit costs in a year an adult of Ottawa who goes to work that way, its office on its side or across the river.
    public AdultTransitCost OttawaTransitOf(TransitCommute commute, bool acrossTheRiver) => TransitOf(OttawaTransit, GatineauTransit, commute, acrossTheRiver);

    // What public transit costs in a year an adult of Gatineau who goes to work that way, its office on its side or across the river.
    public AdultTransitCost GatineauTransitOf(TransitCommute commute, bool acrossTheRiver) => TransitOf(GatineauTransit, OttawaTransit, commute, acrossTheRiver);

    // Twelve passes of the network of its side, and its fares: all to its network, or half to each network across the river, a round
    // trip paying one fare at the network of each side (data/reference-cases/README.md, transit.fares), rounded once to the cent.
    private AdultTransitCost TransitOf(TransitNetwork home, TransitNetwork other, TransitCommute commute, bool acrossTheRiver)
    {
        ArgumentNullException.ThrowIfNull(commute);
        var trips = commute.TripsPerYear;
        var fares = acrossTheRiver ? home.FaresIn(Year, trips / 2) + other.FaresIn(Year, trips / 2) : home.FaresIn(Year, trips);
        return new AdultTransitCost(home.PassesIn(Year), Money.RoundedToCentHalfUp(fares));
    }

    private static IReadOnlyList<Car> Checked(IReadOnlyList<Car> cars, int adults)
    {
        if (cars is null || cars.Count == 0 || cars.Any(car => car is null))
            throw new DomainException("What the cars of a household cost needs its cars, one at least.");
        if (adults is < 1 or > 2)
            throw new DomainException($"A household has one or two adults, not {adults}.");
        return cars;
    }
}
