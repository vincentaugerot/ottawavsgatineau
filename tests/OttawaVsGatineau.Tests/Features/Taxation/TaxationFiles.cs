using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Tests.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The files of Taxation written by the tests in the format of data/README.md, every value cited, with the values of 2026: one value
// left out or changed by its path without "$.", such as "cpp.taxTreatment.creditRate" or "brackets[1].upTo".
internal static class TaxationFiles
{
    public const string PayrollFile = "data/2026/federal/payroll.json";

    public const string QuebecPayrollFile = "data/2026/quebec/payroll.json";

    public const string IncomeTaxFile = "data/2026/federal/income-tax.json";

    public const string OntarioIncomeTaxFile = "data/2026/ontario/income-tax.json";

    public const string QuebecIncomeTaxFile = "data/2026/quebec/income-tax.json";

    public const string FederalSettlementFile = "data/2026/federal/settlement.json";

    public const string QuebecSettlementFile = "data/2026/quebec/settlement.json";

    public const string FederalWithholdingFile = "data/2026/federal/withholding.json";

    public const string OntarioWithholdingFile = "data/2026/ontario/withholding.json";

    public const string QuebecWithholdingFile = "data/2026/quebec/withholding.json";

    // The household basket and its sales taxes (task 3.9).
    public const string HouseholdSpendingFile = "data/2026/federal/household-spending.json";

    public const string FederalSalesTaxFile = "data/2026/federal/sales-tax.json";

    public const string OntarioSalesTaxFile = "data/2026/ontario/sales-tax.json";

    public const string QuebecSalesTaxFile = "data/2026/quebec/sales-tax.json";

    public static readonly IReadOnlyDictionary<string, decimal> PayrollValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["cpp.maximumPensionableEarnings"] = 74600m,
        ["cpp.basicExemption"] = 3500m,
        ["cpp.baseRate"] = 0.0495m,
        ["cpp.firstEnhancementRate"] = 0.01m,
        ["cpp.additionalMaximumPensionableEarnings"] = 85000m,
        ["cpp.secondEnhancementRate"] = 0.04m,
        ["cpp.taxTreatment.creditRate"] = 0.0495m,
        ["cpp.taxTreatment.deductionRate"] = 0.01m,
        ["cpp.taxTreatment.secondEnhancementDeductedShare"] = 1m,
        ["ei.maximumInsurableEarnings"] = 68900m,
        ["ei.employeeRate"] = 0.0163m,
        ["ei.quebecEmployeeRate"] = 0.013m,
        ["cpp.quebecTaxTreatment.deductionRate"] = 0.01m,
        ["cpp.quebecTaxTreatment.secondEnhancementDeductedShare"] = 1m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> QuebecPayrollValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["qpp.maximumPensionableEarnings"] = 74600m,
        ["qpp.basicExemption"] = 3500m,
        ["qpp.baseRate"] = 0.053m,
        ["qpp.firstEnhancementRate"] = 0.01m,
        ["qpp.additionalMaximumPensionableEarnings"] = 85000m,
        ["qpp.secondEnhancementRate"] = 0.04m,
        ["qpp.federalTaxTreatment.creditRate"] = 0.053m,
        ["qpp.federalTaxTreatment.deductionRate"] = 0.01m,
        ["qpp.federalTaxTreatment.secondEnhancementDeductedShare"] = 1m,
        ["qpp.quebecTaxTreatment.deductionRate"] = 0.01m,
        ["qpp.quebecTaxTreatment.secondEnhancementDeductedShare"] = 1m,
        ["qpip.maximumInsurableEarnings"] = 103000m,
        ["qpip.employeeRate"] = 0.0043m,
        ["qpip.federalTaxTreatment.creditShare"] = 1m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> IncomeTaxValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["brackets[0].upTo"] = 58523m,
        ["brackets[0].rate"] = 0.14m,
        ["brackets[1].upTo"] = 117045m,
        ["brackets[1].rate"] = 0.205m,
        ["brackets[2].rate"] = 0.26m,
        ["nonRefundableCreditRate"] = 0.14m,
        ["basicPersonalAmount.maximum"] = 16452m,
        ["basicPersonalAmount.minimum"] = 14829m,
        ["basicPersonalAmount.reductionStartsAbove"] = 181440m,
        ["basicPersonalAmount.reductionEndsAt"] = 258482m,
        ["canadaEmploymentAmount"] = 1501m,
        ["quebecAbatementRate"] = 0.165m,
        ["spouseAmount.maximum"] = 16452m,
        ["spouseAmount.minimum"] = 14829m,
        ["eligibleDependantAmount.maximum"] = 16452m,
        ["eligibleDependantAmount.minimum"] = 14829m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> OntarioIncomeTaxValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["brackets[0].upTo"] = 53891m,
        ["brackets[0].rate"] = 0.0505m,
        ["brackets[1].upTo"] = 107785m,
        ["brackets[1].rate"] = 0.0915m,
        ["brackets[2].rate"] = 0.1116m,
        ["nonRefundableCreditRate"] = 0.0505m,
        ["basicPersonalAmount"] = 12989m,
        ["surtax[0].threshold"] = 5818m,
        ["surtax[0].rate"] = 0.20m,
        ["surtax[1].threshold"] = 7446m,
        ["surtax[1].rate"] = 0.36m,
        ["healthPremium[0].threshold"] = 20000m,
        ["healthPremium[0].rate"] = 0.06m,
        ["healthPremium[0].maximum"] = 300m,
        ["healthPremium[1].threshold"] = 36000m,
        ["healthPremium[1].base"] = 300m,
        ["healthPremium[1].rate"] = 0.06m,
        ["healthPremium[1].maximum"] = 450m,
        ["taxReduction.basicAmount"] = 300m,
        ["taxReduction.multiplier"] = 2m,
        ["lowIncomeTaxCredit.maximum"] = 875m,
        ["lowIncomeTaxCredit.employmentIncomeRate"] = 0.0505m,
        ["lowIncomeTaxCredit.reductionRate"] = 0.05m,
        ["lowIncomeTaxCredit.individualThreshold"] = 32500m,
        ["lowIncomeTaxCredit.familyThreshold"] = 65000m,
        ["spouseAmount.baseAmount"] = 12132m,
        ["spouseAmount.maximum"] = 11029m,
        ["eligibleDependantAmount.baseAmount"] = 12132m,
        ["eligibleDependantAmount.maximum"] = 11029m,
        ["taxReduction.dependantChildAmount"] = 554m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> QuebecIncomeTaxValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["brackets[0].upTo"] = 54345m,
        ["brackets[0].rate"] = 0.14m,
        ["brackets[1].upTo"] = 108680m,
        ["brackets[1].rate"] = 0.19m,
        ["brackets[2].upTo"] = 132245m,
        ["brackets[2].rate"] = 0.24m,
        ["brackets[3].rate"] = 0.2575m,
        ["nonRefundableCreditRate"] = 0.14m,
        ["basicPersonalAmount"] = 18952m,
        ["workerDeduction.rate"] = 0.06m,
        ["workerDeduction.maximum"] = 1450m,
        ["livingAloneAmount.amount"] = 2172m,
        ["livingAloneAmount.reductionThreshold"] = 42955m,
        ["livingAloneAmount.reductionRate"] = 0.1875m,
    };

    // The values of the settlement files: the thresholds of the payroll of the commuter and of the reverse case (task 2.4), the transfer
    // to Quebec, the instalments and the date of the Quebec balance of their cash flow (task 2.5).
    public static readonly IReadOnlyDictionary<string, decimal> FederalSettlementValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["eiOverpayment.minimumInsurableEarnings"] = 2000m,
        ["quebecTaxTransfer.maximumShare"] = 0.45m,
        ["instalments.quebecResidentThreshold"] = 1800m,
        ["instalments.otherResidentThreshold"] = 3000m,
        ["instalments.dueDates[0].month"] = 3m,
        ["instalments.dueDates[0].day"] = 15m,
        ["instalments.dueDates[1].month"] = 6m,
        ["instalments.dueDates[1].day"] = 15m,
        ["instalments.dueDates[2].month"] = 9m,
        ["instalments.dueDates[2].day"] = 15m,
        ["instalments.dueDates[3].month"] = 12m,
        ["instalments.dueDates[3].day"] = 15m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> QuebecSettlementValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["qpipOutsideQuebec.minimumWorkIncome"] = 2000m,
        ["instalments.threshold"] = 1800m,
        ["instalments.dueDates[0].month"] = 3m,
        ["instalments.dueDates[0].day"] = 15m,
        ["instalments.dueDates[1].month"] = 6m,
        ["instalments.dueDates[1].day"] = 15m,
        ["instalments.dueDates[2].month"] = 9m,
        ["instalments.dueDates[2].day"] = 15m,
        ["instalments.dueDates[3].month"] = 12m,
        ["instalments.dueDates[3].day"] = 15m,
        ["balanceDueDate.month"] = 4m,
        ["balanceDueDate.day"] = 30m,
    };

    // The constants of the withholding formulas, one per bracket of the income tax files above: the tax of the brackets below at the
    // rate of each one, rounded to the dollar.
    public static readonly IReadOnlyDictionary<string, decimal> FederalWithholdingValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["taxConstants[0]"] = 0m,
        ["taxConstants[1]"] = 3804m,
        ["taxConstants[2]"] = 10241m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> OntarioWithholdingValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["taxConstants[0]"] = 0m,
        ["taxConstants[1]"] = 2210m,
        ["taxConstants[2]"] = 4376m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> QuebecWithholdingValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["taxConstants[0]"] = 0m,
        ["taxConstants[1]"] = 2717m,
        ["taxConstants[2]"] = 8151m,
        ["taxConstants[3]"] = 10465m,
    };

    // The household basket of the sample of SalesTaxSamples (tests/OttawaVsGatineau.Tests/Domain/Taxation): the price indexes of 2023
    // to 2025, the deciles and the quintiles, the spending of the types of household and the food purchased from stores, of which the
    // federal file makes the candies taxable.
    public static readonly IReadOnlyDictionary<string, decimal> HouseholdSpendingValues = SpendingValues();

    public static readonly IReadOnlyDictionary<string, decimal> FederalSalesTaxValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["gstRate"] = 0.05m,
        ["taxableStoreFood.candies"] = 0.5m,
    };

    public static readonly IReadOnlyDictionary<string, decimal> OntarioSalesTaxValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["hstRate"] = 0.13m,
        ["pointOfSaleRebates.books"] = 0.08m,
        ["pointOfSaleRebates.childrensClothing"] = 0.08m,
    };

    // The QST of the other paper articles: 9,975 % from January 2026 to July 14, then none from July 15 to December.
    public static readonly IReadOnlyDictionary<string, decimal> QuebecSalesTaxValues = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["qstRate"] = 0.09975m,
        ["basketRates.books"] = 0m,
        ["basketRates.otherPaperArticles.periods[0].effectiveFrom.year"] = 2026m,
        ["basketRates.otherPaperArticles.periods[0].effectiveFrom.month"] = 1m,
        ["basketRates.otherPaperArticles.periods[0].effectiveUntil.year"] = 2026m,
        ["basketRates.otherPaperArticles.periods[0].effectiveUntil.month"] = 7m,
        ["basketRates.otherPaperArticles.periods[0].effectiveUntil.day"] = 14m,
        ["basketRates.otherPaperArticles.periods[0].rate"] = 0.09975m,
        ["basketRates.otherPaperArticles.periods[1].effectiveFrom.year"] = 2026m,
        ["basketRates.otherPaperArticles.periods[1].effectiveFrom.month"] = 7m,
        ["basketRates.otherPaperArticles.periods[1].effectiveFrom.day"] = 15m,
        ["basketRates.otherPaperArticles.periods[1].effectiveUntil.year"] = 2026m,
        ["basketRates.otherPaperArticles.periods[1].effectiveUntil.month"] = 12m,
        ["basketRates.otherPaperArticles.periods[1].rate"] = 0m,
    };

    public static string HouseholdSpending(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("household-spending", Values(HouseholdSpendingValues, without, changed));

    public static string FederalSalesTax(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("sales-tax", Values(FederalSalesTaxValues, without, changed));

    public static string OntarioSalesTax(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("sales-tax", Values(OntarioSalesTaxValues, without, changed), "ontario");

    public static string QuebecSalesTax(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("sales-tax", Values(QuebecSalesTaxValues, without, changed), "quebec");

    private static Dictionary<string, decimal> SpendingValues()
    {
        var values = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var (index, year, value) in new[] { (0, 2023, 100m), (1, 2024, 125m), (2, 2025, 110m) })
        {
            values[$"consumerPriceIndex[{index}].year"] = year;
            values[$"consumerPriceIndex[{index}].index"] = value;
        }

        for (var q = 1; q <= 5; q++)
        {
            values[$"incomeDeciles[{(2 * q) - 2}].meanIncome"] = q == 5 ? 30000m : (15000m * q) - 7500m;
            values[$"incomeDeciles[{(2 * q) - 1}].meanIncome"] = q == 5 ? 170000m : (15000m * q) + 7500m;
            foreach (var (category, amount) in Domain.Taxation.SalesTaxSamples.FirstQuintile)
                values[$"quintiles[{q - 1}].{SalesTaxReference.KeyOf(category)}"] = amount * q;
        }

        values["householdTypes.coupleWithChildren.childrensClothing"] = 700m;
        values["householdTypes.coupleWithChildren.toys"] = 300m;
        values["householdTypes.loneParent.childrensClothing"] = 400m;
        values["storeFood.total"] = 1000m;
        values["storeFood.candies"] = 200m;
        return values;
    }

    public static string FederalWithholding(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("withholding", Values(FederalWithholdingValues, without, changed));

    public static string OntarioWithholding(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("withholding", Values(OntarioWithholdingValues, without, changed), "ontario");

    public static string QuebecWithholding(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("withholding", Values(QuebecWithholdingValues, without, changed), "quebec");

    public static string FederalSettlement(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("settlement", Values(FederalSettlementValues, without, changed));

    public static string QuebecSettlement(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("settlement", Values(QuebecSettlementValues, without, changed), "quebec");

    // The seven files of the taxes and contributions and the three withholding files of the cash flow, each valid, one of them replaced
    // when given.
    public static ReferenceCatalog AllFiles(params (string Path, string Content)[] replaced)
    {
        (string Path, string Content)[] valid =
        [
            (PayrollFile, Payroll()),
            (QuebecPayrollFile, QuebecPayroll()),
            (IncomeTaxFile, IncomeTax()),
            (OntarioIncomeTaxFile, OntarioIncomeTax()),
            (QuebecIncomeTaxFile, QuebecIncomeTax()),
            (FederalSettlementFile, FederalSettlement()),
            (QuebecSettlementFile, QuebecSettlement()),
            (FederalWithholdingFile, FederalWithholding()),
            (OntarioWithholdingFile, OntarioWithholding()),
            (QuebecWithholdingFile, QuebecWithholding()),
            (HouseholdSpendingFile, HouseholdSpending()),
            (FederalSalesTaxFile, FederalSalesTax()),
            (OntarioSalesTaxFile, OntarioSalesTax()),
            (QuebecSalesTaxFile, QuebecSalesTax()),
        ];
        return Catalog([.. valid.Select(file => replaced.FirstOrDefault(other => other.Path == file.Path) is { Path: not null } other ? other : file)]);
    }

    public static string Payroll(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("payroll", Values(PayrollValues, without, changed));

    public static string QuebecPayroll(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("payroll", Values(QuebecPayrollValues, without, changed), "quebec");

    public static string IncomeTax(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("income-tax", Values(IncomeTaxValues, without, changed));

    public static string OntarioIncomeTax(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("income-tax", Values(OntarioIncomeTaxValues, without, changed), "ontario");

    public static string QuebecIncomeTax(string? without = null, (string Path, decimal Value)? changed = null) =>
        File("income-tax", Values(QuebecIncomeTaxValues, without, changed), "quebec");

    // The income tax file without every value whose path the predicate selects, such as every bracket.
    public static string IncomeTaxWithout(Func<string, bool> removed) =>
        File("income-tax", IncomeTaxValues.Where(value => !removed(value.Key)).ToDictionary(StringComparer.Ordinal));

    public static string OntarioIncomeTaxWithout(Func<string, bool> removed) =>
        File("income-tax", OntarioIncomeTaxValues.Where(value => !removed(value.Key)).ToDictionary(StringComparer.Ordinal), "ontario");

    public static string QuebecIncomeTaxWithout(Func<string, bool> removed) =>
        File("income-tax", QuebecIncomeTaxValues.Where(value => !removed(value.Key)).ToDictionary(StringComparer.Ordinal), "quebec");

    // A catalog of the given files, each at its path.
    public static ReferenceCatalog Catalog(params (string Path, string Content)[] files)
    {
        var all = ReferenceFiles.Files(files[0].Content, path: files[0].Path);
        foreach (var (path, content) in files.Skip(1))
            all.With(path, content);
        return ReferenceCatalog.Load(all);
    }

    public static ReferenceDocument Document(string path, string content, string subject, Jurisdiction jurisdiction = Jurisdiction.Federal) =>
        Catalog((path, content)).Document(2026, jurisdiction, subject);

    private static Dictionary<string, decimal> Values(IReadOnlyDictionary<string, decimal> valid, string? without, (string Path, decimal Value)? changed)
    {
        var values = new Dictionary<string, decimal>(valid, StringComparer.Ordinal);
        if (without is not null && !values.Remove(without))
            throw new ArgumentException($"No value at {without}.", nameof(without));
        if (changed is { } change)
            values[change.Path] = change.Value;
        return values;
    }

    // The document, its values nested by their dotted paths, a path "name[n].field" in the item n of the list "name", and a last part
    // "name[n]" the value n of the list "name".
    public static string File(string subject, IReadOnlyDictionary<string, decimal> values, string jurisdiction = "federal")
    {
        var root = new SortedDictionary<string, object>(StringComparer.Ordinal);
        foreach (var (path, value) in values)
        {
            var node = root;
            var parts = path.Split('.');
            foreach (var part in parts[..^1])
            {
                if (part.IndexOf('[', StringComparison.Ordinal) is var open and > 0)
                {
                    var list = (SortedDictionary<int, SortedDictionary<string, object>>)(node.TryGetValue(part[..open], out var existing)
                        ? existing
                        : node[part[..open]] = new SortedDictionary<int, SortedDictionary<string, object>>());
                    var index = int.Parse(part[(open + 1)..^1], System.Globalization.CultureInfo.InvariantCulture);
                    node = list.TryGetValue(index, out var item) ? item : list[index] = new SortedDictionary<string, object>(StringComparer.Ordinal);
                }
                else
                {
                    node = (SortedDictionary<string, object>)(node.TryGetValue(part, out var child)
                        ? child
                        : node[part] = new SortedDictionary<string, object>(StringComparer.Ordinal));
                }
            }

            if (parts[^1].IndexOf('[', StringComparison.Ordinal) is var at and > 0)
            {
                var items = (SortedDictionary<int, decimal>)(node.TryGetValue(parts[^1][..at], out var list)
                    ? list
                    : node[parts[^1][..at]] = new SortedDictionary<int, decimal>());
                items[int.Parse(parts[^1][(at + 1)..^1], System.Globalization.CultureInfo.InvariantCulture)] = value;
            }
            else
            {
                node[parts[^1]] = value;
            }
        }

        return $$"""{ "year": 2026, "jurisdiction": "{{jurisdiction}}", "subject": "{{subject}}", {{Members(root)}} }""";
    }

    private static string Members(SortedDictionary<string, object> node) =>
        string.Join(", ", node.Select(member => $"\"{member.Key}\": {Json(member.Value)}"));

    private static string Json(object value) => value switch
    {
        decimal number => ReferenceFiles.Cited(number),
        SortedDictionary<string, object> child => $"{{ {Members(child)} }}",
        SortedDictionary<int, SortedDictionary<string, object>> list => $"[ {string.Join(", ", list.Values.Select(item => $"{{ {Members(item)} }}"))} ]",
        SortedDictionary<int, decimal> values => $"[ {string.Join(", ", values.Values.Select(value => ReferenceFiles.Cited(value)))} ]",
        _ => throw new ArgumentException($"Unexpected value {value}.", nameof(value)),
    };
}
