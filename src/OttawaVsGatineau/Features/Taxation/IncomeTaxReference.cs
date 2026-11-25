using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The translation of data/<year>/federal/income-tax.json, data/<year>/ontario/income-tax.json and data/<year>/quebec/income-tax.json
// (format in data/README.md) into the income tax parameters of the domain, in the same form as PayrollReference: every error at once
// in a ReferenceDataException, each naming the file and the path at fault, a rule between values at the path of their group
// ($.brackets, $.basicPersonalAmount, $.surtax, $.healthPremium, $.taxReduction, $.lowIncomeTaxCredit, $.workerDeduction,
// $.livingAloneAmount, $.spouseAmount). Each method adds the cited values it reads to read, when given. The parameters of a couple
// (task 2.8) read $.spouseAmount of the federal and of the Ontario files, with the thresholds of $.basicPersonalAmount of the federal
// file, between which the federal amount for a spouse is reduced on the net income of the claimant.
public static class IncomeTaxReference
{
    public const string Subject = "income-tax";

    // The paths that the federal income tax reads, $.quebecAbatementRate for a resident of Quebec.
    public const string Brackets = "$.brackets";
    public const string NonRefundableCreditRate = "$.nonRefundableCreditRate";
    public const string BasicPersonalAmount = "$.basicPersonalAmount";
    public const string BasicPersonalAmountMaximum = "$.basicPersonalAmount.maximum";
    public const string BasicPersonalAmountMinimum = "$.basicPersonalAmount.minimum";
    public const string BasicPersonalAmountReductionStartsAbove = "$.basicPersonalAmount.reductionStartsAbove";
    public const string BasicPersonalAmountReductionEndsAt = "$.basicPersonalAmount.reductionEndsAt";
    public const string CanadaEmploymentAmount = "$.canadaEmploymentAmount";
    public const string QuebecAbatementRate = "$.quebecAbatementRate";

    // The paths of the amount for a spouse, $.spouseAmount.maximum and $.spouseAmount.minimum in the federal file,
    // $.spouseAmount.baseAmount and $.spouseAmount.maximum in the Ontario file.
    public const string SpouseAmount = "$.spouseAmount";
    public const string SpouseAmountMaximum = "$.spouseAmount.maximum";
    public const string SpouseAmountMinimum = "$.spouseAmount.minimum";
    public const string SpouseAmountBaseAmount = "$.spouseAmount.baseAmount";

    // The paths of the amounts for the children (task 2.14): $.eligibleDependantAmount.maximum and .minimum in the federal file,
    // $.eligibleDependantAmount.baseAmount and .maximum and $.taxReduction.dependantChildAmount in the Ontario file.
    public const string EligibleDependantAmount = "$.eligibleDependantAmount";
    public const string EligibleDependantAmountMaximum = "$.eligibleDependantAmount.maximum";
    public const string EligibleDependantAmountMinimum = "$.eligibleDependantAmount.minimum";
    public const string EligibleDependantAmountBaseAmount = "$.eligibleDependantAmount.baseAmount";
    public const string TaxReductionDependantChildAmount = "$.taxReduction.dependantChildAmount";

    // The paths that the Ontario income tax of a person without spouse nor dependant reads, besides $.brackets,
    // $.nonRefundableCreditRate and $.basicPersonalAmount, a single amount in the Ontario file.
    public const string Surtax = "$.surtax";
    public const string HealthPremium = "$.healthPremium";
    public const string TaxReduction = "$.taxReduction";
    public const string TaxReductionBasicAmount = "$.taxReduction.basicAmount";
    public const string TaxReductionMultiplier = "$.taxReduction.multiplier";
    public const string LowIncomeTaxCredit = "$.lowIncomeTaxCredit";
    public const string LowIncomeTaxCreditMaximum = "$.lowIncomeTaxCredit.maximum";
    public const string LowIncomeTaxCreditEmploymentIncomeRate = "$.lowIncomeTaxCredit.employmentIncomeRate";
    public const string LowIncomeTaxCreditReductionRate = "$.lowIncomeTaxCredit.reductionRate";
    public const string LowIncomeTaxCreditIndividualThreshold = "$.lowIncomeTaxCredit.individualThreshold";
    public const string LowIncomeTaxCreditFamilyThreshold = "$.lowIncomeTaxCredit.familyThreshold";

    // The paths that the Quebec income tax of a person under 65, without spouse, who lives alone reads, besides $.brackets,
    // $.nonRefundableCreditRate and $.basicPersonalAmount, a single amount in the Quebec file.
    public const string WorkerDeduction = "$.workerDeduction";
    public const string WorkerDeductionRate = "$.workerDeduction.rate";
    public const string WorkerDeductionMaximum = "$.workerDeduction.maximum";
    public const string LivingAloneAmount = "$.livingAloneAmount";
    public const string LivingAloneAmountAmount = "$.livingAloneAmount.amount";
    public const string LivingAloneAmountReductionThreshold = "$.livingAloneAmount.reductionThreshold";
    public const string LivingAloneAmountReductionRate = "$.livingAloneAmount.reductionRate";

    // The ceiling and the rate of the bracket at that index, such as $.brackets[0].upTo; the last bracket has no ceiling.
    public static string BracketUpTo(int index) => $"{Brackets}[{index}].upTo";

    public static string BracketRate(int index) => $"{Brackets}[{index}].rate";

    // The threshold and the rate of the tier of the surtax at that index, such as $.surtax[0].threshold.
    public static string SurtaxThreshold(int index) => $"{Surtax}[{index}].threshold";

    public static string SurtaxRate(int index) => $"{Surtax}[{index}].rate";

    // The threshold, the base, the rate and the maximum of the tier of the health premium at that index; the first tier has no base.
    public static string HealthPremiumThreshold(int index) => $"{HealthPremium}[{index}].threshold";

    public static string HealthPremiumBase(int index) => $"{HealthPremium}[{index}].base";

    public static string HealthPremiumRate(int index) => $"{HealthPremium}[{index}].rate";

    public static string HealthPremiumMaximum(int index) => $"{HealthPremium}[{index}].maximum";

    public static FederalIncomeTaxParameters Federal(ReferenceDocument document, ICollection<ReferenceValue>? read = null)
    {
        Check(document, Jurisdiction.Federal, "federal");

        var reader = new ReferenceReader(document, read);
        var brackets = ReadBrackets(reader);
        var nonRefundableCreditRate = reader.Rate(NonRefundableCreditRate);
        var maximum = reader.Money(BasicPersonalAmountMaximum);
        var minimum = reader.Money(BasicPersonalAmountMinimum);
        var reductionStartsAbove = reader.Money(BasicPersonalAmountReductionStartsAbove);
        var reductionEndsAt = reader.Money(BasicPersonalAmountReductionEndsAt);
        var canadaEmploymentAmount = reader.Money(CanadaEmploymentAmount);
        var quebecAbatementRate = reader.Rate(QuebecAbatementRate);

        var schedule = BuildBrackets(reader, brackets);
        var basicPersonalAmount = reader.Build(BasicPersonalAmount, () =>
            new Domain.Taxation.BasicPersonalAmount(maximum!, minimum!, reductionStartsAbove!, reductionEndsAt!));
        var parameters = reader.Build("$", () => new FederalIncomeTaxParameters(
            document.Year, schedule!, nonRefundableCreditRate!, basicPersonalAmount!, canadaEmploymentAmount!, quebecAbatementRate!));

        return reader.Result(parameters);
    }

    public static OntarioIncomeTaxParameters Ontario(ReferenceDocument document, ICollection<ReferenceValue>? read = null)
    {
        Check(document, Jurisdiction.Ontario, "ontario");

        var reader = new ReferenceReader(document, read);
        var brackets = ReadBrackets(reader);
        var nonRefundableCreditRate = reader.Rate(NonRefundableCreditRate);
        var basicPersonalAmount = reader.Money(BasicPersonalAmount);
        var surtaxTiers = Enumerable.Range(0, reader.Count(Surtax))
            .Select(index => (Threshold: reader.Money(SurtaxThreshold(index)), Rate: reader.Rate(SurtaxRate(index))))
            .ToArray();
        var healthPremiumTiers = Enumerable.Range(0, reader.Count(HealthPremium))
            .Select(index => (
                Threshold: reader.Money(HealthPremiumThreshold(index)),
                Base: index == 0 ? reader.OptionalMoney(HealthPremiumBase(index)) ?? Money.Zero : reader.Money(HealthPremiumBase(index)),
                Rate: reader.Rate(HealthPremiumRate(index)),
                Maximum: reader.Money(HealthPremiumMaximum(index))))
            .ToArray();
        var taxReductionBasicAmount = reader.Money(TaxReductionBasicAmount);
        var taxReductionMultiplier = reader.Number(TaxReductionMultiplier);
        var liftMaximum = reader.Money(LowIncomeTaxCreditMaximum);
        var liftEmploymentIncomeRate = reader.Rate(LowIncomeTaxCreditEmploymentIncomeRate);
        var liftReductionRate = reader.Rate(LowIncomeTaxCreditReductionRate);
        var liftIndividualThreshold = reader.Money(LowIncomeTaxCreditIndividualThreshold);
        var liftFamilyThreshold = reader.Money(LowIncomeTaxCreditFamilyThreshold);

        var schedule = BuildBrackets(reader, brackets);
        var surtax = reader.Build(Surtax, () => new OntarioSurtax(surtaxTiers.Select(tier => new SurtaxTier(tier.Threshold!, tier.Rate!))));
        var healthPremium = reader.Build(HealthPremium, () =>
            new OntarioHealthPremium(healthPremiumTiers.Select(tier => new HealthPremiumTier(tier.Threshold!, tier.Base!, tier.Rate!, tier.Maximum!))));
        var taxReduction = reader.Build(TaxReduction, () => new OntarioTaxReduction(taxReductionBasicAmount!, taxReductionMultiplier!.Value));
        var lowIncomeTaxCredit = reader.Build(LowIncomeTaxCredit, () => new Domain.Taxation.LowIncomeTaxCredit(
            liftMaximum!, liftEmploymentIncomeRate!, liftReductionRate!, liftIndividualThreshold!, liftFamilyThreshold!));
        var parameters = reader.Build("$", () => new OntarioIncomeTaxParameters(
            document.Year, schedule!, nonRefundableCreditRate!, basicPersonalAmount!, surtax!, healthPremium!, taxReduction!, lowIncomeTaxCredit!));

        return reader.Result(parameters);
    }

    public static QuebecIncomeTaxParameters Quebec(ReferenceDocument document, ICollection<ReferenceValue>? read = null)
    {
        Check(document, Jurisdiction.Quebec, "quebec");

        var reader = new ReferenceReader(document, read);
        var brackets = ReadBrackets(reader);
        var nonRefundableCreditRate = reader.Rate(NonRefundableCreditRate);
        var basicPersonalAmount = reader.Money(BasicPersonalAmount);
        var workerDeductionRate = reader.Rate(WorkerDeductionRate);
        var workerDeductionMaximum = reader.Money(WorkerDeductionMaximum);
        var livingAloneAmount = reader.Money(LivingAloneAmountAmount);
        var livingAloneReductionThreshold = reader.Money(LivingAloneAmountReductionThreshold);
        var livingAloneReductionRate = reader.Rate(LivingAloneAmountReductionRate);

        var schedule = BuildBrackets(reader, brackets);
        var workerDeduction = reader.Build(WorkerDeduction, () => new Domain.Taxation.WorkerDeduction(workerDeductionRate!, workerDeductionMaximum!));
        var livingAlone = reader.Build(LivingAloneAmount, () =>
            new Domain.Taxation.LivingAloneAmount(livingAloneAmount!, livingAloneReductionThreshold!, livingAloneReductionRate!));
        var parameters = reader.Build("$", () => new QuebecIncomeTaxParameters(
            document.Year, schedule!, nonRefundableCreditRate!, basicPersonalAmount!, workerDeduction!, livingAlone!));

        return reader.Result(parameters);
    }

    // The parameters of a couple of the year of both files: the federal amount for a spouse, whose maximum and minimum are reduced
    // between the thresholds of the basic personal amount, and the Ontario amount for a spouse. Only the values of $.spouseAmount are
    // added to federalRead and ontarioRead, those of each file: the thresholds are those of the federal income tax, which reads them
    // already.
    public static CoupleParameters Couple(
        ReferenceDocument federal,
        ReferenceDocument ontario,
        ICollection<ReferenceValue>? federalRead = null,
        ICollection<ReferenceValue>? ontarioRead = null)
    {
        Check(federal, Jurisdiction.Federal, "federal");
        Check(ontario, Jurisdiction.Ontario, "ontario");
        if (ontario.Year != federal.Year)
            throw new ArgumentException($"{ontario.File} is not of the year of {federal.File}: read {ReferenceCatalog.PathOf(federal.Year, Jurisdiction.Ontario, Subject)}.", nameof(ontario));

        var thresholds = new ReferenceReader(federal);
        var reductionStartsAbove = thresholds.Money(BasicPersonalAmountReductionStartsAbove);
        var reductionEndsAt = thresholds.Money(BasicPersonalAmountReductionEndsAt);

        var reader = new ReferenceReader(federal, federalRead);
        var maximum = reader.Money(SpouseAmountMaximum);
        var minimum = reader.Money(SpouseAmountMinimum);

        var ontarioReader = new ReferenceReader(ontario, ontarioRead);
        var ontarioBaseAmount = ontarioReader.Money(SpouseAmountBaseAmount);
        var ontarioMaximum = ontarioReader.Money(SpouseAmountMaximum);

        var federalSpouseAmount = reader.Build(SpouseAmount, () => new FederalSpouseAmount(
            new Domain.Taxation.BasicPersonalAmount(maximum!, minimum!, reductionStartsAbove!, reductionEndsAt!)));
        var ontarioSpouseAmount = ontarioReader.Build(SpouseAmount, () => new OntarioSpouseAmount(ontarioBaseAmount!, ontarioMaximum!));
        if (thresholds.Errors.Count > 0 || ontarioReader.Errors.Count > 0)
            throw new ReferenceDataException([.. thresholds.Errors, .. reader.Errors, .. ontarioReader.Errors]);

        var parameters = reader.Build("$", () => new CoupleParameters(federal.Year, federalSpouseAmount!, ontarioSpouseAmount!));
        return reader.Result(parameters);
    }

    // The amounts for the children of the year of both files (task 2.14): the federal amount for an eligible dependant, whose maximum
    // and minimum are reduced between the thresholds of the basic personal amount, as the amount for a spouse, the Ontario amount for an
    // eligible dependant and the part of the Ontario tax reduction for each dependent child. Only the values of $.eligibleDependantAmount
    // are added to federalRead, and those of $.eligibleDependantAmount to ontarioEligibleDependantRead and of
    // $.taxReduction.dependantChildAmount to ontarioChildRead: a parent without spouse reads the first two, every household with children
    // of Ontario the third.
    public static DependantParameters Dependants(
        ReferenceDocument federal,
        ReferenceDocument ontario,
        ICollection<ReferenceValue>? federalRead = null,
        ICollection<ReferenceValue>? ontarioEligibleDependantRead = null,
        ICollection<ReferenceValue>? ontarioChildRead = null)
    {
        Check(federal, Jurisdiction.Federal, "federal");
        Check(ontario, Jurisdiction.Ontario, "ontario");
        if (ontario.Year != federal.Year)
            throw new ArgumentException($"{ontario.File} is not of the year of {federal.File}: read {ReferenceCatalog.PathOf(federal.Year, Jurisdiction.Ontario, Subject)}.", nameof(ontario));

        var thresholds = new ReferenceReader(federal);
        var reductionStartsAbove = thresholds.Money(BasicPersonalAmountReductionStartsAbove);
        var reductionEndsAt = thresholds.Money(BasicPersonalAmountReductionEndsAt);

        var reader = new ReferenceReader(federal, federalRead);
        var maximum = reader.Money(EligibleDependantAmountMaximum);
        var minimum = reader.Money(EligibleDependantAmountMinimum);

        var ontarioReader = new ReferenceReader(ontario, ontarioEligibleDependantRead);
        var ontarioBaseAmount = ontarioReader.Money(EligibleDependantAmountBaseAmount);
        var ontarioMaximum = ontarioReader.Money(EligibleDependantAmountMaximum);

        var childReader = new ReferenceReader(ontario, ontarioChildRead);
        var amountPerChild = childReader.Money(TaxReductionDependantChildAmount);

        var federalEligibleDependant = reader.Build(EligibleDependantAmount, () => new FederalEligibleDependantAmount(
            new Domain.Taxation.BasicPersonalAmount(maximum!, minimum!, reductionStartsAbove!, reductionEndsAt!)));
        var ontarioEligibleDependant = ontarioReader.Build(EligibleDependantAmount, () => new OntarioEligibleDependantAmount(ontarioBaseAmount!, ontarioMaximum!));
        var ontarioDependantChild = childReader.Build(TaxReduction, () => new OntarioDependantChildReduction(amountPerChild!));
        if (thresholds.Errors.Count > 0 || ontarioReader.Errors.Count > 0 || childReader.Errors.Count > 0)
            throw new ReferenceDataException([.. thresholds.Errors, .. reader.Errors, .. ontarioReader.Errors, .. childReader.Errors]);

        var parameters = reader.Build("$", () => new DependantParameters(federal.Year, federalEligibleDependant!, ontarioEligibleDependant!, ontarioDependantChild!));
        return reader.Result(parameters);
    }

    private static void Check(ReferenceDocument document, Jurisdiction jurisdiction, string folder)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.Jurisdiction != jurisdiction || document.Subject != Subject)
            throw new ArgumentException($"{document.File} is not the {folder} income tax file: read data/<year>/{folder}/{Subject}.json.", nameof(document));
    }

    // The ceiling and the rate of each bracket, as many as the list has; the last one has no ceiling.
    private static (Money? UpTo, Rate? Rate)[] ReadBrackets(ReferenceReader reader) =>
        [.. Enumerable.Range(0, reader.Count(Brackets)).Select(index => (reader.OptionalMoney(BracketUpTo(index)), reader.Rate(BracketRate(index))))];

    private static BracketSchedule? BuildBrackets(ReferenceReader reader, (Money? UpTo, Rate? Rate)[] brackets) =>
        reader.Build(Brackets, () => new BracketSchedule(brackets.Select(bracket => new TaxBracket(bracket.UpTo, bracket.Rate!))));
}
