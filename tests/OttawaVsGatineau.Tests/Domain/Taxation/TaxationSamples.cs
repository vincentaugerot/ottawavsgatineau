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
        secondEnhancementRate: new Rate(0.04m));

    public static EiParameters Ei() => new(Dollars(65000m), new Rate(0.016m));

    public static ComputationStep Step(string lineId, decimal amount) =>
        new(lineId, $"Libellé de {lineId}", "t1", "ligne 1", Dollars(amount));
}
