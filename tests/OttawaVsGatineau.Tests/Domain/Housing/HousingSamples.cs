using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

// The housing parameters of the tests (task 3.6), simpler than those of data/ so that each figure is checked by hand. Each tariff has
// two periods in 2026, so that every bill reads the prices of the period of each month or day.
internal static class HousingSamples
{
    public const int Year = 2026;

    public static Money Dollars(decimal amount) => new(amount);

    public static EffectivePeriod Months(int from, int until, int year = Year) => new(year, from, year, until);

    public static Neighbourhood Centretown() => new(City.Ottawa, "centretown", "Centretown");

    public static Neighbourhood Kanata() => new(City.Ottawa, "kanata", "Kanata");

    public static Neighbourhood LePlateau() => new(City.Gatineau, "le-plateau", "Le Plateau");

    // 1 000 $ a studio, 1 200 $ one bedroom, 1 500 $ two bedrooms, 1 800 $ three or more in the whole of Ottawa; Centretown publishes the
    // two smallest, Kanata the two largest.
    public static MonthlyRents OttawaAverage() => new(Dollars(1000m), Dollars(1200m), Dollars(1500m), Dollars(1800m));

    public static NeighbourhoodRents CentretownRents() => new(Centretown(), new MonthlyRents(Dollars(1100m), Dollars(1300m), null, null));

    public static NeighbourhoodRents KanataRents() => new(Kanata(), new MonthlyRents(null, null, Dollars(1700m), Dollars(2000m)));

    public static CityRents OttawaRents() => new(City.Ottawa, OttawaAverage(), [CentretownRents(), KanataRents()]);

    // 800 $, 1 000 $, 1 200 $ and 1 400 $ in the whole of Gatineau; Le Plateau publishes all but the studio.
    public static MonthlyRents GatineauAverage() => new(Dollars(800m), Dollars(1000m), Dollars(1200m), Dollars(1400m));

    public static NeighbourhoodRents LePlateauRents() => new(LePlateau(), new MonthlyRents(null, Dollars(1100m), Dollars(1300m), Dollars(1600m)));

    public static CityRents GatineauRents() => new(City.Gatineau, GatineauAverage(), [LePlateauRents()]);

    // Ottawa: 43.2 GJ of electricity alone, 12 000 kWh, 1 000 kWh a month, and 24 GJ of heating, 600 m³ at 40 MJ per m³, 50 m³ a month.
    public static EnergyUse OttawaEnergyUse() => new(18m, 6m, 21.6m, 14.4m, 7.2m);

    // Gatineau: 39.42 GJ of electricity alone, 10 950 kWh, 30 kWh a day, and 65.7 GJ in all, 18 250 kWh, 50 kWh a day.
    public static EnergyUse GatineauEnergyUse() => new(20m, 6.28m, 20m, 12m, 7.42m);

    // 600 kWh a month at 0.10 $ then 0.20 $ from January to June, with a rebate of 10 %, at 0.12 $ then 0.24 $ from July to December,
    // with a rebate of 20 %.
    public static HydroOttawaPeriod FirstHalf() => new(Months(1, 6), 600m, 0.10m, 0.20m, new Rate(0.10m));

    public static HydroOttawaPeriod SecondHalf() => new(Months(7, 12), 600m, 0.12m, 0.24m, new Rate(0.20m));

    // 31.50 $ a month (30 $, 1 $ and 0.50 $) and 0.010 $ per kWh.
    public static HydroOttawaDelivery Delivery() => new(Dollars(30m), Dollars(1m), Dollars(0.50m), 0.002m, 0.001m, 0.001m, 0.004m, 0.002m);

    // 0.25 $ a month and 0.005 $ per kWh.
    public static HydroOttawaRegulatory Regulatory() => new(0.003m, 0.001m, 0.001m, Dollars(0.25m));

    // A total loss factor of 1.05.
    public static HydroOttawaTariff HydroOttawa() => new([FirstHalf(), SecondHalf()], Delivery(), Regulatory(), 1.05m);

    // The bill of 12 000 kWh in 2026 at 13 % of HST: 6 × 140 $ + 6 × 168 $ of energy, 6 × 48.50 $ + 6 × 49.90 $ of delivery
    // (31.50 $ + 10 $ + 5 % of the energy), 12 × 5.25 $ of regulatory charges, 6 × 10 % × 193.75 $ + 6 × 20 % × 223.15 $ of rebate, and
    // 13 % of the 2 117.37 $ left.
    public static HydroOttawaBill OttawaElectricityBill() => new(Dollars(1848m), Dollars(590.40m), Dollars(63m), Dollars(384.03m), Dollars(275.26m));

    // 40 kWh a day in the first block; 0.40 $ a day, 0.06 $ and 0.10 $ per kWh from January to March (90 days), 0.50 $ a day, 0.07 $ and
    // 0.11 $ from April to December (275 days).
    public static HydroQuebecPeriod Winter() => new(Months(1, 3), 0.40m, 0.06m, 0.10m);

    public static HydroQuebecPeriod RestOfYear() => new(Months(4, 12), 0.50m, 0.07m, 0.11m);

    public static HydroQuebecTariff HydroQuebec() => new(40m, [Winter(), RestOfYear()]);

    // The bill of 30 kWh a day, all in the first block: 173.50 $ of access fee, 739.50 $ of energy, 5 % and 9.975 % of the 913 $.
    public static HydroQuebecBill HydroQuebecBillOfElectricityAlone() => new(Dollars(173.50m), Dollars(739.50m), Dollars(0m), Dollars(45.65m), Dollars(91.07m));

    // The bill of 50 kWh a day: 173.50 $ of access fee, 986 $ in the first block, 392.50 $ above it, 5 % and 9.975 % of the 1 552 $.
    public static HydroQuebecBill HydroQuebecBillWithHeating() => new(Dollars(173.50m), Dollars(986m), Dollars(392.50m), Dollars(77.60m), Dollars(154.81m));

    // 0.10 $ per m³ up to 30 m³ a month, then 0.05 $.
    public static GasDeliveryBlock[] Blocks() => [new GasDeliveryBlock(30m, 0.10m), new GasDeliveryBlock(null, 0.05m)];

    // 25 $ a month, 0.04 $ of transportation, 0.20 $ of gas supply and -0.02 $ of adjustment per m³ from January to March, then 26 $ a
    // month and 0.01 $ of adjustment from April to December.
    public static EnbridgePeriod FirstQuarter() => new(Months(1, 3), Dollars(25m), Blocks(), 0.04m, 0.20m, -0.02m);

    public static EnbridgePeriod LaterQuarters() => new(Months(4, 12), Dollars(26m), Blocks(), 0.04m, 0.20m, 0.01m);

    public static EnbridgeTariff Enbridge() => new([FirstQuarter(), LaterQuarters()], 40m);

    // The bill of 24 GJ, 50 m³ a month: 3 × 25 $ + 9 × 26 $ of customer charges, 12 × 4 $ of delivery (30 m³ at 0.10 $, 20 m³ at
    // 0.05 $), 12 × 2 $ of transportation, 12 × 10 $ of gas supply, 3 × -1 $ + 9 × 0.50 $ of adjustment, and 13 % of the 502.50 $.
    public static NaturalGasBill EnbridgeBill() => new(Dollars(309m), Dollars(48m), Dollars(24m), Dollars(120m), Dollars(1.50m), Dollars(65.33m));

    public static Rate Gst() => new(0.05m);

    public static Rate Hst() => new(0.13m);

    public static Rate Qst() => new(0.09975m);

    public static HousingParameters Parameters() =>
        new(Year, OttawaRents(), GatineauRents(), OttawaEnergyUse(), GatineauEnergyUse(), HydroOttawa(), HydroQuebec(), Enbridge(), Gst(), Hst(), Qst(), HomeSamples.Parameters());

    public static Dwelling Dwelling(Bedrooms bedrooms = Bedrooms.OneBedroom, string? ottawa = null, string? gatineau = null, bool heatingIncluded = false) =>
        new(bedrooms, ottawa, gatineau, heatingIncluded);
}
