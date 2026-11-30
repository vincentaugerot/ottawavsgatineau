using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Housing;

// The translation of the files of the housing (format in data/README.md, tasks 3.2 and 3.3) into the parameters of the housing of the
// domain, for every year whose nineteen files exist, once, when the application starts (AddHousingModule, AddSingletonBuiltAtStart): the
// rents of each city (data/<year>/ottawa/rent.json, data/<year>/gatineau/rent.json), the energy that a dwelling uses on each side
// (energy-use.json), the tariffs of Hydro Ottawa (ottawa/electricity.json), of rate D of Hydro-Québec (gatineau/electricity.json) and of
// rate 1 of Enbridge Gas (ottawa/natural-gas.json), and the rates of the GST, the HST and the QST of their bills (federal, ontario and
// quebec sales-tax.json). Every error of every file at once in a ReferenceDataException, each naming the file and the path at fault, a
// rule between values at the path of their group, periods that do not cover the year included. A year without one of the nineteen files
// has no parameters: asking for them throws a KeyNotFoundException that names the file. It keeps the cited values that it reads, by the
// line that reads them, which give the confidence of the lines "Loyer" and "Électricité et chauffage": each rent on its own, with the
// reliability grade of the SCHL that ends its quote. Since task 5.20, the house of an owner too: the property tax of Ottawa
// (ottawa/property-tax.json), its water rates (ottawa/water.json) and the land transfer tax of Ontario (ontario/land-transfer-tax.json),
// the municipal taxes of Gatineau (gatineau/property-tax.json), the school tax of Quebec (quebec/school-tax.json) and the transfer duties
// of Gatineau (gatineau/transfer-duties.json), the credits of a first home (quebec/home-buyers.json, and the home buyers' amount, the
// lowest federal rate and the Quebec abatement of federal/income-tax.json, the rate of the first bracket of quebec/income-tax.json),
// and the energy of the average house of each province ($.houseAverage of each energy-use.json): nineteen files in all, whose water
// rates and school years cover the year.
public sealed partial class HousingReference
{
    public const string RentSubject = "rent";
    public const string ElectricitySubject = "electricity";
    public const string NaturalGasSubject = "natural-gas";
    public const string EnergyUseSubject = "energy-use";
    public const string SalesTaxSubject = "sales-tax";
    public const string PropertyTaxSubject = "property-tax";
    public const string WaterSubject = "water";
    public const string LandTransferTaxSubject = "land-transfer-tax";
    public const string SchoolTaxSubject = "school-tax";
    public const string TransferDutiesSubject = "transfer-duties";
    public const string HomeBuyersSubject = "home-buyers";
    public const string IncomeTaxSubject = "income-tax";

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

    public const string HouseAverage = "$.houseAverage";
    public const string HouseSpaceHeating = "$.houseAverage.spaceHeating";
    public const string HouseWaterHeating = "$.houseAverage.waterHeating";
    public const string HouseAppliances = "$.houseAverage.appliances";
    public const string HouseLighting = "$.houseAverage.lighting";
    public const string HouseSpaceCooling = "$.houseAverage.spaceCooling";

    public const string AssessmentIndex = "$.assessmentIndex";
    public const string ValuationDateIndex = "$.assessmentIndex.valuationDate";
    public const string ComparisonIndex = "$.assessmentIndex.comparison";
    public const string MunicipalRate = "$.municipalRate";
    public const string EducationRate = "$.educationRate";
    public const string SolidWasteCharge = "$.solidWasteCharge";
    public const string ResidentialDailyUsePerPerson = "$.residentialDailyUsePerPerson";

    public const string ComparativeFactor = "$.comparativeFactor";
    public const string SchoolComparativeFactor = "$.schoolComparativeFactor";
    public const string BaseRate = "$.baseRate";
    public const string TransitRate = "$.transitRate";
    public const string DebtRate = "$.debtRate";
    public const string ResidualMaterialsCharge = "$.residualMaterialsCharge";
    public const string Exemption = "$.exemption";

    public const string Brackets = "$.brackets";
    public const string FirstTimeBuyerRefundMaximum = "$.firstTimeBuyerRefundMaximum";
    public const string FirstHomeAmount = "$.firstHomeAmount";
    public const string PropertyAccessCredit = "$.propertyAccessCredit";
    public const string FullRefundUpTo = "$.propertyAccessCredit.fullRefundUpTo";
    public const string PartialRefundAmount = "$.propertyAccessCredit.partialRefundAmount";
    public const string PartialRefundRate = "$.propertyAccessCredit.partialRefundRate";
    public const string ReductionThreshold = "$.propertyAccessCredit.reductionThreshold";
    public const string ReductionRate = "$.propertyAccessCredit.reductionRate";
    public const string HomeBuyersAmount = "$.homeBuyersAmount";
    public const string NonRefundableCreditRate = "$.nonRefundableCreditRate";
    public const string QuebecAbatementRate = "$.quebecAbatementRate";
    public const string FirstBracketRate = "$.brackets[0].rate";

    public const string GstRate = "$.gstRate";
    public const string HstRate = "$.hstRate";
    public const string QstRate = "$.qstRate";

    private readonly IReadOnlyDictionary<int, Translation> _years;

    private HousingReference(IReadOnlyDictionary<int, Translation> years) => _years = years;

    // The years whose nineteen files of the housing exist, ascending.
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

    // The cited values that the line "Impôt foncier et services municipaux" of a house of Ottawa reads: its property tax and its water
    // rates.
    public IReadOnlyList<CitedValue> OttawaPropertyValues(int year) => Find(year).OttawaPropertyValues;

    // The cited values that the line "Impôt foncier et services municipaux" of a house of Gatineau reads: its municipal taxes and the
    // school tax of Quebec.
    public IReadOnlyList<CitedValue> GatineauPropertyValues(int year) => Find(year).GatineauPropertyValues;

    // The cited values that the electricity and the heating of a house of Ottawa read: the tariffs of Hydro Ottawa and of Enbridge Gas,
    // the energy of the average house of Ontario and the rate of the HST.
    public IReadOnlyList<CitedValue> OttawaHouseEnergyValues(int year) => Find(year).OttawaHouseEnergyValues;

    // The cited values that the electricity and the heating of a house of Gatineau read: rate D of Hydro-Québec, the energy of the average
    // house of Quebec and the rates of the GST and the QST.
    public IReadOnlyList<CitedValue> GatineauHouseEnergyValues(int year) => Find(year).GatineauHouseEnergyValues;

    // The cited values that the purchase of a house of Ottawa reads: the brackets of the land transfer tax of Ontario.
    public IReadOnlyList<CitedValue> OttawaPurchaseValues(int year) => Find(year).OttawaPurchaseValues;

    // The cited values that the purchase of a house of Gatineau reads: the brackets of its transfer duties and the comparative factor of
    // their base.
    public IReadOnlyList<CitedValue> GatineauPurchaseValues(int year) => Find(year).GatineauPurchaseValues;

    // The cited values that a first home adds to the purchase of a house of Ottawa: the most of the refund of Ontario and the federal
    // home buyers' amount at its rate.
    public IReadOnlyList<CitedValue> OttawaFirstHomeValues(int year) => Find(year).OttawaFirstHomeValues;

    // The cited values that a first home adds to the purchase of a house of Gatineau: the refundable credit of Quebec for the access to
    // property, the federal home buyers' amount at its rate less the Quebec abatement, and the Quebec amount at its rate.
    public IReadOnlyList<CitedValue> GatineauFirstHomeValues(int year) => Find(year).GatineauFirstHomeValues;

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

    // The parameters of the year of the nineteen files, each read on its own so that the errors of all of them come at once.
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
        var home = ReadHome(readers, files.OttawaRent.Year);

        var others = readers.All.Skip(1).SelectMany(reader => reader.Errors).ToArray();
        if (others.Length > 0)
            throw new ReferenceDataException([.. readers.OttawaRent.Errors, .. others]);

        var parameters = readers.OttawaRent.Build("$", () => new HousingParameters(
            year, ottawaRents!, gatineauRents!, ottawaUse!, gatineauUse!, ottawaElectricity!, gatineauElectricity!, naturalGas!, gst!, hst!, qst!, home!));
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

    // The energy of the average apartment, or of the average house under $.houseAverage (task 5.20).
    private static EnergyUse? ReadEnergyUse(ReferenceReader reader, string group = ApartmentAverage)
    {
        var spaceHeating = reader.Number($"{group}.spaceHeating");
        var waterHeating = reader.Number($"{group}.waterHeating");
        var appliances = reader.Number($"{group}.appliances");
        var lighting = reader.Number($"{group}.lighting");
        var spaceCooling = reader.Number($"{group}.spaceCooling");
        return reader.Build(group, () => new EnergyUse(spaceHeating!.Value, waterHeating!.Value, appliances!.Value, lighting!.Value, spaceCooling!.Value));
    }

    // The parameters of the house of an owner (task 5.20), each file read by its own reader; the group at fault of a rule between the
    // files, such as water rates that do not cover the year, is that of its file.
    private static HomeParameters? ReadHome(Readers readers, int year)
    {
        var ottawaTax = ReadOttawaPropertyTax(readers.OttawaPropertyTax);
        var water = ReadOttawaWater(readers.OttawaWater, readers.OttawaWaterDocument, year);
        var ottawaHouse = ReadEnergyUse(readers.OttawaEnergyUse, HouseAverage);
        var landTransfer = ReadLandTransferTax(readers.OntarioLandTransferTax, readers.OntarioLandTransferTaxDocument);
        var gatineauTax = ReadGatineauPropertyTax(readers.GatineauPropertyTax);
        var schoolTax = ReadSchoolTax(readers.QuebecSchoolTax, year);
        var gatineauHouse = ReadEnergyUse(readers.GatineauEnergyUse, HouseAverage);
        var duties = ReadTransferDuties(readers.GatineauTransferDuties, readers.GatineauTransferDutiesDocument);
        var accessCredit = ReadPropertyAccessCredit(readers.QuebecHomeBuyers);
        var quebecAmount = readers.QuebecHomeBuyers.Money(FirstHomeAmount);
        var federalAmount = readers.FederalIncomeTax.Money(HomeBuyersAmount);
        var federalRate = readers.FederalIncomeTax.Rate(NonRefundableCreditRate);
        var abatement = readers.FederalIncomeTax.Rate(QuebecAbatementRate);
        var quebecRate = readers.QuebecIncomeTax.Rate(FirstBracketRate);
        if (federalAmount is null || federalRate is null || abatement is null || quebecAmount is null || quebecRate is null)
            return null;

        var credits = readers.QuebecHomeBuyers.Build(FirstHomeAmount, () => new HomeBuyersCredits(federalAmount, federalRate, abatement, quebecAmount, quebecRate));
        if (ottawaTax is null || water is null || ottawaHouse is null || landTransfer is null || gatineauTax is null || schoolTax is null
            || gatineauHouse is null || duties is null || accessCredit is null || credits is null)
            return null;

        return readers.OttawaPropertyTax.Build("$", () => new HomeParameters(
            year, ottawaTax, water, ottawaHouse, landTransfer, gatineauTax, schoolTax, gatineauHouse, duties, accessCredit, credits));
    }

    private static OttawaPropertyTax? ReadOttawaPropertyTax(ReferenceReader reader)
    {
        var valuation = reader.Number(ValuationDateIndex);
        var comparison = reader.Number(ComparisonIndex);
        var municipal = reader.Rate(MunicipalRate);
        var education = reader.Rate(EducationRate);
        var waste = reader.Money(SolidWasteCharge);
        return reader.Build("$", () => new OttawaPropertyTax(valuation!.Value, comparison!.Value, municipal!, education!, waste!));
    }

    private static OttawaWaterTariff? ReadOttawaWater(ReferenceReader reader, ReferenceDocument document, int year)
    {
        WaterBlock?[] Blocks(string path) =>
        [
            .. Enumerable.Range(0, reader.Count(path)).Select(block =>
            {
                var group = $"{path}[{block}]";
                var upTo = document.FindValue($"{group}.upTo") is null ? null : reader.Number($"{group}.upTo");
                var price = reader.Number($"{group}.price");
                return reader.Build(group, () => new WaterBlock(upTo, price!.Value));
            }),
        ];

        var periods = Enumerable.Range(0, reader.Count(Periods))
            .Select(index =>
            {
                var group = $"{Periods}[{index}]";
                var period = reader.Period(group);
                var water = reader.Number($"{group}.dailyWaterCharge");
                var wastewater = reader.Number($"{group}.dailyWastewaterCharge");
                var fire = reader.Money($"{group}.annualFireCharge");
                var stormwater = reader.Money($"{group}.annualStormwaterCharge");
                var waterBlocks = Blocks($"{group}.waterBlocks");
                var wastewaterBlocks = Blocks($"{group}.wastewaterBlocks");
                return reader.Build(group, () => new OttawaWaterPeriod(
                    period!, water!.Value, wastewater!.Value, fire!, stormwater!, waterBlocks.Select(block => block!), wastewaterBlocks.Select(block => block!)));
            })
            .ToArray();
        var use = reader.Number(ResidentialDailyUsePerPerson);
        var tariff = reader.Build(Periods, () => new OttawaWaterTariff(periods.Select(period => period!), use!.Value));
        return reader.Build(Periods, () => Covering(tariff!, tariff!.Covers(year), year));
    }

    private static TransferTaxBracket?[] ReadBrackets(ReferenceReader reader, ReferenceDocument document) =>
    [
        .. Enumerable.Range(0, reader.Count(Brackets)).Select(index =>
        {
            var group = $"{Brackets}[{index}]";
            var upTo = document.FindValue($"{group}.upTo") is null ? null : reader.Money($"{group}.upTo");
            var rate = reader.Rate($"{group}.rate");
            return reader.Build(group, () => new TransferTaxBracket(upTo, rate!));
        }),
    ];

    private static OntarioLandTransferTax? ReadLandTransferTax(ReferenceReader reader, ReferenceDocument document)
    {
        var brackets = ReadBrackets(reader, document);
        var refund = reader.Money(FirstTimeBuyerRefundMaximum);
        return reader.Build(Brackets, () => new OntarioLandTransferTax(brackets.Select(bracket => bracket!), refund!));
    }

    private static GatineauTransferDuties? ReadTransferDuties(ReferenceReader reader, ReferenceDocument document)
    {
        var brackets = ReadBrackets(reader, document);
        return reader.Build(Brackets, () => new GatineauTransferDuties(brackets.Select(bracket => bracket!)));
    }

    private static GatineauPropertyTax? ReadGatineauPropertyTax(ReferenceReader reader)
    {
        var factor = reader.Number(ComparativeFactor);
        var schoolFactor = reader.Number(SchoolComparativeFactor);
        var baseRate = reader.Rate(BaseRate);
        var transit = reader.Rate(TransitRate);
        var debt = reader.Rate(DebtRate);
        var residual = reader.Money(ResidualMaterialsCharge);
        return reader.Build("$", () => new GatineauPropertyTax(factor!.Value, schoolFactor!.Value, baseRate!, transit!, debt!, residual!));
    }

    private static QuebecSchoolTax? ReadSchoolTax(ReferenceReader reader, int year)
    {
        var exemption = reader.Money(Exemption);
        var periods = Enumerable.Range(0, reader.Count(Periods))
            .Select(index =>
            {
                var group = $"{Periods}[{index}]";
                var period = reader.Period(group);
                var rate = reader.Rate($"{group}.rate");
                return reader.Build(group, () => new SchoolTaxPeriod(period!, rate!));
            })
            .ToArray();
        var tax = reader.Build(Periods, () => new QuebecSchoolTax(exemption!, periods.Select(period => period!)));
        return reader.Build(Periods, () => Covering(tax!, tax!.Covers(year), year));
    }

    private static PropertyAccessCredit? ReadPropertyAccessCredit(ReferenceReader reader)
    {
        var full = reader.Money(FullRefundUpTo);
        var partial = reader.Money(PartialRefundAmount);
        var partialRate = reader.Rate(PartialRefundRate);
        var threshold = reader.Money(ReductionThreshold);
        var rate = reader.Rate(ReductionRate);
        return reader.Build(PropertyAccessCredit, () => new PropertyAccessCredit(full!, partial!, partialRate!, threshold!, rate!));
    }

    private static HydroOttawaTariff? ReadHydroOttawa(ReferenceReader reader, int year)
    {
        var periods = Enumerable.Range(0, reader.Count(Periods))
            .Select(index =>
            {
                var group = $"{Periods}[{index}]";
                var period = reader.Period(group);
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
                var period = reader.Period(group);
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
                var period = reader.Period(group);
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
            Values(readers.GatineauEnergyUseRead, SpaceHeating, WaterHeating),
            [.. Values(readers.OttawaPropertyTaxRead), .. Values(readers.OttawaWaterRead)],
            [.. Values(readers.GatineauPropertyTaxRead, ComparativeFactor, SchoolComparativeFactor, BaseRate, TransitRate, DebtRate, ResidualMaterialsCharge), .. Values(readers.QuebecSchoolTaxRead)],
            [
                .. Values(readers.OttawaElectricityRead), .. Values(readers.OttawaNaturalGasRead), .. Values(readers.OttawaEnergyUseRead, HouseEnergyPaths),
                .. Values(readers.OntarioSalesTaxRead),
            ],
            [
                .. Values(readers.GatineauElectricityRead), .. Values(readers.GatineauEnergyUseRead, HouseEnergyPaths),
                .. Values(readers.FederalSalesTaxRead), .. Values(readers.QuebecSalesTaxRead),
            ],
            [.. Values(readers.OntarioLandTransferTaxRead).Except(Values(readers.OntarioLandTransferTaxRead, FirstTimeBuyerRefundMaximum))],
            [.. Values(readers.GatineauTransferDutiesRead), .. Values(readers.GatineauPropertyTaxRead, ComparativeFactor)],
            [.. Values(readers.OntarioLandTransferTaxRead, FirstTimeBuyerRefundMaximum), .. Values(readers.FederalIncomeTaxRead, HomeBuyersAmount, NonRefundableCreditRate)],
            [
                .. Values(readers.QuebecHomeBuyersRead), .. Values(readers.FederalIncomeTaxRead, HomeBuyersAmount, NonRefundableCreditRate, QuebecAbatementRate),
                .. Values(readers.QuebecIncomeTaxRead, FirstBracketRate),
            ]);
    }

    // The paths of the energy of the average house, every end use.
    private static readonly string[] HouseEnergyPaths = [HouseSpaceHeating, HouseWaterHeating, HouseAppliances, HouseLighting, HouseSpaceCooling];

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
        && catalog.FindDocument(year, Jurisdiction.Ottawa, PropertyTaxSubject) is { } ottawaPropertyTax
        && catalog.FindDocument(year, Jurisdiction.Ottawa, WaterSubject) is { } ottawaWater
        && catalog.FindDocument(year, Jurisdiction.Ontario, LandTransferTaxSubject) is { } landTransferTax
        && catalog.FindDocument(year, Jurisdiction.Gatineau, PropertyTaxSubject) is { } gatineauPropertyTax
        && catalog.FindDocument(year, Jurisdiction.Quebec, SchoolTaxSubject) is { } schoolTax
        && catalog.FindDocument(year, Jurisdiction.Gatineau, TransferDutiesSubject) is { } transferDuties
        && catalog.FindDocument(year, Jurisdiction.Quebec, HomeBuyersSubject) is { } homeBuyers
        && catalog.FindDocument(year, Jurisdiction.Federal, IncomeTaxSubject) is { } federalIncomeTax
        && catalog.FindDocument(year, Jurisdiction.Quebec, IncomeTaxSubject) is { } quebecIncomeTax
            ? new HousingFiles(
                ottawaRent, gatineauRent, ottawaUse, gatineauUse, ottawaElectricity, gatineauElectricity, naturalGas, federalSalesTax, ontarioSalesTax, quebecSalesTax,
                ottawaPropertyTax, ottawaWater, landTransferTax, gatineauPropertyTax, schoolTax, transferDuties, homeBuyers, federalIncomeTax, quebecIncomeTax)
            : null;

    // A count that the file writes as a number, such as a month, refused unless it is whole.
    private Translation Find(int year) =>
        _years.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Ottawa, RentSubject)}: no housing parameters (the nineteen files of the housing of the year are needed).");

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
            OttawaPropertyTax = new ReferenceReader(files.OttawaPropertyTax, OttawaPropertyTaxRead);
            OttawaWater = new ReferenceReader(files.OttawaWater, OttawaWaterRead);
            OntarioLandTransferTax = new ReferenceReader(files.OntarioLandTransferTax, OntarioLandTransferTaxRead);
            GatineauPropertyTax = new ReferenceReader(files.GatineauPropertyTax, GatineauPropertyTaxRead);
            QuebecSchoolTax = new ReferenceReader(files.QuebecSchoolTax, QuebecSchoolTaxRead);
            GatineauTransferDuties = new ReferenceReader(files.GatineauTransferDuties, GatineauTransferDutiesRead);
            QuebecHomeBuyers = new ReferenceReader(files.QuebecHomeBuyers, QuebecHomeBuyersRead);
            FederalIncomeTax = new ReferenceReader(files.FederalIncomeTax, FederalIncomeTaxRead);
            QuebecIncomeTax = new ReferenceReader(files.QuebecIncomeTax, QuebecIncomeTaxRead);
            OttawaWaterDocument = files.OttawaWater;
            OntarioLandTransferTaxDocument = files.OntarioLandTransferTax;
            GatineauTransferDutiesDocument = files.GatineauTransferDuties;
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
        public List<ReferenceValue> OttawaPropertyTaxRead { get; } = [];
        public List<ReferenceValue> OttawaWaterRead { get; } = [];
        public List<ReferenceValue> OntarioLandTransferTaxRead { get; } = [];
        public List<ReferenceValue> GatineauPropertyTaxRead { get; } = [];
        public List<ReferenceValue> QuebecSchoolTaxRead { get; } = [];
        public List<ReferenceValue> GatineauTransferDutiesRead { get; } = [];
        public List<ReferenceValue> QuebecHomeBuyersRead { get; } = [];
        public List<ReferenceValue> FederalIncomeTaxRead { get; } = [];
        public List<ReferenceValue> QuebecIncomeTaxRead { get; } = [];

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
        public ReferenceReader OttawaPropertyTax { get; }
        public ReferenceReader OttawaWater { get; }
        public ReferenceReader OntarioLandTransferTax { get; }
        public ReferenceReader GatineauPropertyTax { get; }
        public ReferenceReader QuebecSchoolTax { get; }
        public ReferenceReader GatineauTransferDuties { get; }
        public ReferenceReader QuebecHomeBuyers { get; }
        public ReferenceReader FederalIncomeTax { get; }
        public ReferenceReader QuebecIncomeTax { get; }
        public ReferenceDocument OttawaWaterDocument { get; }
        public ReferenceDocument OntarioLandTransferTaxDocument { get; }
        public ReferenceDocument GatineauTransferDutiesDocument { get; }

        // Every reader, that of the rents of Ottawa first, which builds the parameters.
        public IReadOnlyList<ReferenceReader> All =>
        [
            OttawaRent, GatineauRent, OttawaEnergyUse, GatineauEnergyUse, OttawaElectricity, GatineauElectricity, OttawaNaturalGas,
            FederalSalesTax, OntarioSalesTax, QuebecSalesTax, OttawaPropertyTax, OttawaWater, OntarioLandTransferTax, GatineauPropertyTax,
            QuebecSchoolTax, GatineauTransferDuties, QuebecHomeBuyers, FederalIncomeTax, QuebecIncomeTax,
        ];
    }

    // The parameters of one year and the cited values of each line that reads them.
    private sealed record Translation(
        HousingParameters Parameters,
        IReadOnlyList<RentValue> Rents,
        IReadOnlyList<CitedValue> OttawaElectricityValues,
        IReadOnlyList<CitedValue> OttawaNaturalGasValues,
        IReadOnlyList<CitedValue> GatineauElectricityValues,
        IReadOnlyList<CitedValue> GatineauHeatingValues,
        IReadOnlyList<CitedValue> OttawaPropertyValues,
        IReadOnlyList<CitedValue> GatineauPropertyValues,
        IReadOnlyList<CitedValue> OttawaHouseEnergyValues,
        IReadOnlyList<CitedValue> GatineauHouseEnergyValues,
        IReadOnlyList<CitedValue> OttawaPurchaseValues,
        IReadOnlyList<CitedValue> GatineauPurchaseValues,
        IReadOnlyList<CitedValue> OttawaFirstHomeValues,
        IReadOnlyList<CitedValue> GatineauFirstHomeValues);
}

// A rent of a rent file as the contract of Housing gives it: its city, the code of its neighbourhood (null for the average of the
// city), its number of bedrooms, the reliability grade of the SCHL that ends its quote (a to d) and its cited value.
public sealed record RentValue(City City, string? Neighbourhood, Bedrooms Bedrooms, string Grade, CitedValue Value);

// The nineteen files of the housing of one year, each of its jurisdiction and its subject: those of a tenant, then those of an owner (task
// 5.20).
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
    ReferenceDocument QuebecSalesTax,
    ReferenceDocument OttawaPropertyTax,
    ReferenceDocument OttawaWater,
    ReferenceDocument OntarioLandTransferTax,
    ReferenceDocument GatineauPropertyTax,
    ReferenceDocument QuebecSchoolTax,
    ReferenceDocument GatineauTransferDuties,
    ReferenceDocument QuebecHomeBuyers,
    ReferenceDocument FederalIncomeTax,
    ReferenceDocument QuebecIncomeTax)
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
                     (OttawaPropertyTax, Jurisdiction.Ottawa, HousingReference.PropertyTaxSubject),
                     (OttawaWater, Jurisdiction.Ottawa, HousingReference.WaterSubject),
                     (OntarioLandTransferTax, Jurisdiction.Ontario, HousingReference.LandTransferTaxSubject),
                     (GatineauPropertyTax, Jurisdiction.Gatineau, HousingReference.PropertyTaxSubject),
                     (QuebecSchoolTax, Jurisdiction.Quebec, HousingReference.SchoolTaxSubject),
                     (GatineauTransferDuties, Jurisdiction.Gatineau, HousingReference.TransferDutiesSubject),
                     (QuebecHomeBuyers, Jurisdiction.Quebec, HousingReference.HomeBuyersSubject),
                     (FederalIncomeTax, Jurisdiction.Federal, HousingReference.IncomeTaxSubject),
                     (QuebecIncomeTax, Jurisdiction.Quebec, HousingReference.IncomeTaxSubject),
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
