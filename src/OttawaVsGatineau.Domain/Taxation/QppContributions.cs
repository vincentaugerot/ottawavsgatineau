namespace OttawaVsGatineau.Domain.Taxation;

// The contributions of an employee to the Quebec Pension Plan for one year, from QppParameters.ContributionsOn: the earnings each part
// applies to, the base contribution, the first and the second enhancements, and their trace under the line identifiers of the
// reference cases (data/reference-cases/README.md), on the lines of part 2 of schedule 8 of the T1 of a resident of Quebec (5005-S8).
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
        Money secondEnhancement)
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
    }

    // The earnings of the base contribution and of the first enhancement (schedule 8 of Quebec, part 2, line 7).
    public Money ContributoryEarnings { get; }

    // The earnings of the second enhancement (schedule 8 of Quebec, part 2, line 4).
    public Money SecondContributoryEarnings { get; }

    public Money Base { get; }

    public Money FirstEnhancement { get; }

    public Money SecondEnhancement { get; }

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
