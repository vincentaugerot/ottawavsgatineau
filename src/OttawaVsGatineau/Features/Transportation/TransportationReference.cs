using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Transportation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Transportation;

// The translation of the files of the transportation (format in data/README.md, "L'auto et son carburant" and "Le transport en commun",
// tasks 3.11 and 3.12) into the parameters of the transportation of the domain, for every year whose eight files exist, once, when the
// application starts (AddTransportationModule, AddSingletonBuiltAtStart): what a car costs in Ontario (data/<year>/ontario/vehicle.json),
// in Quebec (quebec/vehicle.json) and in Gatineau (gatineau/vehicle.json), the consumption of a car (federal/vehicle.json), the price of
// a litre of gasoline on each side (ottawa/fuel.json, gatineau/fuel.json) and the adult fares of OC Transpo and of the STO
// (ottawa/transit.json, gatineau/transit.json). Every error of every file at once in a ReferenceDataException, each naming the file and
// the path at fault, periods that do not cover the year included. A year without one of the eight files has no parameters: asking for
// them throws a KeyNotFoundException that names the file. It keeps the cited values that it reads, by the line and the side that read
// them, which give the confidence of the lines "Auto" and "Transport en commun". The fares of the children (childFreeUpToAge,
// preTeenSingleFare, the student fares) are never read: the comparison counts the public transit of the adults only (task 3.12).
public sealed class TransportationReference
{
    public const string VehicleSubject = "vehicle";
    public const string FuelSubject = "fuel";
    public const string TransitSubject = "transit";

    public const string PlateRenewal = "$.plateRenewal";
    public const string DriversLicenceFee = "$.driversLicence.fee";
    public const string DriversLicenceValidityYears = "$.driversLicence.validityYears";
    public const string InsurancePremium = "$.insurancePremium";

    public const string Registration = "$.registration";
    public const string QuebecDriversLicence = "$.driversLicence";
    public const string RegistrationReductionPeriods = "$.registrationReduction.periods";

    public const string RegistrationTax = "$.registrationTax";

    public const string FuelConsumption = "$.fuelConsumptionLitresPer100Kilometres";

    public const string GasolinePrice = "$.gasolinePricePerLitre";

    public const string Periods = "$.periods";

    private readonly IReadOnlyDictionary<int, Translation> _years;

    private TransportationReference(IReadOnlyDictionary<int, Translation> years) => _years = years;

    // The years whose eight files of the transportation exist, ascending.
    public IReadOnlyList<int> Years => [.. _years.Keys.Order()];

    public TransportationParameters Parameters(int year) => Find(year).Parameters;

    // The cited values that the cars of a household of Ottawa read: every value of the Ontario vehicle file, the consumption of a car
    // and the price of gasoline in Ottawa.
    public IReadOnlyList<CitedValue> OttawaCarValues(int year) => Find(year).OttawaCarValues;

    // The cited values that the cars of a household of Gatineau read: every value of the Quebec vehicle file, the tax of the City, the
    // consumption of a car and the price of gasoline in Gatineau.
    public IReadOnlyList<CitedValue> GatineauCarValues(int year) => Find(year).GatineauCarValues;

    // The cited values of the adult fares of OC Transpo: its periods, its monthly pass and its single fare.
    public IReadOnlyList<CitedValue> OttawaTransitValues(int year) => Find(year).OttawaTransitValues;

    // The cited values of the adult fares of the STO: its periods, its monthly pass and its single fare.
    public IReadOnlyList<CitedValue> GatineauTransitValues(int year) => Find(year).GatineauTransitValues;

    public static TransportationReference From(ReferenceCatalog catalog)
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

        return errors.Count == 0 ? new TransportationReference(years) : throw new ReferenceDataException(errors);
    }

    // The parameters of the year of the eight files, each read on its own so that the errors of all of them come at once.
    public static TransportationParameters Parameters(TransportationFiles files) => Read(files).Parameters;

    private static (TransportationParameters Parameters, Readers Readers) Read(TransportationFiles files)
    {
        ArgumentNullException.ThrowIfNull(files);
        files.Check();

        var readers = new Readers(files);
        var year = files.FederalVehicle.Year;
        var ontario = ReadOntario(readers.OntarioVehicle);
        var registrationTax = readers.GatineauVehicle.Money(RegistrationTax);
        var quebec = ReadQuebec(readers.QuebecVehicle, registrationTax);
        var consumption = readers.FederalVehicle.Number(FuelConsumption);
        var ottawaPrice = readers.OttawaFuel.Number(GasolinePrice);
        var gatineauPrice = readers.GatineauFuel.Number(GasolinePrice);
        var ottawaTransit = ReadTransit(readers.OttawaTransit, year);
        var gatineauTransit = ReadTransit(readers.GatineauTransit, year);

        var others = readers.All.Skip(1).SelectMany(reader => reader.Errors).ToArray();
        if (others.Length > 0)
            throw new ReferenceDataException([.. readers.FederalVehicle.Errors, .. others]);

        var parameters = readers.FederalVehicle.Build("$", () => new TransportationParameters(
            year, ontario!, quebec!, consumption!.Value, ottawaPrice!.Value, gatineauPrice!.Value, ottawaTransit!, gatineauTransit!));
        return (readers.FederalVehicle.Result(parameters), readers);
    }

    private static OntarioVehicleFees? ReadOntario(ReferenceReader reader)
    {
        var plate = reader.Money(PlateRenewal);
        var fee = reader.Money(DriversLicenceFee);
        var validity = reader.Number(DriversLicenceValidityYears);
        var premium = reader.Money(InsurancePremium);
        return reader.Build("$", () => new OntarioVehicleFees(plate!, fee!, WholeNumber(validity!.Value, DriversLicenceValidityYears), premium!));
    }

    private static QuebecVehicleFees? ReadQuebec(ReferenceReader reader, Domain.Taxation.Money? registrationTax)
    {
        var registration = reader.Money(Registration);
        var reductions = Enumerable.Range(0, reader.Count(RegistrationReductionPeriods))
            .Select(index =>
            {
                var group = $"{RegistrationReductionPeriods}[{index}]";
                var period = ReadPeriod(reader, group);
                var amount = reader.Money($"{group}.amount");
                return reader.Build(group, () => new RegistrationReduction(period!, amount!));
            })
            .ToArray();
        var licence = reader.Money(QuebecDriversLicence);
        var premium = reader.Money(InsurancePremium);
        return registrationTax is null
            ? null
            : reader.Build("$", () => new QuebecVehicleFees(registration!, registrationTax, reductions.Select(reduction => reduction!), licence!, premium!));
    }

    private static TransitNetwork? ReadTransit(ReferenceReader reader, int year)
    {
        var periods = Enumerable.Range(0, reader.Count(Periods))
            .Select(index =>
            {
                var group = $"{Periods}[{index}]";
                var period = ReadPeriod(reader, group);
                var pass = reader.Money($"{group}.adultMonthlyPass");
                var fare = reader.Money($"{group}.adultSingleFare");
                return reader.Build(group, () => new TransitPeriod(period!, pass!, fare!));
            })
            .ToArray();
        var network = reader.Build(Periods, () => new TransitNetwork(periods.Select(period => period!)));
        return reader.Build(Periods, () => network!.Covers(year)
            ? network
            : throw new Domain.DomainException($"the periods of effect do not cover every month of {year}."));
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

    private static Translation Translate(TransportationFiles files)
    {
        var (parameters, readers) = Read(files);
        static CitedValue[] Values(IEnumerable<ReferenceValue> read) => [.. read.Select(value => value.Value)];

        return new Translation(
            parameters,
            [.. Values(readers.OntarioVehicleRead), .. Values(readers.FederalVehicleRead), .. Values(readers.OttawaFuelRead)],
            [.. Values(readers.QuebecVehicleRead), .. Values(readers.GatineauVehicleRead), .. Values(readers.FederalVehicleRead), .. Values(readers.GatineauFuelRead)],
            Values(readers.OttawaTransitRead),
            Values(readers.GatineauTransitRead));
    }

    private static TransportationFiles? Files(ReferenceCatalog catalog, int year) =>
        catalog.FindDocument(year, Jurisdiction.Ontario, VehicleSubject) is { } ontarioVehicle
        && catalog.FindDocument(year, Jurisdiction.Quebec, VehicleSubject) is { } quebecVehicle
        && catalog.FindDocument(year, Jurisdiction.Gatineau, VehicleSubject) is { } gatineauVehicle
        && catalog.FindDocument(year, Jurisdiction.Federal, VehicleSubject) is { } federalVehicle
        && catalog.FindDocument(year, Jurisdiction.Ottawa, FuelSubject) is { } ottawaFuel
        && catalog.FindDocument(year, Jurisdiction.Gatineau, FuelSubject) is { } gatineauFuel
        && catalog.FindDocument(year, Jurisdiction.Ottawa, TransitSubject) is { } ottawaTransit
        && catalog.FindDocument(year, Jurisdiction.Gatineau, TransitSubject) is { } gatineauTransit
            ? new TransportationFiles(ontarioVehicle, quebecVehicle, gatineauVehicle, federalVehicle, ottawaFuel, gatineauFuel, ottawaTransit, gatineauTransit)
            : null;

    // A count that the file writes as a number, such as a month, refused unless it is whole.
    private static int WholeNumber(decimal value, string path) =>
        value == decimal.Truncate(value) && value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : throw new Domain.DomainException($"{path} is {value}, not a whole number.");

    private Translation Find(int year) =>
        _years.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Federal, VehicleSubject)}: no transportation parameters (the eight files of the transportation of the year are needed).");

    // One reader per file, and the cited values that each one read.
    private sealed class Readers
    {
        public Readers(TransportationFiles files)
        {
            FederalVehicle = new ReferenceReader(files.FederalVehicle, FederalVehicleRead);
            OntarioVehicle = new ReferenceReader(files.OntarioVehicle, OntarioVehicleRead);
            QuebecVehicle = new ReferenceReader(files.QuebecVehicle, QuebecVehicleRead);
            GatineauVehicle = new ReferenceReader(files.GatineauVehicle, GatineauVehicleRead);
            OttawaFuel = new ReferenceReader(files.OttawaFuel, OttawaFuelRead);
            GatineauFuel = new ReferenceReader(files.GatineauFuel, GatineauFuelRead);
            OttawaTransit = new ReferenceReader(files.OttawaTransit, OttawaTransitRead);
            GatineauTransit = new ReferenceReader(files.GatineauTransit, GatineauTransitRead);
        }

        public List<ReferenceValue> FederalVehicleRead { get; } = [];
        public List<ReferenceValue> OntarioVehicleRead { get; } = [];
        public List<ReferenceValue> QuebecVehicleRead { get; } = [];
        public List<ReferenceValue> GatineauVehicleRead { get; } = [];
        public List<ReferenceValue> OttawaFuelRead { get; } = [];
        public List<ReferenceValue> GatineauFuelRead { get; } = [];
        public List<ReferenceValue> OttawaTransitRead { get; } = [];
        public List<ReferenceValue> GatineauTransitRead { get; } = [];

        public ReferenceReader FederalVehicle { get; }
        public ReferenceReader OntarioVehicle { get; }
        public ReferenceReader QuebecVehicle { get; }
        public ReferenceReader GatineauVehicle { get; }
        public ReferenceReader OttawaFuel { get; }
        public ReferenceReader GatineauFuel { get; }
        public ReferenceReader OttawaTransit { get; }
        public ReferenceReader GatineauTransit { get; }

        // Every reader, that of the federal vehicle file first, which builds the parameters.
        public IReadOnlyList<ReferenceReader> All =>
            [FederalVehicle, OntarioVehicle, QuebecVehicle, GatineauVehicle, OttawaFuel, GatineauFuel, OttawaTransit, GatineauTransit];
    }

    // The parameters of one year and the cited values of each line and side that reads them.
    private sealed record Translation(
        TransportationParameters Parameters,
        IReadOnlyList<CitedValue> OttawaCarValues,
        IReadOnlyList<CitedValue> GatineauCarValues,
        IReadOnlyList<CitedValue> OttawaTransitValues,
        IReadOnlyList<CitedValue> GatineauTransitValues);
}

// The eight files of the transportation of one year, each of its jurisdiction and its subject.
public sealed record TransportationFiles(
    ReferenceDocument OntarioVehicle,
    ReferenceDocument QuebecVehicle,
    ReferenceDocument GatineauVehicle,
    ReferenceDocument FederalVehicle,
    ReferenceDocument OttawaFuel,
    ReferenceDocument GatineauFuel,
    ReferenceDocument OttawaTransit,
    ReferenceDocument GatineauTransit)
{
    // Refuses a file of another jurisdiction, another subject or another year.
    public void Check()
    {
        foreach (var (document, jurisdiction, subject) in new[]
                 {
                     (OntarioVehicle, Jurisdiction.Ontario, TransportationReference.VehicleSubject),
                     (QuebecVehicle, Jurisdiction.Quebec, TransportationReference.VehicleSubject),
                     (GatineauVehicle, Jurisdiction.Gatineau, TransportationReference.VehicleSubject),
                     (FederalVehicle, Jurisdiction.Federal, TransportationReference.VehicleSubject),
                     (OttawaFuel, Jurisdiction.Ottawa, TransportationReference.FuelSubject),
                     (GatineauFuel, Jurisdiction.Gatineau, TransportationReference.FuelSubject),
                     (OttawaTransit, Jurisdiction.Ottawa, TransportationReference.TransitSubject),
                     (GatineauTransit, Jurisdiction.Gatineau, TransportationReference.TransitSubject),
                 })
        {
            ArgumentNullException.ThrowIfNull(document);
            if (document.Jurisdiction != jurisdiction || document.Subject != subject)
                throw new ArgumentException($"{document.File} is not the file data/<year>/{jurisdiction.ToString().ToLowerInvariant()}/{subject}.json.", nameof(document));
            if (document.Year != FederalVehicle.Year)
                throw new ArgumentException($"{document.File} is not of the year of {FederalVehicle.File}.", nameof(document));
        }
    }
}
