namespace OttawaVsGatineau.Domain.Taxation;

// What a couple adds to the income tax of each of its adults for one year (task 2.8): the federal amount for a spouse or common-law
// partner (data/<year>/federal/income-tax.json, $.spouseAmount) and that of Ontario (data/<year>/ontario/income-tax.json,
// $.spouseAmount). Only one of the two spouses claims the amount for the other (schedule 5 of the T1; guide 5000-G, line 30300): the
// one whose net income is the highest, adult 1 on a tie, since the amount is the base less the net income of the spouse. Neither
// claims anything on schedule 2 nor on schedule ON(S2) (task 2.6: no amount that a salaried adult under 65 can transfer), and Quebec
// has no amount for a spouse: its transfer of the unused credits is QuebecIncomeTax.WithSpouseTransfers, without any parameter.
public sealed record CoupleParameters
{
    public CoupleParameters(int year, FederalSpouseAmount federal, OntarioSpouseAmount ontario)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the parameters of a couple is not between 2000 and 2099.");

        Year = year;
        Federal = federal ?? throw new DomainException($"The parameters of a couple of {year} need the federal amount for a spouse.");
        Ontario = ontario ?? throw new DomainException($"The parameters of a couple of {year} need the Ontario amount for a spouse.");
    }

    public int Year { get; }

    public FederalSpouseAmount Federal { get; }

    public OntarioSpouseAmount Ontario { get; }

    // Whether the first adult, of that net income (line 23600), claims the amount for its spouse, of that one: when its net income is
    // at least that of the spouse.
    public static bool FirstClaims(Money firstNetIncome, Money secondNetIncome)
    {
        if (firstNetIncome is null || secondNetIncome is null)
            throw new DomainException("Who claims the amount for a spouse needs the net income of both adults.");

        return firstNetIncome >= secondNetIncome;
    }

    // Line 30300 of each adult, of these net incomes: the amount of the one who claims it, nil for the other.
    public (Money First, Money Second) FederalSpouseAmounts(Money firstNetIncome, Money secondNetIncome) =>
        FirstClaims(firstNetIncome, secondNetIncome)
            ? (Federal.For(firstNetIncome, secondNetIncome), Money.Zero)
            : (Money.Zero, Federal.For(secondNetIncome, firstNetIncome));

    // Line 58120 of each adult, resident of Ontario, of these net incomes: the amount of the one who claims it, nil for the other.
    public (Money First, Money Second) OntarioSpouseAmounts(Money firstNetIncome, Money secondNetIncome) =>
        FirstClaims(firstNetIncome, secondNetIncome)
            ? (Ontario.For(secondNetIncome), Money.Zero)
            : (Money.Zero, Ontario.For(firstNetIncome));
}
