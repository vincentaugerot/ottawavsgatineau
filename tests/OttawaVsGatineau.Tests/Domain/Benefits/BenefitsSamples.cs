using OttawaVsGatineau.Domain.Benefits;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Benefits;

// The benefits parameters of the tests (task 2.15), rounder than those of data/ so that each figure is checked by hand.
internal static class BenefitsSamples
{
    public static Money Dollars(decimal amount) => new(amount);

    public static Rate Percent(decimal percent) => new(percent / 100m);

    // 7 000 $ per child under 6, 6 000 $ from 6 to 17, reduced above 40 000 $ then 80 000 $; each fixed amount is the first rate of
    // the whole first band.
    public static CanadaChildBenefit CanadaChild() => new(
        Dollars(7000m),
        Dollars(6000m),
        Dollars(40000m),
        Dollars(80000m),
        CanadaChildReductions());

    // The reductions of one, two, three, then four children or more.
    public static CanadaChildBenefitReduction[] CanadaChildReductions() =>
    [
        new CanadaChildBenefitReduction(Percent(7m), Dollars(2800m), Percent(3m)),
        new CanadaChildBenefitReduction(Percent(13m), Dollars(5200m), Percent(5m)),
        new CanadaChildBenefitReduction(Percent(19m), Dollars(7600m), Percent(8m)),
        new CanadaChildBenefitReduction(Percent(23m), Dollars(9200m), Percent(9m)),
    ];

    // 400 $ per adult and for the spouse, 200 $ per child, 400 $ for the first child of a parent alone, a supplement of 200 $ phased in
    // at 2 % above 10 000 $, reduced at 5 % above 45 000 $.
    public static GroceriesAndEssentialsBenefit Groceries() => new(
        Dollars(400m), Dollars(400m), Dollars(200m), Dollars(400m), Dollars(200m), Dollars(10000m), Percent(2m), Dollars(45000m), Percent(5m));

    // 27 % above 3 000 $, up to 1 600 $ alone or 2 800 $ for a family, reduced at 15 % above 25 000 $ or 30 000 $, 15 000 $ exempted
    // for the second earner.
    public static CanadaWorkersBenefit Workers() => new(
        Dollars(3000m),
        Percent(27m),
        new CanadaWorkersBenefitAmounts(Dollars(1600m), Dollars(25000m)),
        new CanadaWorkersBenefitAmounts(Dollars(2800m), Dollars(30000m)),
        Percent(15m),
        Dollars(15000m));

    // 1 700 $ per child, reduced at 8 % above 25 000 $.
    public static OntarioChildBenefit OntarioChild() => new(Dollars(1700m), Dollars(25000m), Percent(8m));

    // 400 $ per person, reduced at 4 % above 30 000 $ alone or 36 000 $ for a family.
    public static OntarioSalesTaxCredit OntarioSalesTax() => new(Dollars(400m), Dollars(30000m), Dollars(36000m), Percent(4m));

    // An occupancy cost of 20 % of the rent, an energy component of 300 $ at most, a property tax component of 70 $ plus 10 % of the
    // occupancy cost up to 900 $, reduced at 2 % above 30 000 $ alone or 36 000 $ for a family.
    public static OntarioEnergyAndPropertyTaxCredit OntarioEnergyProperty() => new(
        Percent(20m), Dollars(300m), Percent(10m), Dollars(900m), Dollars(70m), Dollars(30000m), Dollars(36000m), Percent(2m));

    // 120 $ per child of 4 to 16 on September 30.
    public static SchoolSuppliesSupplement SchoolSupplies() => new(Dollars(120m), 4, 16, 9, 30);

    // A QST component of 350 $ plus 350 $ for the spouse or 170 $ for a person living alone, a housing component of 900 $ for a couple
    // or 750 $ alone plus 150 $ per child, reduced at 6 % above 40 000 $, at 3 % for the QST component alone.
    public static SolidarityCredit Solidarity(decimal housingSingleAmount = 750m) => new(
        Dollars(350m), Dollars(350m), Dollars(170m), Dollars(900m), Dollars(housingSingleAmount), Dollars(150m), Dollars(40000m), Percent(6m), Percent(3m));

    // An adult alone: 11.6 % (30 % with a child) of the work income above 2 400 $ up to 12 000 $; a couple: 11.6 % (25 %) above 3 600 $
    // up to 20 000 $; each maximum the rate of the whole band; reduced at 10 % of the family income above the same threshold.
    public static WorkPremium WorkPremium() => new(OneAdult(), CoupleSchedule(), Percent(10m));

    public static WorkPremiumSchedule OneAdult() =>
        new(Dollars(2400m), Dollars(12000m), Percent(11.6m), Percent(30m), Dollars(1113.60m), Dollars(2880m));

    public static WorkPremiumSchedule CoupleSchedule() =>
        new(Dollars(3600m), Dollars(20000m), Percent(11.6m), Percent(25m), Dollars(1902.40m), Dollars(4100m));

    public static BenefitsParameters Parameters(int year = 2026) => new(
        year, CanadaChild(), Groceries(), Workers(), OntarioChild(), OntarioSalesTax(), OntarioEnergyProperty(), SchoolSupplies(), Solidarity(), WorkPremium());
}
