using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The translation of data/<year>/federal/income-tax.json (format in data/README.md) into the federal income tax parameters of the
// domain, in the same form as PayrollReference: every error at once in a ReferenceDataException, each naming the file and the path at
// fault, a rule between values at the path of their group ($.brackets, $.basicPersonalAmount).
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

    // The ceiling and the rate of the bracket at that index, such as $.brackets[0].upTo; the last bracket has no ceiling.
    public static string BracketUpTo(int index) => $"{Brackets}[{index}].upTo";

    public static string BracketRate(int index) => $"{Brackets}[{index}].rate";

    public static FederalIncomeTaxParameters Federal(ReferenceDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.Jurisdiction != Jurisdiction.Federal || document.Subject != Subject)
            throw new ArgumentException($"{document.File} is not the federal income tax file: read data/<year>/federal/{Subject}.json.", nameof(document));

        var reader = new ReferenceReader(document);
        var brackets = Enumerable.Range(0, reader.Count(Brackets))
            .Select(index => (UpTo: reader.OptionalMoney(BracketUpTo(index)), Rate: reader.Rate(BracketRate(index))))
            .ToArray();
        var nonRefundableCreditRate = reader.Rate(NonRefundableCreditRate);
        var maximum = reader.Money(BasicPersonalAmountMaximum);
        var minimum = reader.Money(BasicPersonalAmountMinimum);
        var reductionStartsAbove = reader.Money(BasicPersonalAmountReductionStartsAbove);
        var reductionEndsAt = reader.Money(BasicPersonalAmountReductionEndsAt);
        var canadaEmploymentAmount = reader.Money(CanadaEmploymentAmount);

        var schedule = reader.Build(Brackets, () => new BracketSchedule(brackets.Select(bracket => new TaxBracket(bracket.UpTo, bracket.Rate!))));
        var basicPersonalAmount = reader.Build(BasicPersonalAmount, () =>
            new Domain.Taxation.BasicPersonalAmount(maximum!, minimum!, reductionStartsAbove!, reductionEndsAt!));
        var parameters = reader.Build("$", () => new FederalIncomeTaxParameters(
            document.Year, schedule!, nonRefundableCreditRate!, basicPersonalAmount!, canadaEmploymentAmount!));

        return reader.Result(parameters);
    }
}
