using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Housing;

// The translation of the files of the housing (format in data/README.md, tasks 3.2 and 3.3) into the parameters of the housing of the
// domain, for every year whose ten files exist, once, when the application starts (AddHousingModule, AddSingletonBuiltAtStart): the
// rents of each city (data/<year>/ottawa/rent.json, data/<year>/gatineau/rent.json), the energy that a dwelling uses on each side
// (energy-use.json), the tariffs of Hydro Ottawa (ottawa/electricity.json), of rate D of Hydro-Québec (gatineau/electricity.json) and of
// rate 1 of Enbridge Gas (ottawa/natural-gas.json), and the rates of the GST, the HST and the QST of their bills (federal, ontario and
// quebec sales-tax.json). Every error of every file at once in a ReferenceDataException, each naming the file and the path at fault, a
// rule between values at the path of their group, periods that do not cover the year included. A year without one of the ten files
// has no parameters: asking for them throws a KeyNotFoundException that names the file. It keeps the cited values that it reads, by the
// line that reads them, which give the confidence of the lines "Loyer" and "Électricité et chauffage": each rent on its own, with the
// reliability grade of the SCHL that ends its quote.
public sealed partial class HousingReference
{
    public const string RentSubject = "rent";
    public const string ElectricitySubject = "electricity";
    public const string NaturalGasSubject = "natural-gas";
    public const string EnergyUseSubject = "energy-use";
    public const string SalesTaxSubject = "sales-tax";

    public const string CityAverage = "$.cityAverage";
    public const string Neighbourhoods = "$.neighbourhoods";

    // The key of each number of bedrooms in a rent file, in the order of the enumeration.
    public static readonly IReadOnlyList<string> BedroomKeys = ["studio", "oneBedroom", "twoBedrooms", "threeBedroomsOrMore"];

    public const string Periods = "$.periods";

    public const string OttawaDelivery = "$.delivery";
    public const string MonthlyServiceCharge = "$.delivery.monthlyServiceCharge";
    public const string MonthlyGroupTwoDeferralRider = "$.delivery.monthlyGroupTwoDeferralRider";
    public const string MonthlySmartMeteringEntityCharge = "$.delivery.monthlySmartMeteringEntityCharge";
    public const string LowVoltageRate = "$.delivery.lowVoltageRate";
    public const string GroupOneDeferralRider = "$.delivery.groupOneDeferralRider";
    public const string CapacityBasedRecoveryRider = "$.delivery.capacityBasedRecoveryRider";
    public const string NetworkServiceRate = "$.delivery.networkServiceRate";
    public const string ConnectionServiceRate = "$.delivery.connectionServiceRate";
    public const string OttawaRegulatory = "$.regulatory";
    public const string WholesaleMarketServiceRate = "$.regulatory.wholesaleMarketServiceRate";
    public const string CapacityBasedRecoveryRate = "$.regulatory.capacityBasedRecoveryRate";
    public const string RuralRemoteRateProtectionRate = "$.regulatory.ruralRemoteRateProtectionRate";
    public const string MonthlyStandardSupplyServiceCharge = "$.regulatory.monthlyStandardSupplyServiceCharge";
    public const string TotalLossFactor = "$.totalLossFactor";

    public const string FirstBlockDailyKwh = "$.firstBlockDailyKwh";

    public const string HeatingValue = "$.heatingValueMegajoulesPerCubicMetre";

    public const string ApartmentAverage = "$.apartmentAverage";
    public const string SpaceHeating = "$.apartmentAverage.spaceHeating";
    public const string WaterHeating = "$.apartmentAverage.waterHeating";
    public const string Appliances = "$.apartmentAverage.appliances";
    public const string Lighting = "$.apartmentAverage.lighting";
    public const string SpaceCooling = "$.apartmentAverage.spaceCooling";

    public const string GstRate = "$.gstRate";
    public const string HstRate = "$.hstRate";
    public const string QstRate = "$.qstRate";

    private readonly IReadOnlyDictionary<int, Translation> _years;

    private HousingReference(IReadOnlyDictionary<int, Translation> years) => _years = years;

    // The years whose ten files of the housing exist, ascending.
    public IReadOnlyList<int> Years => [.. _years.Keys.Order()];

    public HousingParameters Parameters(int year) => Find(year).Parameters;

    // Each rent of the year that the files publish, with its city, its neighbourhood (null for the average of the city), its number of
    // bedrooms and its reliability grade, which give the confidence and the assumption of the line "Loyer".
    public IReadOnlyList<RentValue> Rents(int year) => Find(year).Rents;

    // The cited values that the electricity of a dwelling of Ottawa reads: the tariff of Hydro Ottawa, the energy of the appliances, the
    // lighting and the cooling, and the rate of the HST.
    public IReadOnlyList<CitedValue> OttawaElectricityValues(int year) => Find(year).OttawaElectricityValues;

    // The cited values that the natural gas of a dwelling of Ottawa whose rent does not include the heating adds: rate 1 of Enbridge
    // Gas, the energy of the heating of the premises and of the water, and the rate of the HST.
    public IReadOnlyList<CitedValue> OttawaNaturalGasValues(int year) => Find(year).OttawaNaturalGasValues;

    // The cited values that the electricity of a dwelling of Gatineau reads: rate D of Hydro-Québec, the energy of the appliances, the
    // lighting and the cooling, and the rates of the GST and the QST.
    public IReadOnlyList<CitedValue> GatineauElectricityValues(int year) => Find(year).GatineauElectricityValues;

    // The cited values that the heating of a dwelling of Gatineau whose rent does not include it adds: the energy of the heating of the
    // premises and of the water, in electricity.
    public IReadOnlyList<CitedValue> GatineauHeatingValues(int year) => Find(year).GatineauHeatingValues;

    // The JSON path of the rent of that number of bedrooms in the neighbourhood of that key, or of the city without one.
    public static string RentPath(string? key, Bedrooms bedrooms) =>
        $"{(key is null ? CityAverage : $"{Neighbourhoods}.{key}")}.{BedroomKeys[(int)bedrooms - 1]}";

    public static HousingReference From(ReferenceCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var errors = new List<string>();
        var years = new Dictionary<int, Translation>();
        foreach (var year in catalog.Years)
        {
            if (Files(catalog, year) is not { } files)
                continue;

            try
            {
                years.Add(year, Translate(files));
            }
            catch (ReferenceDataException exception)
            {
                errors.AddRange(exception.Errors);
            }
        }

        return errors.Count == 0 ? new HousingReference(years) : throw new ReferenceDataException(errors);
    }

    // The parameters of the year of the ten files, each read on its own so that the errors of all of them come at once.
    public static HousingParameters Parameters(HousingFiles files) => Read(files).Parameters;

    private static (HousingParameters Parameters, Readers Readers) Read(HousingFiles files)
    {
        ArgumentNullException.ThrowIfNull(files);
        files.Check();

        var readers = new Readers(files);
        var year = files.OttawaRent.Year;
        var ottawaRents = ReadRents(readers.OttawaRent, files.OttawaRent, City.Ottawa);
        var gatineauRents = ReadRents(readers.GatineauRent, files.GatineauRent, City.Gatineau);
        var ottawaUse = ReadEnergyUse(readers.OttawaEnergyUse);
        var gatineauUse = ReadEnergyUse(readers.GatineauEnergyUse);
        var ottawaElectricity = ReadHydroOttawa(readers.OttawaElectricity, year);
        var gatineauElectricity = ReadHydroQuebec(readers.GatineauElectricity, year);
        var naturalGas = ReadEnbridge(readers.OttawaNaturalGas, files.OttawaNaturalGas, year);
        var gst = readers.FederalSalesTax.Rate(GstRate);
        var hst = readers.OntarioSalesTax.Rate(HstRate);
        var qst = readers.QuebecSalesTax.Rate(QstRate);

        var others = readers.All.Skip(1).SelectMany(reader => reader.Errors).ToArray();
        if (others.Length > 0)
            throw new ReferenceDataException([.. readers.OttawaRent.Errors, .. others]);

        var parameters = readers.OttawaRent.Build("$", () => new HousingParameters(
            year, ottawaRents!, gatineauRents!, ottawaUse!, gatineauUse!, ottawaElectricity!, gatineauElectricity!, naturalGas!, gst!, hst!, qst!));
        return (readers.OttawaRent.Result(parameters), readers);
    }

    private static CityRents? ReadRents(ReferenceReader reader, ReferenceDocument document, City city)
    {
        var average = ReadMonthlyRents(reader, document, CityAverage);
        var keys = document.Values
            .Select(value => NeighbourhoodPath().Match(value.Path))
            .Where(match => match.Success)
            .Select(match => match.Groups["key"].Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var neighbourhoods = keys
            .Select(key =>
            {
                var group = $"{Neighbourhoods}.{key}";
                var rents = ReadMonthlyRents(reader, document, group);
                var code = HousingNames.CodeOf(key);
                return reader.Build(group, () => new NeighbourhoodRents(
                    new Neighbourhood(
                        city,
                        code,
                        HousingNames.DisplayNameOf(city, code)
                            ?? throw new Domain.DomainException($"The neighbourhood {code} of {city} has no name to show in HousingNames.")),
                    rents!));
            })
            .ToArray();
        return reader.Build("$", () => new CityRents(city, average!, neighbourhoods.Select(rents => rents!)));
    }

    // The rents of a group, its four numbers of bedrooms: a rent that the file does not write is a cell that the SCHL suppresses.
    private static MonthlyRents? ReadMonthlyRents(ReferenceReader reader, ReferenceDocument document, string group)
    {
        var rents = BedroomKeys.Select(key => document.FindValue($"{group}.{key}") is null ? null : reader.Money($"{group}.{key}")).ToArray();
        return reader.Build(group, () => new MonthlyRents(rents[0], rents[1], rents[2], rents[3]));
    }

    private static EnergyUse? ReadEnergyUse(ReferenceReader reader)
    {
        var spaceHeating = reader.Number(SpaceHeating);
        var waterHeating = reader.Number(WaterHeating);
        var appliances = reader.Number(Appliances);
        var lighting = reader.Number(Lighting);
        var spaceCooling = reader.Number(SpaceCooling);
        return reader.Build(ApartmentAverage, () => new EnergyUse(spaceHeating!.Value, waterHeating!.Value, appliances!.Value, lighting!.Value, spaceCooling!.Value));
    }

    private static HydroOttawaTariff? ReadHydroOttawa(ReferenceReader reader, int year)
    {
        var periods = Enumerable.Range(0, reader.Count(Periods))
            .Select(index =>
            {
                var group = $"{Periods}[{index}]";
                var period = ReadPeriod(reader, group);
                var threshold = reader.Number($"{group}.tierOneThreshold");
                var tierOne = reader.Number($"{group}.tierOnePrice");
                var tierTwo = reader.Number($"{group}.tierTwoPrice");
                var rebate = reader.Rate($"{group}.ontarioElectricityRebateRate");
                return reader.Build(group, () => new HydroOttawaPeriod(period!, threshold!.Value, tierOne!.Value, tierTwo!.Value, rebate!));
            })
            .ToArray();

        var serviceCharge = reader.Money(MonthlyServiceCharge);
        var groupTwo = reader.Money(MonthlyGroupTwoDeferralRider);
        var smartMetering = reader.Money(MonthlySmartMeteringEntityCharge);
        var lowVoltage = reader.Number(LowVoltageRate);
        var groupOne = reader.Number(GroupOneDeferralRider);
        var capacityRider = reader.Number(CapacityBasedRecoveryRider);
        var network = reader.Number(NetworkServiceRate);
        var connection = reader.Number(ConnectionServiceRate);
        var delivery = reader.Build(OttawaDelivery, () => new HydroOttawaDelivery(
            serviceCharge!, groupTwo!, smartMetering!, lowVoltage!.Value, groupOne!.Value, capacityRider!.Value, network!.Value, connection!.Value));

        var wholesale = reader.Number(WholesaleMarketServiceRate);
        var capacity = reader.Number(CapacityBasedRecoveryRate);
        var rural = reader.Number(RuralRemoteRateProtectionRate);
        var standardSupply = reader.Money(MonthlyStandardSupplyServiceCharge);
        var regulatory = reader.Build(OttawaRegulatory, () => new HydroOttawaRegulatory(wholesale!.Value, capacity!.Value, rural!.Value, standardSupply!));

        var lossFactor = reader.Number(TotalLossFactor);
        var tariff = reader.Build(Periods, () => new HydroOttawaTariff(periods.Select(period => period!), delivery!, regulatory!, lossFactor!.Value));
        return reader.Build(Periods, () => Covering(tariff!, tariff!.Covers(year), year));
    }

    private static HydroQuebecTariff? ReadHydroQuebec(ReferenceReader reader, int year)
    {
        var firstBlock = reader.Number(FirstBlockDailyKwh);
        var periods = Enumerable.Range(0, reader.Count(Periods))
            .Select(index =>
            {
                var group = $"{Periods}[{index}]";
                var period = ReadPeriod(reader, group);
                var access = reader.Number($"{group}.dailyAccessFee");
                var first = reader.Number($"{group}.firstBlockPrice");
                var remaining = reader.Number($"{group}.remainingPrice");
                return reader.Build(group, () => new HydroQuebecPeriod(period!, access!.Value, first!.Value, remaining!.Value));
            })
            .ToArray();
        var tariff = reader.Build(Periods, () => new HydroQuebecTariff(firstBlock!.Value, periods.Select(period => period!)));
        return reader.Build(Periods, () => Covering(tariff!, tariff!.Covers(year), year));
    }

    private static EnbridgeTariff? ReadEnbridge(ReferenceReader reader, ReferenceDocument document, int year)
    {
        var periods = Enumerable.Range(0, reader.Count(Periods))
            .Select(index =>
            {
                var group = $"{Periods}[{index}]";
                var period = ReadPeriod(reader, group);
                var customer = reader.Money($"{group}.monthlyCustomerCharge");
                var blocks = Enumerable.Range(0, reader.Count($"{group}.deliveryBlocks"))
                    .Select(block =>
                    {
                        var path = $"{group}.deliveryBlocks[{block}]";
                        var upTo = document.FindValue($"{path}.upTo") is null ? null : reader.Number($"{path}.upTo");
                        var price = reader.Number($"{path}.price");
                        return reader.Build(path, () => new GasDeliveryBlock(upTo, price!.Value));
                    })
                    .ToArray();
                var transportation = reader.Number($"{group}.transportationCharge");
                var commodity = reader.Number($"{group}.commodityCharge");
                var adjustment = reader.Number($"{group}.costAdjustment");
                return reader.Build(group, () => new EnbridgePeriod(
                    period!, customer!, blocks.Select(block => block!), transportation!.Value, commodity!.Value, adjustment!.Value));
            })
            .ToArray();
        var heatingValue = reader.Number(HeatingValue);
        var tariff = reader.Build(Periods, () => new EnbridgeTariff(periods.Select(period => period!), heatingValue!.Value));
        return reader.Build(Periods, () => Covering(tariff!, tariff!.Covers(year), year));
    }

    private static EffectivePeriod? ReadPeriod(ReferenceReader reader, string group)
    {
        var fromYear = reader.Number($"{group}.effectiveFrom.year");
        var fromMonth = reader.Number($"{group}.effectiveFrom.month");
        var untilYear = reader.Number($"{group}.effectiveUntil.year");
        var untilMonth = reader.Number($"{group}.effectiveUntil.month");
        return reader.Build(group, () => new EffectivePeriod(
            WholeNumber(fromYear!.Value, $"{group}.effectiveFrom.year"),
            WholeNumber(fromMonth!.Value, $"{group}.effectiveFrom.month"),
            WholeNumber(untilYear!.Value, $"{group}.effectiveUntil.year"),
            WholeNumber(untilMonth!.Value, $"{group}.effectiveUntil.month")));
    }

    // A tariff whose periods cover every month of the year of its file, refused otherwise.
    private static T Covering<T>(T tariff, bool covers, int year) =>
        covers ? tariff : throw new Domain.DomainException($"the periods of effect do not cover every month of {year}.");

    private static Translation Translate(HousingFiles files)
    {
        var (parameters, readers) = Read(files);
        CitedValue[] Values(IEnumerable<ReferenceValue> read, params string[] paths) =>
            [.. read.Where(value => paths.Length == 0 || paths.Contains(value.Path)).Select(value => value.Value)];

        RentValue[] RentsOf(IEnumerable<ReferenceValue> read, City city, string file) =>
        [
            .. read.Select(value =>
            {
                var match = RentValuePath().Match(value.Path);
                var key = match.Groups["key"].Success ? match.Groups["key"].Value : null;
                var bedrooms = (Bedrooms)(BedroomKeys.ToList().IndexOf(match.Groups["bedrooms"].Value) + 1);
                return new RentValue(city, key is null ? null : HousingNames.CodeOf(key), bedrooms, GradeOf(value.Value.Citation.Quote, $"{file}: {value.Path}.citation.quote"), value.Value);
            }),
        ];

        return new Translation(
            parameters,
            [.. RentsOf(readers.OttawaRentRead, City.Ottawa, files.OttawaRent.File), .. RentsOf(readers.GatineauRentRead, City.Gatineau, files.GatineauRent.File)],
            [.. Values(readers.OttawaElectricityRead), .. Values(readers.OttawaEnergyUseRead, Appliances, Lighting, SpaceCooling), .. Values(readers.OntarioSalesTaxRead)],
            [.. Values(readers.OttawaNaturalGasRead), .. Values(readers.OttawaEnergyUseRead, SpaceHeating, WaterHeating), .. Values(readers.OntarioSalesTaxRead)],
            [
                .. Values(readers.GatineauElectricityRead), .. Values(readers.GatineauEnergyUseRead, Appliances, Lighting, SpaceCooling),
                .. Values(readers.FederalSalesTaxRead), .. Values(readers.QuebecSalesTaxRead),
            ],
            Values(readers.GatineauEnergyUseRead, SpaceHeating, WaterHeating));
    }

    // The reliability grade of the SCHL that ends the quote of a rent, a to d (data/README.md, "Loyers et quartiers").
    private static string GradeOf(string quote, string where) =>
        Grade().Match(quote) is { Success: true } match
            ? match.Groups["grade"].Value
            : throw new ReferenceDataException([$"{where}: '{quote}' does not end with the reliability grade of the rent, a to d."]);

    private static HousingFiles? Files(ReferenceCatalog catalog, int year) =>
        catalog.FindDocument(year, Jurisdiction.Ottawa, RentSubject) is { } ottawaRent
        && catalog.FindDocument(year, Jurisdiction.Gatineau, RentSubject) is { } gatineauRent
        && catalog.FindDocument(year, Jurisdiction.Ottawa, EnergyUseSubject) is { } ottawaUse
        && catalog.FindDocument(year, Jurisdiction.Gatineau, EnergyUseSubject) is { } gatineauUse
        && catalog.FindDocument(year, Jurisdiction.Ottawa, ElectricitySubject) is { } ottawaElectricity
        && catalog.FindDocument(year, Jurisdiction.Gatineau, ElectricitySubject) is { } gatineauElectricity
        && catalog.FindDocument(year, Jurisdiction.Ottawa, NaturalGasSubject) is { } naturalGas
        && catalog.FindDocument(year, Jurisdiction.Federal, SalesTaxSubject) is { } federalSalesTax
        && catalog.FindDocument(year, Jurisdiction.Ontario, SalesTaxSubject) is { } ontarioSalesTax
        && catalog.FindDocument(year, Jurisdiction.Quebec, SalesTaxSubject) is { } quebecSalesTax
            ? new HousingFiles(ottawaRent, gatineauRent, ottawaUse, gatineauUse, ottawaElectricity, gatineauElectricity, naturalGas, federalSalesTax, ontarioSalesTax, quebecSalesTax)
            : null;

    // A count that the file writes as a number, such as a month, refused unless it is whole.
    private static int WholeNumber(decimal value, string path) =>
        value == decimal.Truncate(value) && value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : throw new Domain.DomainException($"{path} is {value}, not a whole number.");

    private Translation Find(int year) =>
        _years.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Ottawa, RentSubject)}: no housing parameters (the ten files of the housing of the year are needed).");

    [GeneratedRegex(@"^\$\.neighbourhoods\.(?<key>[A-Za-z0-9]+)\.[A-Za-z]+$", RegexOptions.CultureInvariant)]
    private static partial Regex NeighbourhoodPath();

    [GeneratedRegex(@"^\$\.(?:cityAverage|neighbourhoods\.(?<key>[A-Za-z0-9]+))\.(?<bedrooms>[A-Za-z]+)$", RegexOptions.CultureInvariant)]
    private static partial Regex RentValuePath();

    [GeneratedRegex(@" (?<grade>[a-d])$", RegexOptions.CultureInvariant)]
    private static partial Regex Grade();

    // One reader per file, and the cited values that each one read.
    private sealed class Readers
    {
        public Readers(HousingFiles files)
        {
            OttawaRent = new ReferenceReader(files.OttawaRent, OttawaRentRead);
            GatineauRent = new ReferenceReader(files.GatineauRent, GatineauRentRead);
            OttawaEnergyUse = new ReferenceReader(files.OttawaEnergyUse, OttawaEnergyUseRead);
            GatineauEnergyUse = new ReferenceReader(files.GatineauEnergyUse, GatineauEnergyUseRead);
            OttawaElectricity = new ReferenceReader(files.OttawaElectricity, OttawaElectricityRead);
            GatineauElectricity = new ReferenceReader(files.GatineauElectricity, GatineauElectricityRead);
            OttawaNaturalGas = new ReferenceReader(files.OttawaNaturalGas, OttawaNaturalGasRead);
            FederalSalesTax = new ReferenceReader(files.FederalSalesTax, FederalSalesTaxRead);
            OntarioSalesTax = new ReferenceReader(files.OntarioSalesTax, OntarioSalesTaxRead);
            QuebecSalesTax = new ReferenceReader(files.QuebecSalesTax, QuebecSalesTaxRead);
        }

        public List<ReferenceValue> OttawaRentRead { get; } = [];
        public List<ReferenceValue> GatineauRentRead { get; } = [];
        public List<ReferenceValue> OttawaEnergyUseRead { get; } = [];
        public List<ReferenceValue> GatineauEnergyUseRead { get; } = [];
        public List<ReferenceValue> OttawaElectricityRead { get; } = [];
        public List<ReferenceValue> GatineauElectricityRead { get; } = [];
        public List<ReferenceValue> OttawaNaturalGasRead { get; } = [];
        public List<ReferenceValue> FederalSalesTaxRead { get; } = [];
        public List<ReferenceValue> OntarioSalesTaxRead { get; } = [];
        public List<ReferenceValue> QuebecSalesTaxRead { get; } = [];

        public ReferenceReader OttawaRent { get; }
        public ReferenceReader GatineauRent { get; }
        public ReferenceReader OttawaEnergyUse { get; }
        public ReferenceReader GatineauEnergyUse { get; }
        public ReferenceReader OttawaElectricity { get; }
        public ReferenceReader GatineauElectricity { get; }
        public ReferenceReader OttawaNaturalGas { get; }
        public ReferenceReader FederalSalesTax { get; }
        public ReferenceReader OntarioSalesTax { get; }
        public ReferenceReader QuebecSalesTax { get; }

        // Every reader, that of the rents of Ottawa first, which builds the parameters.
        public IReadOnlyList<ReferenceReader> All =>
        [
            OttawaRent, GatineauRent, OttawaEnergyUse, GatineauEnergyUse, OttawaElectricity, GatineauElectricity, OttawaNaturalGas,
            FederalSalesTax, OntarioSalesTax, QuebecSalesTax,
        ];
    }

    // The parameters of one year and the cited values of each line that reads them.
    private sealed record Translation(
        HousingParameters Parameters,
        IReadOnlyList<RentValue> Rents,
        IReadOnlyList<CitedValue> OttawaElectricityValues,
        IReadOnlyList<CitedValue> OttawaNaturalGasValues,
        IReadOnlyList<CitedValue> GatineauElectricityValues,
        IReadOnlyList<CitedValue> GatineauHeatingValues);
}

// A rent of a rent file as the contract of Housing gives it: its city, the code of its neighbourhood (null for the average of the
// city), its number of bedrooms, the reliability grade of the SCHL that ends its quote (a to d) and its cited value.
public sealed record RentValue(City City, string? Neighbourhood, Bedrooms Bedrooms, string Grade, CitedValue Value);

// The ten files of the housing of one year, each of its jurisdiction and its subject.
public sealed record HousingFiles(
    ReferenceDocument OttawaRent,
    ReferenceDocument GatineauRent,
    ReferenceDocument OttawaEnergyUse,
    ReferenceDocument GatineauEnergyUse,
    ReferenceDocument OttawaElectricity,
    ReferenceDocument GatineauElectricity,
    ReferenceDocument OttawaNaturalGas,
    ReferenceDocument FederalSalesTax,
    ReferenceDocument OntarioSalesTax,
    ReferenceDocument QuebecSalesTax)
{
    // Refuses a file of another jurisdiction, another subject or another year.
    public void Check()
    {
        foreach (var (document, jurisdiction, subject) in new[]
                 {
                     (OttawaRent, Jurisdiction.Ottawa, HousingReference.RentSubject),
                     (GatineauRent, Jurisdiction.Gatineau, HousingReference.RentSubject),
                     (OttawaEnergyUse, Jurisdiction.Ottawa, HousingReference.EnergyUseSubject),
                     (GatineauEnergyUse, Jurisdiction.Gatineau, HousingReference.EnergyUseSubject),
                     (OttawaElectricity, Jurisdiction.Ottawa, HousingReference.ElectricitySubject),
                     (GatineauElectricity, Jurisdiction.Gatineau, HousingReference.ElectricitySubject),
                     (OttawaNaturalGas, Jurisdiction.Ottawa, HousingReference.NaturalGasSubject),
                     (FederalSalesTax, Jurisdiction.Federal, HousingReference.SalesTaxSubject),
                     (OntarioSalesTax, Jurisdiction.Ontario, HousingReference.SalesTaxSubject),
                     (QuebecSalesTax, Jurisdiction.Quebec, HousingReference.SalesTaxSubject),
                 })
        {
            ArgumentNullException.ThrowIfNull(document);
            if (document.Jurisdiction != jurisdiction || document.Subject != subject)
                throw new ArgumentException($"{document.File} is not the file data/<year>/{jurisdiction.ToString().ToLowerInvariant()}/{subject}.json.", nameof(document));
            if (document.Year != OttawaRent.Year)
                throw new ArgumentException($"{document.File} is not of the year of {OttawaRent.File}.", nameof(document));
        }
    }
}
