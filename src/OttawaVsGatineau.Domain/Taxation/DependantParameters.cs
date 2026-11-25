namespace OttawaVsGatineau.Domain.Taxation;

// What the children of a household add to the income tax of its adults for one year (task 2.14), from the values that task 2.9 found:
// the federal amount for an eligible dependant (data/<year>/federal/income-tax.json, $.eligibleDependantAmount) and that of Ontario
// (data/<year>/ontario/income-tax.json, $.eligibleDependantAmount), which a parent without spouse claims for one child, and the part
// of the Ontario tax reduction for each dependent child under 19 ($.taxReduction.dependantChildAmount), which a parent alone claims,
// or in a couple the spouse of the highest net income (ON428, lines 74 to 76), adult 1 on a tie, as for the amount for a spouse. The
// children of the v1 have no income of their own. Quebec has neither: its amount for a person living alone stays that of a parent who
// lives only with minor children, and its supplement for a single-parent family needs an adult child in post-secondary studies (task
// 2.9).
public sealed record DependantParameters
{
    // The age under which a child counts for the Ontario tax reduction: under 19 at the end of the year.
    public const int OntarioReductionAgeLimit = 19;

    public DependantParameters(
        int year,
        FederalEligibleDependantAmount federalEligibleDependant,
        OntarioEligibleDependantAmount ontarioEligibleDependant,
        OntarioDependantChildReduction ontarioDependantChild)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the parameters of the dependants is not between 2000 and 2099.");

        Year = year;
        FederalEligibleDependant = federalEligibleDependant
            ?? throw new DomainException($"The parameters of the dependants of {year} need the federal amount for an eligible dependant.");
        OntarioEligibleDependant = ontarioEligibleDependant
            ?? throw new DomainException($"The parameters of the dependants of {year} need the Ontario amount for an eligible dependant.");
        OntarioDependantChild = ontarioDependantChild
            ?? throw new DomainException($"The parameters of the dependants of {year} need the part of the Ontario tax reduction for each dependent child.");
    }

    public int Year { get; }

    public FederalEligibleDependantAmount FederalEligibleDependant { get; }

    public OntarioEligibleDependantAmount OntarioEligibleDependant { get; }

    public OntarioDependantChildReduction OntarioDependantChild { get; }

    // Line 30400 of a parent without spouse of that net income, for a child without income.
    public Money FederalEligibleDependantAmountOf(Money parentNetIncome) => FederalEligibleDependant.For(parentNetIncome, Money.Zero);

    // Line 58160 of a parent without spouse, for a child without income.
    public Money OntarioEligibleDependantAmountOf() => OntarioEligibleDependant.For(Money.Zero);

    // Line 75 of the ON428 of a parent alone, for its children under 19.
    public Money OntarioDependantChildrenAmountOf(int children) => OntarioDependantChild.For(children);

    // Line 75 of each adult of a couple, of these net incomes (line 23600), for their children under 19: the amount of the spouse of the
    // highest net income, adult 1 on a tie, nil for the other.
    public (Money First, Money Second) OntarioDependantChildrenAmounts(Money firstNetIncome, Money secondNetIncome, int children) =>
        CoupleParameters.FirstClaims(firstNetIncome, secondNetIncome)
            ? (OntarioDependantChild.For(children), Money.Zero)
            : (Money.Zero, OntarioDependantChild.For(children));
}
