using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;
using OttawaVsGatineau.Tests.Domain.Housing;
using OttawaVsGatineau.Tests.Domain.Sources;
using OttawaVsGatineau.Tests.Domain.Taxation;
using OttawaVsGatineau.Tests.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Comparison;

// Valid values of the module Comparison, which each test changes one field at a time.
internal static class ComparisonSamples
{
    public static readonly ReferenceEdition Edition = new([2026], new string('a', 64));

    public static Household Household(decimal income = 85000m) => new(2026, new Money(income));

    // The cited value of the electricity of Ottawa, of its natural gas, of the electricity of Gatineau and of its heating, each of its own
    // source, recorded on its own day.
    public static readonly CitedValue OttawaElectricityValue = Cited("oeb-grille-tarifaire", 22);

    public static readonly CitedValue OttawaNaturalGasValue = Cited("oeb-enbridge-tarif-1", 23);

    public static readonly CitedValue GatineauElectricityValue = Cited("hq-tarif-d", 24);

    public static readonly CitedValue GatineauHeatingValue = Cited("rncan-bdnce-quebec", 25);

    // A cited rent of each rent that the housing parameters of the tests publish, of grade a, and of grade d in Kanata.
    public static IReadOnlyList<CitedRent> Rents(HousingParameters parameters) =>
    [
        .. Enum.GetValues<City>().SelectMany(city =>
        {
            var rents = parameters.RentsOf(city);
            return new[] { ((string?)null, rents.CityAverage) }
                .Concat(rents.Neighbourhoods.Select(neighbourhood => ((string?)neighbourhood.Neighbourhood.Code, neighbourhood.Rents)))
                .SelectMany(group => group.Item2.Published.Select(bedrooms => new CitedRent(
                    city,
                    group.Item1,
                    bedrooms,
                    group.Item1 == "kanata" ? "d" : "a",
                    SourcesSamples.CitedValue(group.Item2.For(bedrooms)!.Amount, SourcesSamples.Citation(sourceId: $"schl-{city.ToString().ToLowerInvariant()}", recordedOn: SourcesSamples.Today.AddDays(-26))))));
        }),
    ];

    // What the budget reads of Housing: the parameters of the tests, their cited rents, and one cited value per situation.
    public static CitedHousing Housing(HousingParameters? parameters = null)
    {
        var housing = parameters ?? HousingSamples.Parameters();
        return new(housing, Rents(housing), [OttawaElectricityValue], [OttawaNaturalGasValue], [GatineauElectricityValue], [GatineauHeatingValue], Home());
    }

    // The cited values of the house of an owner, one per line and situation, each of its own source, recorded on its own day (task 5.20).
    public static readonly CitedValue OttawaPropertyValue = Cited("ottawa-budget-provisoire-2026", 40);

    public static readonly CitedValue GatineauPropertyValue = Cited("gatineau-taux-taxation-2026", 41);

    public static readonly CitedValue OttawaHouseEnergyValue = Cited("hydro-ottawa-tarifs", 42);

    public static readonly CitedValue GatineauHouseEnergyValue = Cited("hydro-quebec-tarif-d", 43);

    public static readonly CitedValue OttawaPurchaseValue = Cited("ontario-droits-cession-immobiliere", 44);

    public static readonly CitedValue GatineauPurchaseValue = Cited("gatineau-droits-mutation", 45);

    public static readonly CitedValue OttawaFirstHomeValue = Cited("ontario-remboursement-premier-acheteur", 46);

    public static readonly CitedValue GatineauFirstHomeValue = Cited("quebec-credit-acces-propriete", 47);

    public static CitedHome Home() =>
        new(
            [OttawaPropertyValue], [GatineauPropertyValue], [OttawaHouseEnergyValue], [GatineauHouseEnergyValue],
            [OttawaPurchaseValue], [GatineauPurchaseValue], [OttawaFirstHomeValue], [GatineauFirstHomeValue]);

    // The cited value of the cars in Ottawa, in Gatineau, and of the fares of OC Transpo and of the STO, each of its own source, recorded on
    // its own day.
    public static readonly CitedValue OttawaCarValue = Cited("ontario-droits-permis-immatriculation", 30);

    public static readonly CitedValue GatineauCarValue = Cited("saaq-contributions-assurance", 31);

    public static readonly CitedValue OttawaTransitValue = Cited("ottawa-budget-adopte-2026", 32);

    public static readonly CitedValue GatineauTransitValue = Cited("sto-grille-tarifaire-2026", 33);

    // What the budget reads of Transportation: the parameters of the tests, and one cited value per line and side.
    public static CitedTransportation Transportation(TransportationParameters? parameters = null) =>
        new(parameters ?? TransportationSamples.Parameters(), [OttawaCarValue], [GatineauCarValue], [OttawaTransitValue], [GatineauTransitValue]);

    private static CitedValue Cited(string sourceId, int daysAgo) =>
        SourcesSamples.CitedValue(citation: SourcesSamples.Citation(sourceId: sourceId, recordedOn: SourcesSamples.Today.AddDays(-daysAgo)));

    public static LineConfidence Confidence(VerificationStatus status = VerificationStatus.CounterChecked) =>
        new([SourcesSamples.CitedValue(citation: SourcesSamples.Citation(status: status))], SourcesSamples.Today);

    public static ComputationTrace Trace(decimal amount) =>
        new([TaxationSamples.Step("total.taxes-and-contributions", amount)]);

    public static LineItem Line(
        decimal ottawa = 20000m, decimal gatineau = 25000m, string id = LineItem.TaxesAndContributions, LineDirection direction = LineDirection.Paid) =>
        new(id, "Impôts et cotisations", direction, new Money(ottawa), new Money(gatineau), Confidence(), Trace(ottawa), Trace(gatineau));
}
