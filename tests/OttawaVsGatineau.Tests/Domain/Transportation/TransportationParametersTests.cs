using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

public sealed class TransportationParametersTests
{
    private static readonly Car[] TwoCars = [new(10000), new(5000)];

    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Year.ShouldBe(ValidYear);
        value.OntarioVehicle.ShouldBe(ValidOntarioVehicle);
        value.QuebecVehicle.ShouldBe(ValidQuebecVehicle);
        value.FuelConsumptionLitresPer100Kilometres.ShouldBe(ValidFuelConsumptionLitresPer100Kilometres);
        value.OttawaGasolinePricePerLitre.ShouldBe(ValidOttawaGasolinePricePerLitre);
        value.GatineauGasolinePricePerLitre.ShouldBe(ValidGatineauGasolinePricePerLitre);
        value.OttawaTransit.ShouldBe(ValidOttawaTransit);
        value.GatineauTransit.ShouldBe(ValidGatineauTransit);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_missing_fees_and_a_year_out_of_the_calendar()
    {
        Should.Throw<DomainException>(() => Create(0, ValidOntarioVehicle, ValidQuebecVehicle, 8m, 1.5m, 1.6m, ValidOttawaTransit, ValidGatineauTransit));
        Should.Throw<DomainException>(() => Create(ValidYear, null!, ValidQuebecVehicle, 8m, 1.5m, 1.6m, ValidOttawaTransit, ValidGatineauTransit));
        Should.Throw<DomainException>(() => Create(ValidYear, ValidOntarioVehicle, null!, 8m, 1.5m, 1.6m, ValidOttawaTransit, ValidGatineauTransit));
    }

    [Theory]
    [InlineData(0, 1.5, 1.6)]
    [InlineData(8, 0, 1.6)]
    [InlineData(8, 1.5, -1)]
    public void Refuses_a_consumption_or_a_price_not_above_zero(decimal consumption, decimal ottawa, decimal gatineau)
    {
        Should.Throw<DomainException>(() => Create(ValidYear, ValidOntarioVehicle, ValidQuebecVehicle, consumption, ottawa, gatineau, ValidOttawaTransit, ValidGatineauTransit));
    }

    [Fact]
    public void Refuses_fares_missing_or_that_do_not_cover_the_year()
    {
        Should.Throw<DomainException>(() => Create(2027, ValidOntarioVehicle, ValidQuebecVehicle, 8m, 1.5m, 1.6m, ValidOttawaTransit, ValidGatineauTransit));
        Should.Throw<DomainException>(() => Create(ValidYear, ValidOntarioVehicle, ValidQuebecVehicle, 8m, 1.5m, 1.6m, null!, ValidGatineauTransit));
        Should.Throw<DomainException>(() => Create(ValidYear, ValidOntarioVehicle, ValidQuebecVehicle, 8m, 1.5m, 1.6m, ValidOttawaTransit, new TransitNetwork([ValidGatineauTransit.Periods[0]])));
    }

    // Two cars of 10 000 km and 5 000 km and one adult in Ottawa: one licence, on the first car; each car at 8 L/100 km and 1.50 $.
    [Fact]
    public void Costs_the_cars_of_Ottawa_with_a_licence_per_car_at_most_one_per_adult()
    {
        var cost = Valid().OttawaCars(TwoCars, 1);

        cost.Cars.ShouldBe(
        [
            new OttawaCarYear(new Money(10m), new Money(20m), new Money(2000m), new Money(1200m)),
            new OttawaCarYear(new Money(10m), Money.Zero, new Money(2000m), new Money(600m)),
        ]);
        cost.Total.ShouldBe(new Money(5840m));
        Valid().OttawaCars([new Car(10000)], 2).DriversLicence.ShouldBe(new Money(20m));
    }

    // Two cars and two adults in Gatineau: a licence each, the reduction of 20 $ each in 2026, at 1.60 $ the litre.
    [Fact]
    public void Costs_the_cars_of_Gatineau_with_their_reduction_in_the_year()
    {
        var cost = Valid().GatineauCars(TwoCars, 2);

        cost.Cars.ShouldBe(
        [
            new GatineauCarYear(new Money(250m), new Money(90m), new Money(20m), new Money(50m), new Money(1000m), new Money(1280m)),
            new GatineauCarYear(new Money(250m), new Money(90m), new Money(20m), new Money(50m), new Money(1000m), new Money(640m)),
        ]);
        cost.Total.ShouldBe(new Money(4660m));
    }

    [Fact]
    public void Refuses_no_car_or_a_household_of_no_adult()
    {
        Should.Throw<DomainException>(() => Valid().OttawaCars([], 1));
        Should.Throw<DomainException>(() => Valid().GatineauCars(TwoCars, 0));
        Should.Throw<DomainException>(() => Valid().GatineauCars(TwoCars, 3));
    }

    // Three days at the office, 312 fares. In Ottawa, on its side: 1 320 $ of passes, 1 404 $ of fares; across the river, 156 fares at
    // each network, 702 $ + 546 $ = 1 248 $. In Gatineau, on its side: 1 200 $ of passes, 1 092 $ of fares; across the river, 1 248 $.
    [Theory]
    [InlineData(true, false, 1320, 1404, 1320)]
    [InlineData(true, true, 1320, 1248, 1248)]
    [InlineData(false, false, 1200, 1092, 1092)]
    [InlineData(false, true, 1200, 1248, 1200)]
    public void Costs_the_public_transit_of_an_adult_on_its_side_or_across_the_river(bool ottawa, bool across, decimal passes, decimal fares, decimal total)
    {
        var commute = new TransitCommute(2);
        var cost = ottawa ? Valid().OttawaTransitOf(commute, across) : Valid().GatineauTransitOf(commute, across);

        cost.ShouldBe(new AdultTransitCost(new Money(passes), new Money(fares)));
        cost.Total.ShouldBe(new Money(total));
    }

    [Fact]
    public void Costs_nothing_to_an_adult_who_teleworks_every_day()
    {
        Valid().OttawaTransitOf(new TransitCommute(5), true).Total.ShouldBe(Money.Zero);
    }

    // A valid TransportationParameters, built anew at each call from the valid value of each field below.
    private static TransportationParameters Valid() => Create(ValidYear, ValidOntarioVehicle, ValidQuebecVehicle, ValidFuelConsumptionLitresPer100Kilometres, ValidOttawaGasolinePricePerLitre, ValidGatineauGasolinePricePerLitre, ValidOttawaTransit, ValidGatineauTransit);

    private static TransportationParameters Create(int year, OntarioVehicleFees ontarioVehicle, QuebecVehicleFees quebecVehicle, decimal fuelConsumptionLitresPer100Kilometres, decimal ottawaGasolinePricePerLitre, decimal gatineauGasolinePricePerLitre, TransitNetwork ottawaTransit, TransitNetwork gatineauTransit) =>
        new(year, ontarioVehicle, quebecVehicle, fuelConsumptionLitresPer100Kilometres, ottawaGasolinePricePerLitre, gatineauGasolinePricePerLitre, ottawaTransit, gatineauTransit);

    private static int ValidYear => TransportationSamples.Year;
    private static OntarioVehicleFees ValidOntarioVehicle => TransportationSamples.OntarioFees();
    private static QuebecVehicleFees ValidQuebecVehicle => TransportationSamples.QuebecFees();
    private static decimal ValidFuelConsumptionLitresPer100Kilometres => 8m;
    private static decimal ValidOttawaGasolinePricePerLitre => 1.5m;
    private static decimal ValidGatineauGasolinePricePerLitre => 1.6m;
    private static TransitNetwork ValidOttawaTransit => TransportationSamples.OttawaTransit();
    private static TransitNetwork ValidGatineauTransit => TransportationSamples.GatineauTransit();
}
