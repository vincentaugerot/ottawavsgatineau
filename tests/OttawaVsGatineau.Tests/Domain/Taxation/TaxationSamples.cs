using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

// Parameters of example for the tests of the domain, in round numbers: the real parameters of a year are tested against the
// reference cases, in tests/OttawaVsGatineau.Tests/Features/Taxation/.
internal static class TaxationSamples
{
    public static Money Dollars(decimal amount) => new(amount);

    public static CppParameters Cpp() => new(
        maximumPensionableEarnings: Dollars(70000m),
        basicExemption: Dollars(3500m),
        baseRate: new Rate(0.05m),
        firstEnhancementRate: new Rate(0.01m),
        additionalMaximumPensionableEarnings: Dollars(80000m),
        secondEnhancementRate: new Rate(0.04m),
        taxTreatment: CppTaxTreatment());

    // The base rate gives the credit, the first enhancement and the whole second enhancement are deducted.
    public static CppTaxTreatment CppTaxTreatment() => new(new Rate(0.05m), new Rate(0.01m), new Rate(1m));

    public static EiParameters Ei() => new(Dollars(65000m), new Rate(0.016m));

    // Brackets of 10 % up to 50 000 $, 20 % up to 100 000 $, then 30 %.
    public static BracketSchedule Brackets() => new(
    [
        new TaxBracket(Dollars(50000m), new Rate(0.10m)),
        new TaxBracket(Dollars(100000m), new Rate(0.20m)),
        new TaxBracket(null, new Rate(0.30m)),
    ]);

    // 15 000 $ up to 150 000 $ of net income, 13 000 $ from 250 000 $, in a straight line between both.
    public static BasicPersonalAmount BasicPersonalAmount() => new(Dollars(15000m), Dollars(13000m), Dollars(150000m), Dollars(250000m));

    public static FederalIncomeTaxParameters FederalIncomeTax() => new(2026, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m));

    public static ComputationStep Step(string lineId, decimal amount) =>
        new(lineId, $"Libellé de {lineId}", "t1", "ligne 1", Dollars(amount));
}
