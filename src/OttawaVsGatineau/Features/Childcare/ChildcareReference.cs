using OttawaVsGatineau.Domain.Childcare;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Childcare;

// The translation of data/<year>/federal/childcare.json, data/<year>/ontario/childcare.json and data/<year>/quebec/childcare.json
// (format in data/README.md, task 2.9) into the childcare parameters of the domain, for every year whose three files exist, once, when
// the application starts (AddChildcareModule, AddSingletonBuiltAtStart): every error of every file at once in a
// ReferenceDataException, each naming the file and the path at fault, a rule between values at the path of their group
// ($.childcareExpenseDeduction, $.cwelccBaseFee, $.reducedContribution, $.childcareTaxCredit). A year without one of the three files
// has no parameters: asking for them throws a KeyNotFoundException that names the file. It keeps the cited values of each file, which
// give the confidence of the line "Garde des enfants" and of the income taxes that the federal deduction lowers.
public sealed class ChildcareReference
{
    public const string Subject = "childcare";

    public const string Deduction = "$.childcareExpenseDeduction";
    public const string DeductionAnnualLimitUnder7 = "$.childcareExpenseDeduction.annualLimitUnder7";
    public const string DeductionEarnedIncomeNumerator = "$.childcareExpenseDeduction.earnedIncomeLimit.numerator";
    public const string DeductionEarnedIncomeDenominator = "$.childcareExpenseDeduction.earnedIncomeLimit.denominator";

    public const string OntarioFee = "$.cwelccBaseFee";
    public const string OntarioFeeDailyMaximum = "$.cwelccBaseFee.dailyMaximum";

    public const string QuebecContribution = "$.reducedContribution";
    public const string QuebecContributionDailyRate = "$.reducedContribution.dailyRate";
    public const string QuebecContributionMaximumDaysPerYear = "$.reducedContribution.maximumDaysPerYear";

    public const string Credit = "$.childcareTaxCredit";
    public const string CreditRates = "$.childcareTaxCredit.rates";
    public const string QuebecCreditExpenseLimitUnder7 = "$.childcareTaxCredit.expenseLimitUnder7";

    private readonly IReadOnlyDictionary<int, Translation> _years;

    private ChildcareReference(IReadOnlyDictionary<int, Translation> years) => _years = years;

    // The ceiling, the rate, the reduction per step and the size of a step of the tier of a credit at that index.
    public static string CreditUpTo(int index) => $"{CreditRates}[{index}].upTo";

    public static string CreditRate(int index) => $"{CreditRates}[{index}].rate";

    public static string CreditReductionPerStep(int index) => $"{CreditRates}[{index}].reductionPerStep";

    public static string CreditStepSize(int index) => $"{CreditRates}[{index}].stepSize";

    // The years whose three childcare files exist, ascending.
    public IReadOnlyList<int> Years => [.. _years.Keys.Order()];

    public ChildcareParameters Parameters(int year) => Find(year).Parameters;

    // The cited values of the federal file: those of the deduction for child care expenses, which the income taxes of its claimant read.
    public IReadOnlyList<CitedValue> FederalValues(int year) => Find(year).Federal;

    // The cited values of the childcare of a household of Ottawa: the deduction, the capped fee and the Ontario CARE credit.
    public IReadOnlyList<CitedValue> OttawaValues(int year) => [.. Find(year).Federal, .. Find(year).Ontario];

    // The cited values of the childcare of a household of Gatineau: the deduction, the reduced contribution and the Quebec credit.
    public IReadOnlyList<CitedValue> GatineauValues(int year) => [.. Find(year).Federal, .. Find(year).Quebec];

    public static ChildcareReference From(ReferenceCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var errors = new List<string>();
        var years = new Dictionary<int, Translation>();
        foreach (var year in catalog.Years)
        {
            if (catalog.FindDocument(year, Jurisdiction.Federal, Subject) is not { } federal
                || catalog.FindDocument(year, Jurisdiction.Ontario, Subject) is not { } ontario
                || catalog.FindDocument(year, Jurisdiction.Quebec, Subject) is not { } quebec)
            {
                continue;
            }

            try
            {
                years.Add(year, Translate(federal, ontario, quebec));
            }
            catch (ReferenceDataException exception)
            {
                errors.AddRange(exception.Errors);
            }
        }

        return errors.Count == 0 ? new ChildcareReference(years) : throw new ReferenceDataException(errors);
    }

    // The parameters of the year of the three files, each read on its own so that the errors of all three come at once.
    public static ChildcareParameters Parameters(
        ReferenceDocument federal,
        ReferenceDocument ontario,
        ReferenceDocument quebec,
        ICollection<ReferenceValue>? federalRead = null,
        ICollection<ReferenceValue>? ontarioRead = null,
        ICollection<ReferenceValue>? quebecRead = null)
    {
        Check(federal, Jurisdiction.Federal, "federal");
        Check(ontario, Jurisdiction.Ontario, "ontario");
        Check(quebec, Jurisdiction.Quebec, "quebec");
        if (ontario.Year != federal.Year || quebec.Year != federal.Year)
            throw new ArgumentException($"{ontario.File} and {quebec.File} are not both of the year of {federal.File}.", nameof(ontario));

        var federalReader = new ReferenceReader(federal, federalRead);
        var annualLimit = federalReader.Money(DeductionAnnualLimitUnder7);
        var numerator = federalReader.Number(DeductionEarnedIncomeNumerator);
        var denominator = federalReader.Number(DeductionEarnedIncomeDenominator);
        var deduction = federalReader.Build(Deduction, () => new ChildcareExpenseDeduction(
            annualLimit!, WholeNumber(numerator!.Value, DeductionEarnedIncomeNumerator), WholeNumber(denominator!.Value, DeductionEarnedIncomeDenominator)));

        var ontarioReader = new ReferenceReader(ontario, ontarioRead);
        var dailyMaximum = ontarioReader.Money(OntarioFeeDailyMaximum);
        var ontarioFee = ontarioReader.Build(OntarioFee, () => new OntarioChildcareFee(dailyMaximum!));
        var ontarioRates = ReadRates(ontarioReader);
        var ontarioCredit = ontarioReader.Build(Credit, () => new OntarioChildcareTaxCredit(ontarioRates()));

        var quebecReader = new ReferenceReader(quebec, quebecRead);
        var dailyRate = quebecReader.Money(QuebecContributionDailyRate);
        var maximumDays = quebecReader.Number(QuebecContributionMaximumDaysPerYear);
        var quebecContribution = quebecReader.Build(QuebecContribution, () => new QuebecReducedContribution(
            dailyRate!, WholeNumber(maximumDays!.Value, QuebecContributionMaximumDaysPerYear)));
        var expenseLimit = quebecReader.Money(QuebecCreditExpenseLimitUnder7);
        var quebecRates = ReadRates(quebecReader);
        var quebecCredit = quebecReader.Build(Credit, () => new QuebecChildcareTaxCredit(expenseLimit!, quebecRates()));

        if (ontarioReader.Errors.Count > 0 || quebecReader.Errors.Count > 0)
            throw new ReferenceDataException([.. federalReader.Errors, .. ontarioReader.Errors, .. quebecReader.Errors]);

        var parameters = federalReader.Build("$", () => new ChildcareParameters(
            federal.Year, deduction!, ontarioFee!, ontarioCredit!, quebecContribution!, quebecCredit!));
        return federalReader.Result(parameters);
    }

    private static Translation Translate(ReferenceDocument federal, ReferenceDocument ontario, ReferenceDocument quebec)
    {
        var federalRead = new List<ReferenceValue>();
        var ontarioRead = new List<ReferenceValue>();
        var quebecRead = new List<ReferenceValue>();
        var parameters = Parameters(federal, ontario, quebec, federalRead, ontarioRead, quebecRead);
        return new Translation(
            parameters,
            [.. federalRead.Select(value => value.Value)],
            [.. ontarioRead.Select(value => value.Value)],
            [.. quebecRead.Select(value => value.Value)]);
    }

    // The tiers of the rates of a credit, as many as the list has: the last one has no ceiling, and a tier of Ontario that lowers its
    // rate by steps has its reduction and its step. The schedule is built when the credit is, so that its DomainException is reported at
    // the path of the credit.
    private static Func<CreditRateSchedule> ReadRates(ReferenceReader reader)
    {
        var tiers = Enumerable.Range(0, reader.Count(CreditRates))
            .Select(index => (
                UpTo: reader.OptionalMoney(CreditUpTo(index)),
                Rate: reader.Rate(CreditRate(index)),
                ReductionPerStep: reader.OptionalRate(CreditReductionPerStep(index)),
                StepSize: reader.OptionalMoney(CreditStepSize(index))))
            .ToArray();
        return () => new CreditRateSchedule(tiers.Select(tier => new CreditRateTier(tier.UpTo, tier.Rate!, tier.ReductionPerStep, tier.StepSize)));
    }

    // A count that the file writes as a number, such as a number of days, refused unless it is whole.
    private static int WholeNumber(decimal value, string path) =>
        value == decimal.Truncate(value) && value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : throw new Domain.DomainException($"{path} is {value}, not a whole number.");

    private static void Check(ReferenceDocument document, Jurisdiction jurisdiction, string folder)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.Jurisdiction != jurisdiction || document.Subject != Subject)
            throw new ArgumentException($"{document.File} is not the {folder} childcare file: read data/<year>/{folder}/{Subject}.json.", nameof(document));
    }

    private Translation Find(int year) =>
        _years.GetValueOrDefault(year)
        ?? throw new KeyNotFoundException($"{ReferenceCatalog.PathOf(year, Jurisdiction.Federal, Subject)}: no childcare parameters (the three childcare files of the year are needed).");

    // The parameters of one year and the cited values of each of its three files.
    private sealed record Translation(
        ChildcareParameters Parameters,
        IReadOnlyList<CitedValue> Federal,
        IReadOnlyList<CitedValue> Ontario,
        IReadOnlyList<CitedValue> Quebec);
}
