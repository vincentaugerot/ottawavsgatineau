using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Tests.Features.Taxation;

namespace OttawaVsGatineau.Tests.Features.Childcare;

// The three childcare files written by the tests in the format of data/README.md, every value cited, with the values of 2026 (task 2.9):
// one value left out or changed by its path without "$.", such as "cwelccBaseFee.dailyMaximum" or "childcareTaxCredit.rates[1].rate".
internal static class ChildcareFiles
{
    public const string FederalFile = "data/2026/federal/childcare.json";

    public const string OntarioFile = "data/2026/ontario/childcare.json";

    public const string QuebecFile = "data/2026/quebec/childcare.json";

    public static readonly IReadOnlyDictionary<string, decimal> FederalValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["childcareExpenseDeduction.annualLimitUnder7"] = 8000m,
        ["childcareExpenseDeduction.earnedIncomeLimit.numerator"] = 2m,
        ["childcareExpenseDeduction.earnedIncomeLimit.denominator"] = 3m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> OntarioValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["cwelccBaseFee.dailyMaximum"] = 22m,
        ["childcareTaxCredit.rates[0].upTo"] = 20000m,
        ["childcareTaxCredit.rates[0].rate"] = 0.75m,
        ["childcareTaxCredit.rates[1].upTo"] = 40000m,
        ["childcareTaxCredit.rates[1].rate"] = 0.75m,
        ["childcareTaxCredit.rates[1].reductionPerStep"] = 0.02m,
        ["childcareTaxCredit.rates[1].stepSize"] = 2500m,
        ["childcareTaxCredit.rates[2].rate"] = 0m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> QuebecValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["reducedContribution.dailyRate"] = 9.65m,
        ["reducedContribution.maximumDaysPerYear"] = 261m,
        ["childcareTaxCredit.expenseLimitUnder7"] = 12525m,
        ["childcareTaxCredit.rates[0].upTo"] = 25305m,
        ["childcareTaxCredit.rates[0].rate"] = 0.78m,
        ["childcareTaxCredit.rates[1].upTo"] = 122290m,
        ["childcareTaxCredit.rates[1].rate"] = 0.70m,
        ["childcareTaxCredit.rates[2].rate"] = 0.67m,
    };

    public static string Federal(string? without = null, (string Path, decimal Value)? changed = null) =>
        TaxationFiles.File("childcare", Values(FederalValues, without, changed));

    public static string Ontario(string? without = null, (string Path, decimal Value)? changed = null) =>
        TaxationFiles.File("childcare", Values(OntarioValues, without, changed), "ontario");

    public static string Quebec(string? without = null, (string Path, decimal Value)? changed = null) =>
        TaxationFiles.File("childcare", Values(QuebecValues, without, changed), "quebec");

    // The three childcare files, each valid, one of them replaced when given.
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
