using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Transportation;

namespace OttawaVsGatineau.Tests.Domain.Transportation;

// The transportation parameters of the tests (task 3.14), simpler than those of data/ so that each figure is checked by hand. Each
// network has two periods in 2026, so that a year reads the fares of the period of each month.
internal static class TransportationSamples
{
    public const int Year = 2026;

    public static Money Dollars(decimal amount) => new(amount);

    public static EffectivePeriod Months(int from, int until, int year = Year) => new(year, from, year, until);

    // Ottawa: a plate at 10 $, a licence of 100 $ for 5 years (20 $ a year), a premium of 2 000 $.
    public static OntarioVehicleFees OntarioFees() => new(Dollars(10m), Dollars(100m), 5, Dollars(2000m));

    // A reduction of 60 $ on the renewals of September 2026 to August 2027: 4/12 in 2026, 20 $ a car.
    public static RegistrationReduction Reduction() => new(new EffectivePeriod(2026, 9, 2027, 8), Dollars(60m));

    // Gatineau: a registration of 250 $, a tax of the City of 90 $, the reduction, a licence of 50 $ a year, a premium of 1 000 $.
    public static QuebecVehicleFees QuebecFees() => new(Dollars(250m), Dollars(90m), [Reduction()], Dollars(50m), Dollars(1000m));

    // OC Transpo: a pass of 100 $ and a fare of 4 $ from January to June, 120 $ and 5 $ from July to December.
    public static TransitNetwork OttawaTransit() =>
        new([new TransitPeriod(Months(1, 6), Dollars(100m), Dollars(4m)), new TransitPeriod(Months(7, 12), Dollars(120m), Dollars(5m))]);

    // The STO: a pass of 90 $ and a fare of 3 $ from January to June, 110 $ and 4 $ from July to December.
    public static TransitNetwork GatineauTransit() =>
        new([new TransitPeriod(Months(1, 6), Dollars(90m), Dollars(3m)), new TransitPeriod(Months(7, 12), Dollars(110m), Dollars(4m))]);

    // 8 L/100 km, 1.50 $ a litre in Ottawa and 1.60 $ in Gatineau: 10 000 km burn 800 L, 1 200 $ and 1 280 $.
    public static TransportationParameters Parameters(int year = Year) =>
        new(year, OntarioFees(), QuebecFees(), 8m, 1.5m, 1.6m, OttawaTransit(), GatineauTransit());
}
