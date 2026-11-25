using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Benefits;

// The three benefits files written by the tests in the format of data/README.md, every value cited, with the values of 2026 that the
// translation reads (tasks 2.10 and 2.11): one value left out or changed by its path without "$.", such as
// "ontarioChildBenefit.maximumPerChild" or "canadaChildBenefit.reductions[1].firstRate".
internal static class BenefitsFiles
{
    public const string FederalFile = "data/2026/federal/benefits.json";

    public const string OntarioFile = "data/2026/ontario/benefits.json";

    public const string QuebecFile = "data/2026/quebec/benefits.json";

    public static readonly IReadOnlyDictionary<string, decimal> FederalValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["canadaChildBenefit.maximumPerChildUnder6"] = 8157m,
        ["canadaChildBenefit.maximumPerChild6To17"] = 6883m,
        ["canadaChildBenefit.firstReductionThreshold"] = 38237m,
        ["canadaChildBenefit.secondReductionThreshold"] = 82847m,
        ["canadaChildBenefit.reductions[0].firstRate"] = 0.07m,
        ["canadaChildBenefit.reductions[0].secondBaseAmount"] = 3123m,
        ["canadaChildBenefit.reductions[0].secondRate"] = 0.032m,
        ["canadaChildBenefit.reductions[1].firstRate"] = 0.135m,
        ["canadaChildBenefit.reductions[1].secondBaseAmount"] = 6022m,
        ["canadaChildBenefit.reductions[1].secondRate"] = 0.057m,
        ["canadaChildBenefit.reductions[2].firstRate"] = 0.19m,
        ["canadaChildBenefit.reductions[2].secondBaseAmount"] = 8476m,
        ["canadaChildBenefit.reductions[2].secondRate"] = 0.08m,
        ["canadaChildBenefit.reductions[3].firstRate"] = 0.23m,
        ["canadaChildBenefit.reductions[3].secondBaseAmount"] = 10260m,
        ["canadaChildBenefit.reductions[3].secondRate"] = 0.095m,
        ["groceriesAndEssentialsBenefit.adultAmount"] = 445m,
        ["groceriesAndEssentialsBenefit.spouseAmount"] = 445m,
        ["groceriesAndEssentialsBenefit.childAmount"] = 234m,
        ["groceriesAndEssentialsBenefit.singleParentFirstChildAmount"] = 445m,
        ["groceriesAndEssentialsBenefit.singleSupplement.maximum"] = 234m,
        ["groceriesAndEssentialsBenefit.singleSupplement.phaseInThreshold"] = 11564m,
        ["groceriesAndEssentialsBenefit.singleSupplement.phaseInRate"] = 0.02m,
        ["groceriesAndEssentialsBenefit.reductionThreshold"] = 46432m,
        ["groceriesAndEssentialsBenefit.reductionRate"] = 0.05m,
        ["canadaWorkersBenefit.workingIncomeThreshold"] = 3000m,
        ["canadaWorkersBenefit.phaseInRate"] = 0.27m,
        ["canadaWorkersBenefit.single.maximum"] = 1665m,
        ["canadaWorkersBenefit.single.reductionThreshold"] = 27392m,
        ["canadaWorkersBenefit.family.maximum"] = 2869m,
        ["canadaWorkersBenefit.family.reductionThreshold"] = 31251m,
        ["canadaWorkersBenefit.reductionRate"] = 0.15m,
        ["canadaWorkersBenefit.secondEarnerExemption"] = 16714m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> OntarioValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["ontarioChildBenefit.maximumPerChild"] = 1760m,
        ["ontarioChildBenefit.reductionThreshold"] = 26865m,
        ["ontarioChildBenefit.reductionRate"] = 0.08m,
        ["salesTaxCredit.amountPerPerson"] = 378m,
        ["salesTaxCredit.singleReductionThreshold"] = 29047m,
        ["salesTaxCredit.familyReductionThreshold"] = 36309m,
        ["salesTaxCredit.reductionRate"] = 0.04m,
        ["energyAndPropertyTaxCredit.rentOccupancyCostRate"] = 0.2m,
        ["energyAndPropertyTaxCredit.energyComponentMaximum"] = 290m,
        ["energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRate"] = 0.1m,
        ["energyAndPropertyTaxCredit.propertyTaxComponent.occupancyCostRateMaximum"] = 944m,
        ["energyAndPropertyTaxCredit.propertyTaxComponent.baseAmount"] = 73m,
        ["energyAndPropertyTaxCredit.singleReductionThreshold"] = 29047m,
        ["energyAndPropertyTaxCredit.familyReductionThreshold"] = 36309m,
        ["energyAndPropertyTaxCredit.reductionRate"] = 0.02m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> QuebecValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["schoolSuppliesSupplement.amount"] = 127m,
        ["schoolSuppliesSupplement.minimumAge"] = 4m,
        ["schoolSuppliesSupplement.maximumAge"] = 16m,
        ["schoolSuppliesSupplement.ageDate.month"] = 9m,
        ["schoolSuppliesSupplement.ageDate.day"] = 30m,
        ["solidarityCredit.qstComponent.baseAmount"] = 363m,
        ["solidarityCredit.qstComponent.spouseAmount"] = 363m,
        ["solidarityCredit.qstComponent.livingAloneAmount"] = 172m,
        ["solidarityCredit.housingComponent.coupleAmount"] = 906m,
        ["solidarityCredit.housingComponent.singleOrSingleParentAmount"] = 746m,
        ["solidarityCredit.housingComponent.amountPerChild"] = 158m,
        ["solidarityCredit.reductionThreshold"] = 43195m,
        ["solidarityCredit.reductionRate"] = 0.06m,
        ["solidarityCredit.singleComponentReductionRate"] = 0.03m,
        ["workPremium.oneAdult.workIncomeExclusion"] = 2400m,
        ["workPremium.oneAdult.reductionThreshold"] = 12808m,
        ["workPremium.oneAdult.rateWithoutChild"] = 0.116m,
        ["workPremium.oneAdult.rateWithChild"] = 0.3m,
        ["workPremium.oneAdult.maximumWithoutChild"] = 1207.33m,
        ["workPremium.oneAdult.maximumWithChild"] = 3122.4m,
        ["workPremium.couple.workIncomeExclusion"] = 3600m,
        ["workPremium.couple.reductionThreshold"] = 19828m,
        ["workPremium.couple.rateWithoutChild"] = 0.116m,
        ["workPremium.couple.rateWithChild"] = 0.25m,
        ["workPremium.couple.maximumWithoutChild"] = 1882.45m,
        ["workPremium.couple.maximumWithChild"] = 4057m,
        ["workPremium.reductionRate"] = 0.1m,
    };

    public static string Federal(string? without = null, (string Path, decimal Value)? changed = null) =>
        TaxationFiles.File("benefits", Values(FederalValues, without, changed));

    public static string Ontario(string? without = null, (string Path, decimal Value)? changed = null) =>
        TaxationFiles.File("benefits", Values(OntarioValues, without, changed), "ontario");

    public static string Quebec(string? without = null, (string Path, decimal Value)? changed = null) =>
        TaxationFiles.File("benefits", Values(QuebecValues, without, changed), "quebec");

    // The three benefits files, each valid, one of them replaced when given.
    public static ReferenceCatalog AllFiles(params (string Path, string Content)[] replaced)
    {
        (string Path, string Content)[] valid = [(FederalFile, Federal()), (OntarioFile, Ontario()), (QuebecFile, Quebec())];
        return TaxationFiles.Catalog([.. valid.Select(file => replaced.FirstOrDefault(other => other.Path == file.Path) is { Path: not null } other ? other : file)]);
    }

    private static Dictionary<string, decimal> Values(IReadOnlyDictionary<string, decimal> valid, string? without, (string Path, decimal Value)? changed)
    {
        var values = new Dictionary<string, decimal>(valid, StringComparer.Ordinal);
        if (without is not null && !values.Remove(without))
            throw new ArgumentException($"No value at {without}.", nameof(without));
        if (changed is { } change)
            values[change.Path] = change.Value;
        return values;
    }
}
