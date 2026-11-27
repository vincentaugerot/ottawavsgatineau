namespace OttawaVsGatineau.Domain.Taxation;

// The average spending per household of a year on one category of the basket (docs/methods/panier.md, section 2), in a quintile of
// income or for a type of household of the Survey of Household Spending, in dollars of the survey.
public sealed record CategorySpending
{
    public CategorySpending(BasketCategory category, Money amount)
    {
        if (!Enum.IsDefined(category))
            throw new DomainException($"The category {(int)category} of a spending is not a category of the basket.");
        if (amount is null || amount < Money.Zero)
            throw new DomainException($"The spending on {category}, {amount}, is missing or negative.");

        Category = category;
        Amount = amount;
    }

    public BasketCategory Category { get; }
    public Money Amount { get; }
}
