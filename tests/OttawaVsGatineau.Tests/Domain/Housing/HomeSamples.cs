using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Housing.HousingSamples;

namespace OttawaVsGatineau.Tests.Domain.Housing;

// The parameters of the house of an owner of the tests (task 5.20), simpler than those of data/ so that each figure is checked by hand.
// A house of 500 000 $ on each side, worth 400 000 $ on the roll of each.
internal static class HomeSamples
{
    public static Home House(bool firstHome = false) => new(Dollars(500_000m), Dollars(500_000m), firstHome);

    // An index of 100 at the valuation date and of 125 today: 500 000 $ is assessed at 400 000 $; 1 % municipal, 0.2 % of education and
    // 200 $ of waste: 4 000 $, 800 $ and 200 $.
    public static OttawaPropertyTax OttawaTax() => new(100m, 125m, new Rate(0.01m), new Rate(0.002m), Dollars(200m));

    // 6 m³ a month at 1 $, then 2 $ for the water, at half for the wastewater.
    public static WaterBlock[] WaterBlocks() => [new WaterBlock(6m, 1m), new WaterBlock(null, 2m)];

    public static WaterBlock[] WastewaterBlocks() => [new WaterBlock(6m, 0.5m), new WaterBlock(null, 1m)];

    // From January to June (181 days of 2026): 0.50 $ a day of each fixed charge and 36.50 $ a year of each annual charge, 1.20 $ a day;
    // from July to December (184 days): twice as much, 2.40 $ a day.
    public static OttawaWaterPeriod FirstHalfOfWater() => new(Months(1, 6), 0.5m, 0.5m, Dollars(36.50m), Dollars(36.50m), WaterBlocks(), WastewaterBlocks());

    public static OttawaWaterPeriod SecondHalfOfWater() => new(Months(7, 12), 1m, 1m, Dollars(73m), Dollars(73m), WaterBlocks(), WastewaterBlocks());

    // 100 litres a person a day: two persons use 6 m³ in a month of 30 days, 6.2 m³ in one of 31 days and 5.6 m³ in February.
    public static OttawaWaterTariff Water() => new([FirstHalfOfWater(), SecondHalfOfWater()], 100m);

    // The bill of two persons in 2026: 181 × 1.20 $ + 184 × 2.40 $ of fixed charges; 7 × 9.60 $ (31 days: 9 $ in the first block, 0.60 $
    // above), 4 × 9 $ and 8.40 $ of consumption.
    public static OttawaWaterBill WaterBillOfTwo() => new(Dollars(658.80m), Dollars(111.60m));

    // 1 % up to 100 000 $, 2 % above, and a refund of at most 2 000 $: 9 000 $ on 500 000 $.
    public static OntarioLandTransferTax LandTransferTax() =>
        new([new TransferTaxBracket(Dollars(100_000m), new Rate(0.01m)), new TransferTaxBracket(null, new Rate(0.02m))], Dollars(2_000m));

    // A comparative factor of 1.25: 500 000 $ is 400 000 $ on the roll; 1 %, 0.1 % and 0.05 %: 4 000 $, 400 $ and 200 $; 150 $ of residual
    // materials.
    public static GatineauPropertyTax GatineauTax() =>
        new(1.25m, 1m, new Rate(0.01m), new Rate(0.001m), new Rate(0.0005m), Dollars(150m));

    // 0.1 % from July 2025 to June 2026, 0.2 % from July 2026 to June 2027, above 25 000 $: 375 000 $ × 0.15 % = 562.50 $.
    public static QuebecSchoolTax SchoolTax() =>
        new(Dollars(25_000m), [new SchoolTaxPeriod(new EffectivePeriod(2025, 7, 2026, 6), new Rate(0.001m)), new SchoolTaxPeriod(new EffectivePeriod(2026, 7, 2027, 6), new Rate(0.002m))]);

    // 1 % up to 100 000 $, 3 % above: 13 000 $ on 500 000 $.
    public static GatineauTransferDuties TransferDuties() =>
        new([new TransferTaxBracket(Dollars(100_000m), new Rate(0.01m)), new TransferTaxBracket(null, new Rate(0.03m))]);

    // All the duties up to 5 000 $, a quarter of the next 3 500 $, less 2.35 % of the base above 750 000 $: 5 875 $ of duties of 13 000 $.
    public static PropertyAccessCredit AccessCredit() =>
        new(Dollars(5_000m), Dollars(3_500m), new Rate(0.25m), Dollars(750_000m), new Rate(0.0235m));

    // 10 000 $ at 15 % at the federal level, 1 500 $, less 16.5 % of it in Quebec, 1 252.50 $; 10 000 $ at 14 % in Quebec, 1 400 $.
    public static HomeBuyersCredits Credits() => new(Dollars(10_000m), new Rate(0.15m), new Rate(0.165m), Dollars(10_000m), new Rate(0.14m));

    // The energy of the house is that of the dwelling of HousingSamples, whose bills are known.
    public static HomeParameters Parameters() =>
        new(Year, OttawaTax(), Water(), OttawaEnergyUse(), LandTransferTax(), GatineauTax(), SchoolTax(), GatineauEnergyUse(), TransferDuties(), AccessCredit(), Credits());

    // The same parameters for 2027, their water rates and their school years moved by a year.
    public static HomeParameters Parameters2027() =>
        new(
            2027, OttawaTax(), new OttawaWaterTariff([new OttawaWaterPeriod(Months(1, 12, 2027), 0.5m, 0.5m, Dollars(36.50m), Dollars(36.50m), WaterBlocks(), WastewaterBlocks())], 100m),
            OttawaEnergyUse(), LandTransferTax(), GatineauTax(), new QuebecSchoolTax(Dollars(25_000m), [new SchoolTaxPeriod(new EffectivePeriod(2026, 7, 2027, 12), new Rate(0.002m))]),
            GatineauEnergyUse(), TransferDuties(), AccessCredit(), Credits());
}
