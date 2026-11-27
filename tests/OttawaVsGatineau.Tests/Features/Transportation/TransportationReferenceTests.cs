using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Tests.Features.Housing;

namespace OttawaVsGatineau.Tests.Features.Transportation;

// The translation of the eight files of the transportation (task 3.14): on the real data of data/2026/ as the web project embeds them,
// every value of the vehicle and fuel files read once, and of the transit files every value but the fares of the children; the values of
// each line and side apart; on changed files, the errors of every file at once, each with its file and path. The catalog is changed with
// the helpers of the tests of Housing, which change any file of data/.
public sealed class TransportationReferenceTests
{
    private const string OntarioVehicle = "data/2026/ontario/vehicle.json";
    private const string QuebecVehicle = "data/2026/quebec/vehicle.json";
    private const string GatineauVehicle = "data/2026/gatineau/vehicle.json";
    private const string FederalVehicle = "data/2026/federal/vehicle.json";
    private const string OttawaFuel = "data/2026/ottawa/fuel.json";
    private const string OttawaTransit = "data/2026/ottawa/transit.json";
    private const string GatineauTransit = "data/2026/gatineau/transit.json";

    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly TransportationReference Reference = TransportationReference.From(Catalog);

    [Fact]
    public void Translates_the_eight_files_of_2026_into_the_parameters_of_the_domain()
    {
        Reference.Years.ShouldBe([2026]);
        var parameters = Reference.Parameters(2026);

        parameters.Year.ShouldBe(2026);
        parameters.OntarioVehicle.PlateRenewal.ShouldBe(Money(Jurisdiction.Ontario, TransportationReference.VehicleSubject, TransportationReference.PlateRenewal));
        parameters.OntarioVehicle.DriversLicenceFee.ShouldBe(Money(Jurisdiction.Ontario, TransportationReference.VehicleSubject, TransportationReference.DriversLicenceFee));
        parameters.OntarioVehicle.DriversLicenceValidityYears.ShouldBe(
            (int)Value(Jurisdiction.Ontario, TransportationReference.VehicleSubject, TransportationReference.DriversLicenceValidityYears));
        parameters.OntarioVehicle.InsurancePremium.ShouldBe(Money(Jurisdiction.Ontario, TransportationReference.VehicleSubject, TransportationReference.InsurancePremium));
        parameters.QuebecVehicle.Registration.ShouldBe(Money(Jurisdiction.Quebec, TransportationReference.VehicleSubject, TransportationReference.Registration));
        parameters.QuebecVehicle.RegistrationTax.ShouldBe(Money(Jurisdiction.Gatineau, TransportationReference.VehicleSubject, TransportationReference.RegistrationTax));
        parameters.QuebecVehicle.DriversLicence.ShouldBe(Money(Jurisdiction.Quebec, TransportationReference.VehicleSubject, TransportationReference.QuebecDriversLicence));
        parameters.QuebecVehicle.InsurancePremium.ShouldBe(Money(Jurisdiction.Quebec, TransportationReference.VehicleSubject, TransportationReference.InsurancePremium));
        parameters.QuebecVehicle.RegistrationReductions.Single().Amount
            .ShouldBe(Money(Jurisdiction.Quebec, TransportationReference.VehicleSubject, $"{TransportationReference.RegistrationReductionPeriods}[0].amount"));
        parameters.QuebecVehicle.RegistrationReductions.Single().Period.MonthsIn(2026).ShouldBe(4);
        parameters.FuelConsumptionLitresPer100Kilometres.ShouldBe(Value(Jurisdiction.Federal, TransportationReference.VehicleSubject, TransportationReference.FuelConsumption));
        parameters.OttawaGasolinePricePerLitre.ShouldBe(Value(Jurisdiction.Ottawa, TransportationReference.FuelSubject, TransportationReference.GasolinePrice));
        parameters.GatineauGasolinePricePerLitre.ShouldBe(Value(Jurisdiction.Gatineau, TransportationReference.FuelSubject, TransportationReference.GasolinePrice));
        parameters.OttawaTransit.Periods.Single().AdultMonthlyPass.ShouldBe(Money(Jurisdiction.Ottawa, TransportationReference.TransitSubject, "$.periods[0].adultMonthlyPass"));
        parameters.OttawaTransit.Periods.Single().AdultSingleFare.ShouldBe(Money(Jurisdiction.Ottawa, TransportationReference.TransitSubject, "$.periods[0].adultSingleFare"));
        parameters.GatineauTransit.Periods.Single().AdultMonthlyPass.ShouldBe(Money(Jurisdiction.Gatineau, TransportationReference.TransitSubject, "$.periods[0].adultMonthlyPass"));
        parameters.GatineauTransit.Periods.Single().AdultSingleFare.ShouldBe(Money(Jurisdiction.Gatineau, TransportationReference.TransitSubject, "$.periods[0].adultSingleFare"));
        TransportationReference.Parameters(new TransportationFiles(
                Catalog.Document(2026, Jurisdiction.Ontario, TransportationReference.VehicleSubject),
                Catalog.Document(2026, Jurisdiction.Quebec, TransportationReference.VehicleSubject),
                Catalog.Document(2026, Jurisdiction.Gatineau, TransportationReference.VehicleSubject),
                Catalog.Document(2026, Jurisdiction.Federal, TransportationReference.VehicleSubject),
                Catalog.Document(2026, Jurisdiction.Ottawa, TransportationReference.FuelSubject),
                Catalog.Document(2026, Jurisdiction.Gatineau, TransportationReference.FuelSubject),
                Catalog.Document(2026, Jurisdiction.Ottawa, TransportationReference.TransitSubject),
                Catalog.Document(2026, Jurisdiction.Gatineau, TransportationReference.TransitSubject)))
            .ShouldBe(parameters);
    }

    [Fact]
    public void Reads_every_value_of_the_eight_files_but_the_fares_of_the_children()
    {
        CitedValue[] read =
        [
            .. Reference.OttawaCarValues(2026), .. Reference.GatineauCarValues(2026),
            .. Reference.OttawaTransitValues(2026), .. Reference.GatineauTransitValues(2026),
        ];

        new[]
            {
                (Jurisdiction.Ontario, TransportationReference.VehicleSubject), (Jurisdiction.Quebec, TransportationReference.VehicleSubject),
                (Jurisdiction.Gatineau, TransportationReference.VehicleSubject), (Jurisdiction.Federal, TransportationReference.VehicleSubject),
                (Jurisdiction.Ottawa, TransportationReference.FuelSubject), (Jurisdiction.Gatineau, TransportationReference.FuelSubject),
                (Jurisdiction.Ottawa, TransportationReference.TransitSubject), (Jurisdiction.Gatineau, TransportationReference.TransitSubject),
            }
            .SelectMany(file => Catalog.Document(2026, file.Item1, file.Item2).Values.Select(value => (file, value)))
            .Where(entry => !read.Contains(entry.value.Value))
            .Select(entry => $"{entry.file.Item1}/{entry.file.Item2}: {entry.value.Path}")
            .ShouldBe(
            [
                "Ottawa/transit: $.periods[0].preTeenSingleFare", "Ottawa/transit: $.childFreeUpToAge", "Ottawa/transit: $.preTeenUpToAge",
                "Gatineau/transit: $.periods[0].studentMonthlyPass", "Gatineau/transit: $.periods[0].studentSingleFare",
                "Gatineau/transit: $.childFreeUpToAge", "Gatineau/transit: $.studentUpToAge",
            ],
            ignoreOrder: true);
    }

    [Fact]
    public void Keeps_the_cited_values_of_each_line_and_side_apart()
    {
        var consumption = Catalog.Value(2026, Jurisdiction.Federal, TransportationReference.VehicleSubject, TransportationReference.FuelConsumption);

        Reference.OttawaCarValues(2026).ShouldBe(
        [
            .. Catalog.Document(2026, Jurisdiction.Ontario, TransportationReference.VehicleSubject).Values.Select(value => value.Value),
            consumption,
            Catalog.Value(2026, Jurisdiction.Ottawa, TransportationReference.FuelSubject, TransportationReference.GasolinePrice),
        ],
        ignoreOrder: true);
        Reference.GatineauCarValues(2026).ShouldBe(
        [
            .. Catalog.Document(2026, Jurisdiction.Quebec, TransportationReference.VehicleSubject).Values.Select(value => value.Value),
            Catalog.Value(2026, Jurisdiction.Gatineau, TransportationReference.VehicleSubject, TransportationReference.RegistrationTax),
            consumption,
            Catalog.Value(2026, Jurisdiction.Gatineau, TransportationReference.FuelSubject, TransportationReference.GasolinePrice),
        ],
        ignoreOrder: true);
        Reference.OttawaTransitValues(2026).ShouldContain(Catalog.Value(2026, Jurisdiction.Ottawa, TransportationReference.TransitSubject, "$.periods[0].adultSingleFare"));
        Reference.OttawaTransitValues(2026).ShouldNotContain(value => Reference.GatineauTransitValues(2026).Contains(value));
    }

    [Fact]
    public void Gathers_the_errors_of_every_file_at_once_each_with_its_file_and_path()
    {
        var catalog = HousingData.Catalog(
            (OntarioVehicle, HousingData.Change("driversLicence.validityYears", 2.5m)),
            (QuebecVehicle, HousingData.Remove("insurancePremium")),
            (QuebecVehicle, HousingData.Change("registrationReduction.periods[0].effectiveUntil.month", 13m)),
            (OttawaTransit, HousingData.Change("periods[0].effectiveUntil.month", 6m)),
            (GatineauTransit, HousingData.Change("periods[0].adultSingleFare", 0m)));

        var errors = Should.Throw<ReferenceDataException>(() => TransportationReference.From(catalog)).Errors;

        errors.ShouldContain(error => error.StartsWith($"{QuebecVehicle}: {TransportationReference.InsurancePremium}", StringComparison.Ordinal));
        errors.ShouldContain(error => error.StartsWith($"{OntarioVehicle}: $", StringComparison.Ordinal) && error.Contains("not a whole number", StringComparison.Ordinal));
        errors.ShouldContain(error => error.StartsWith($"{QuebecVehicle}: {TransportationReference.RegistrationReductionPeriods}[0]", StringComparison.Ordinal));
        errors.ShouldContain(error => error.StartsWith($"{OttawaTransit}: {TransportationReference.Periods}", StringComparison.Ordinal) && error.Contains("2026", StringComparison.Ordinal));
        errors.ShouldContain(error => error.StartsWith($"{GatineauTransit}: {TransportationReference.Periods}[0]", StringComparison.Ordinal));
    }

    [Fact]
    public void Refuses_a_consumption_that_the_domain_refuses_naming_the_federal_file()
    {
        Should.Throw<ReferenceDataException>(() => TransportationReference.From(HousingData.Catalog((FederalVehicle, HousingData.Change("fuelConsumptionLitresPer100Kilometres", 0m)))))
            .Errors.ShouldContain(error => error.StartsWith($"{FederalVehicle}: $", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(OntarioVehicle)]
    [InlineData(GatineauVehicle)]
    [InlineData(OttawaFuel)]
    [InlineData(GatineauTransit)]
    public void Has_no_parameters_for_a_year_without_one_of_its_eight_files(string file)
    {
        var reference = TransportationReference.From(HousingData.Without(file));

        reference.Years.ShouldBeEmpty();
        Should.Throw<KeyNotFoundException>(() => reference.Parameters(2026)).Message.ShouldContain(FederalVehicle);
    }

    [Fact]
    public void Refuses_files_of_another_jurisdiction_or_subject()
    {
        var ottawaFuel = Catalog.Document(2026, Jurisdiction.Ottawa, TransportationReference.FuelSubject);

        Should.Throw<ArgumentException>(() => TransportationReference.Parameters(new TransportationFiles(
            ottawaFuel, ottawaFuel, ottawaFuel, ottawaFuel, ottawaFuel, ottawaFuel, ottawaFuel, ottawaFuel)));
    }

    private static decimal Value(Jurisdiction jurisdiction, string subject, string path) => Catalog.Value(2026, jurisdiction, subject, path).Value;

    private static Money Money(Jurisdiction jurisdiction, string subject, string path) => new(Value(jurisdiction, subject, path));
}
