using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Domain.Comparison;

// A cited value of the household basket that the line "Taxes de vente" reads (task 3.9), with what it belongs to, which says whether a
// basket reads it (task 3.8, "Ce qui change": only the values of the two quintiles that frame the household): a value of a quintile
// (1 to 5), its spending or the mean income of one of its deciles; a value of the spending of a type of household on a category of the
// children; or, with neither, a value that every basket reads, such as a price index or the food purchased from stores.
public sealed record CitedBasketValue
{
    public CitedBasketValue(int? quintile, BasketHousehold? household, BasketCategory? category, CitedValue value)
    {
        if (quintile is { } number && (number < 1 || number > HouseholdSpending.QuintileCount))
            throw new DomainException($"The quintile {number} of a cited value of the basket is not a quintile from 1 to {HouseholdSpending.QuintileCount}.");
        if (household is { } type && !Enum.IsDefined(type))
            throw new DomainException($"The type of household {(int)type} of a cited value of the basket is not one of the survey.");
        if (category is { } named && !Enum.IsDefined(named))
            throw new DomainException($"The category {(int)named} of a cited value of the basket is not a category of the basket.");
        if (household is null != category is null)
            throw new DomainException("A cited value of the basket names a type of household and a category of the children together, or neither.");
        if (household is not null && quintile is not null)
            throw new DomainException("A cited value of the basket belongs to a quintile or to a type of household, not both.");
        if (household is BasketHousehold.WithoutChildren || (category is { } children && !BasketCategories.IsOfTheChildren(children)))
            throw new DomainException($"The spending of a type of household that the basket cites is that of a household with children on a category of the children, not {household} on {category}.");

        Quintile = quintile;
        Household = household;
        Category = category;
        Value = value ?? throw new DomainException("A cited value of the basket needs its value.");
    }

    public int? Quintile { get; }
    public BasketHousehold? Household { get; }
    public BasketCategory? Category { get; }
    public CitedValue Value { get; }

    // Whether that basket reads the value: every basket a value of neither a quintile nor a type of household, a basket a value of a
    // quintile it interpolates, and a value of its type of household on a category of the children that it takes from it.
    public bool IsReadBy(SalesTaxBasket basket)
    {
        ArgumentNullException.ThrowIfNull(basket);
        return Quintile is { } quintile
            ? basket.Quintiles.Contains(quintile)
            : Household is not { } household || (household == basket.Household && basket.HouseholdCategories.Contains(Category!.Value));
    }
}
