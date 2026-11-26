namespace OttawaVsGatineau.Domain.Housing;

// The energy that a rented dwelling uses in a year, in gigajoules, by end use (data/<year>/<city>/energy-use.json, $.apartmentAverage;
// decision 1 of the maintainer of 2026-11-26, task 3.3): the average apartment of the province, every source of energy, the same for
// every number of bedrooms. The heating of the premises and of the water burns natural gas in Ottawa and electricity in Gatineau when
// the rent does not include it; the appliances, the lighting and the cooling always use electricity. A quantity of energy is never
// rounded: only the amounts of a bill are.
public sealed record EnergyUse
{
    // The megajoules of one kilowatt-hour, by the definition of the kWh.
    public const decimal MegajoulesPerKilowattHour = 3.6m;

    public EnergyUse(decimal spaceHeating, decimal waterHeating, decimal appliances, decimal lighting, decimal spaceCooling)
    {
        if (spaceHeating < 0m || waterHeating < 0m || appliances < 0m || lighting < 0m || spaceCooling < 0m)
            throw new DomainException(
                $"The energy use of a dwelling is never negative: {spaceHeating} GJ of space heating, {waterHeating} GJ of water heating, {appliances} GJ of appliances, {lighting} GJ of lighting and {spaceCooling} GJ of space cooling.");

        SpaceHeating = spaceHeating;
        WaterHeating = waterHeating;
        Appliances = appliances;
        Lighting = lighting;
        SpaceCooling = spaceCooling;
    }

    public decimal SpaceHeating { get; }
    public decimal WaterHeating { get; }
    public decimal Appliances { get; }
    public decimal Lighting { get; }
    public decimal SpaceCooling { get; }

    // The gigajoules that the heating of the premises and of the water uses.
    public decimal Heating => SpaceHeating + WaterHeating;

    // The gigajoules that always use electricity: the appliances, the lighting and the cooling.
    public decimal ElectricOnly => Appliances + Lighting + SpaceCooling;

    // The gigajoules of every end use.
    public decimal All => Heating + ElectricOnly;

    // The kilowatt-hours of that many gigajoules: 1 000 MJ each, 3.6 MJ a kWh.
    public static decimal KilowattHoursOf(decimal gigajoules) => gigajoules * 1000m / MegajoulesPerKilowattHour;
}
