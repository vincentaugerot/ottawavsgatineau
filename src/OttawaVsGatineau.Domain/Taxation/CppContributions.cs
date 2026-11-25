namespace OttawaVsGatineau.Domain.Taxation;

// The contributions of an employee to the Canada Pension Plan for one year, from CppParameters.ContributionsOn: the earnings each
// part applies to, the base contribution, the first and the second enhancements, and their trace under the line identifiers of the
// reference cases (data/reference-cases/README.md), on the lines of part 3 of schedule 8 of the T1, then what the income tax makes of
// them with their tax treatment: the base amount of the credit and the deduction of the enhancements.
public sealed record CppContributions
{
    public const string ContributoryEarningsLine = "cpp.contributory-earnings";

    public const string SecondContributoryEarningsLine = "cpp.second-contributory-earnings";

    public const string BaseLine = "cpp.base";

    public const string FirstEnhancementLine = "cpp.first-enhancement";

    public const string SecondEnhancementLine = "cpp.second-enhancement";

    public const string Form = "t1-schedule-8";

    // Page 5 of the form RC381, part 3 for the CPP.
    public const string Rc381Form = "rc381-page-5";

    public CppContributions(
        Money contributoryEarnings,
        Money secondContributoryEarnings,
        Money @base,
        Money firstEnhancement,
        Money secondEnhancement,
        CppTaxTreatment taxTreatment)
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
                throw new DomainException($"The {name} of the CPP, {amount}, is missing or negative.");
        }

        ContributoryEarnings = contributoryEarnings;
        SecondContributoryEarnings = secondContributoryEarnings;
        Base = @base;
        FirstEnhancement = firstEnhancement;
        SecondEnhancement = secondEnhancement;
        TaxTreatment = taxTreatment ?? throw new DomainException("The contributions of the CPP need their tax treatment.");
    }

    // The earnings of the base contribution and of the first enhancement (schedule 8, part 3, line 7).
    public Money ContributoryEarnings { get; }

    // The earnings of the second enhancement (schedule 8, part 3, line 4).
    public Money SecondContributoryEarnings { get; }

    public Money Base { get; }

    public Money FirstEnhancement { get; }

    public Money SecondEnhancement { get; }

    public CppTaxTreatment TaxTreatment { get; }

    // The base contributions for employment income that give the non-refundable credit (T1, line 30800).
    public Money BaseAmount => TaxTreatment.BaseAmountOf(this);

    // The deduction for the enhanced contributions (T1, line 22215).
    public Money EnhancedDeduction => TaxTreatment.EnhancedDeductionOf(this);

    // The base contribution and both enhancements: what the employer withholds, boxes 16 and 16A of the T4.
    public Money Total => Base + FirstEnhancement + SecondEnhancement;

    // The trace on part 3 of schedule 8 of the T1 of a resident outside Quebec.
    public ComputationTrace Trace => TraceOn(Form, "partie 3, ligne 7", "partie 3, ligne 4", "partie 3, ligne 11", "partie 3, ligne 12", "partie 3, ligne 22");

    // The trace on part 3 of the form RC381, which a resident of Quebec who contributed to the CPP fills in place of schedule 8.
    public ComputationTrace Rc381Trace =>
        TraceOn(Rc381Form, "partie 3, ligne 18", "partie 3, ligne 15", "partie 3, ligne 22", "partie 3, ligne 23", "partie 3, ligne 26");

    private ComputationTrace TraceOn(string form, string contributoryEarnings, string secondContributoryEarnings, string @base, string firstEnhancement, string secondEnhancement) => new(
    [
        new(ContributoryEarningsLine, "Gains soumis aux cotisations de base et aux premières cotisations supplémentaires au RPC", form, contributoryEarnings, ContributoryEarnings),
        new(SecondContributoryEarningsLine, "Gains soumis aux deuxièmes cotisations supplémentaires au RPC", form, secondContributoryEarnings, SecondContributoryEarnings),
        new(BaseLine, "Cotisation de base au RPC", form, @base, Base),
        new(FirstEnhancementLine, "Première cotisation supplémentaire au RPC", form, firstEnhancement, FirstEnhancement),
        new(SecondEnhancementLine, "Deuxième cotisation supplémentaire au RPC", form, secondEnhancement, SecondEnhancement),
    ]);
}
