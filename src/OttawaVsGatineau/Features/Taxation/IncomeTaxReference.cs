using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The translation of data/<year>/federal/income-tax.json and data/<year>/ontario/income-tax.json (format in data/README.md) into the
// income tax parameters of the domain, in the same form as PayrollReference: every error at once in a ReferenceDataException, each
// naming the file and the path at fault, a rule between values at the path of their group ($.brackets, $.basicPersonalAmount,
// $.surtax, $.healthPremium, $.taxReduction, $.lowIncomeTaxCredit).
public static class IncomeTaxReference
{
    public const string Subject = "income-tax";

    // The paths that the federal income tax of a resident outside Quebec reads. $.quebecAbatementRate (a resident of Quebec) is read
    // by the calculation that uses it.
    public const string Brackets = "$.brackets";
    public const string NonRefundableCreditRate = "$.nonRefundableCreditRate";
    public const string BasicPersonalAmount = "$.basicPersonalAmount";
    public const string BasicPersonalAmountMaximum = "$.basicPersonalAmount.maximum";
    public const string BasicPersonalAmountMinimum = "$.basicPersonalAmount.minimum";
    public const string BasicPersonalAmountReductionStartsAbove = "$.basicPersonalAmount.reductionStartsAbove";
    public const string BasicPersonalAmountReductionEndsAt = "$.basicPersonalAmount.reductionEndsAt";
    public const string CanadaEmploymentAmount = "$.canadaEmploymentAmount";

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

    public static FederalIncomeTaxParameters Federal(ReferenceDocument document)
    {
        Check(document, Jurisdiction.Federal, "federal");

        var reader = new ReferenceReader(document);
        var brackets = ReadBrackets(reader);
        var nonRefundableCreditRate = reader.Rate(NonRefundableCreditRate);
        var maximum = reader.Money(BasicPersonalAmountMaximum);
        var minimum = reader.Money(BasicPersonalAmountMinimum);
        var reductionStartsAbove = reader.Money(BasicPersonalAmountReductionStartsAbove);
        var reductionEndsAt = reader.Money(BasicPersonalAmountReductionEndsAt);
        var canadaEmploymentAmount = reader.Money(CanadaEmploymentAmount);

        var schedule = BuildBrackets(reader, brackets);
        var basicPersonalAmount = reader.Build(BasicPersonalAmount, () =>
            new Domain.Taxation.BasicPersonalAmount(maximum!, minimum!, reductionStartsAbove!, reductionEndsAt!));
        var parameters = reader.Build("$", () => new FederalIncomeTaxParameters(
            document.Year, schedule!, nonRefundableCreditRate!, basicPersonalAmount!, canadaEmploymentAmount!));

        return reader.Result(parameters);
    }

    public static OntarioIncomeTaxParameters Ontario(ReferenceDocument document)
    {
        Check(document, Jurisdiction.Ontario, "ontario");

        var reader = new ReferenceReader(document);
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
