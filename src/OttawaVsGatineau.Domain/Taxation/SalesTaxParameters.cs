namespace OttawaVsGatineau.Domain.Taxation;

// The sales taxes of one year on the household basket (task 3.9; docs/methods/panier.md): the basket of the Survey of Household
// Spending, in dollars of a year before this one, and the rates of each side, those of the QST covering every day of the year. The
// same basket on both sides for the same household: only the taxes change.
public sealed record SalesTaxParameters
{
    public SalesTaxParameters(int year, HouseholdSpending spending, OntarioSalesTaxRates ontario, QuebecSalesTaxRates quebec)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the parameters of the sales taxes is not between 2000 and 2099.");

        Year = year;
        Spending = spending ?? throw new DomainException($"The parameters of the sales taxes of {year} need the household basket.");
        Ontario = ontario ?? throw new DomainException($"The parameters of the sales taxes of {year} need the rates of Ottawa.");
        Quebec = quebec ?? throw new DomainException($"The parameters of the sales taxes of {year} need the rates of Gatineau.");
        if (spending.BasketPriceIndex.Year >= year)
            throw new DomainException($"The basket of {year} is in dollars of {spending.BasketPriceIndex.Year}, not of a complete year before it.");
        if (!quebec.Covers(year))
            throw new DomainException($"The periods of the QST of the other paper articles do not cover every day of {year}.");
    }

    public int Year { get; }
    public HouseholdSpending Spending { get; }
    public OntarioSalesTaxRates Ontario { get; }
    public QuebecSalesTaxRates Quebec { get; }

    // The sales taxes in Ottawa of a household of that employment income, the gross employment income of its adults, and of that type.
    public OttawaSalesTax InOttawa(Money employmentIncome, BasketHousehold household) => Ontario.On(Spending.BasketOf(employmentIncome, household));

    // The sales taxes in Gatineau of the same household, on the same basket.
    public GatineauSalesTax InGatineau(Money employmentIncome, BasketHousehold household) => Quebec.On(Spending.BasketOf(employmentIncome, household), Year);
}
