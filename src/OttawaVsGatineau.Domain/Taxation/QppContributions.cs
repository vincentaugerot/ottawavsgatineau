namespace OttawaVsGatineau.Domain.Taxation;

// The contributions of an employee to the Quebec Pension Plan for one year, from QppParameters.ContributionsOn: the earnings each part
// applies to, the base contribution, the first and the second enhancements, and their trace under the line identifiers of the
// reference cases (data/reference-cases/README.md), on the lines of part 2 of schedule 8 of the T1 of a resident of Quebec (5005-S8),
// then what the federal and the Quebec income taxes make of them with their tax treatments.
public sealed record QppContributions
{
    public const string ContributoryEarningsLine = "qpp.contributory-earnings";

    public const string SecondContributoryEarningsLine = "qpp.second-contributory-earnings";

    public const string BaseLine = "qpp.base";

    public const string FirstEnhancementLine = "qpp.first-enhancement";

    public const string SecondEnhancementLine = "qpp.second-enhancement";

    public const string Form = "t1-schedule-8";

    public QppContributions(
        Money contributoryEarnings,
        Money secondContributoryEarnings,
        Money @base,
        Money firstEnhancement,
        Money secondEnhancement,
        CppTaxTreatment federalTaxTreatment,
        QppQuebecTaxTreatment quebecTaxTreatment)
    {
        foreach (var (name, amount) in new[]
        {
            ("contributory earnings", contributoryEarnings),
            ("second contributory earnings", secondContributoryEarnings),
            ("base contribution", @base),
            ("first enhancement", firstEnhancement),
            ("second enhancement", secondEnhancement),
        })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {name} of the QPP, {amount}, is missing or negative.");
        }

        ContributoryEarnings = contributoryEarnings;
        SecondContributoryEarnings = secondContributoryEarnings;
        Base = @base;
        FirstEnhancement = firstEnhancement;
        SecondEnhancement = secondEnhancement;
        FederalTaxTreatment = federalTaxTreatment ?? throw new DomainException("The contributions of the QPP need their federal tax treatment.");
        QuebecTaxTreatment = quebecTaxTreatment ?? throw new DomainException("The contributions of the QPP need their Quebec tax treatment.");
    }

    // The earnings of the base contribution and of the first enhancement (schedule 8 of Quebec, part 2, line 7).
    public Money ContributoryEarnings { get; }

    // The earnings of the second enhancement (schedule 8 of Quebec, part 2, line 4).
    public Money SecondContributoryEarnings { get; }

    public Money Base { get; }

    public Money FirstEnhancement { get; }

    public Money SecondEnhancement { get; }

    public CppTaxTreatment FederalTaxTreatment { get; }

    public QppQuebecTaxTreatment QuebecTaxTreatment { get; }

    // The base contributions for employment income that give the federal non-refundable credit (T1, line 30800).
    public Money FederalBaseAmount => FederalTaxTreatment.BaseAmountOf(this);

    // The federal deduction for the enhanced contributions (T1, line 22215).
    public Money FederalEnhancedDeduction => FederalTaxTreatment.EnhancedDeductionOf(this);

    // The Quebec deduction for the contributions (TP-1, line 248).
    public Money QuebecDeduction => QuebecTaxTreatment.DeductionOf(this);

    // The base contribution and both enhancements: what the employer withholds, boxes B.A and B.B of the relevé 1.
    public Money Total => Base + FirstEnhancement + SecondEnhancement;

    public ComputationTrace Trace => new(
    [
        new(ContributoryEarningsLine, "Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RRQ", Form, "partie 2, ligne 7", ContributoryEarnings),
        new(SecondContributoryEarningsLine, "Gains soumis aux deuxièmes cotisations supplémentaires au RRQ", Form, "partie 2, ligne 4", SecondContributoryEarnings),
        new(BaseLine, "Cotisation de base au RRQ", Form, "partie 2, ligne 11", Base),
        new(FirstEnhancementLine, "Première cotisation supplémentaire au RRQ", Form, "partie 2, ligne 12", FirstEnhancement),
        new(SecondEnhancementLine, "Deuxième cotisation supplémentaire au RRQ", Form, "partie 2, ligne 22", SecondEnhancement),
    ]);
}
