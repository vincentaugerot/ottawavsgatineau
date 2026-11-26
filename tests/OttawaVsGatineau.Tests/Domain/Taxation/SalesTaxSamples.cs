using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

// The sales taxes of the tests (task 3.9), on round figures, never those of data/: a survey of 2023 at the price index 100, the
// dollars of the deciles of 2024 at 125, a basket in dollars of 2025 at 110. Each quintile q spends q times the spending of the first;
// its deciles have the mean incomes 15 000 $ apart, so that its mean income in dollars of the survey is 12 000 $ times q, the last one
// 80 000 $. A tenth of the food purchased from stores is taxable. A couple with children spends 700 $ on the children's clothing and
// 300 $ on the toys, a parent alone 400 $ on the clothing, its toys suppressed. The HST at 13 % with rebates of 8 %, the GST at 5 %, the
// QST at 9,975 %, none on the books, nor on the other paper articles from July 15, 2026.
internal static class SalesTaxSamples
{
    public static readonly (BasketCategory Category, decimal Amount)[] FirstQuintile =
    [
        (BasketCategory.StoreFood, 1000m),
        (BasketCategory.RestaurantFood, 400m),
        (BasketCategory.OtherPaperArticles, 60m),
        (BasketCategory.ClothingAndAccessories, 500m),
        (BasketCategory.ChildrensClothing, 100m),
        (BasketCategory.RecreationEquipment, 200m),
        (BasketCategory.Toys, 50m),
        (BasketCategory.RecreationalVehicles, 300m),
        (BasketCategory.RecreationalVehicleInsurance, 100m),
        (BasketCategory.RecreationalVehicleRegistration, 50m),
        (BasketCategory.ReadingMaterials, 100m),
        (BasketCategory.Books, 40m),
    ];

    public static Money Dollars(decimal amount) => new(amount);

    public static CategorySpending Spent(BasketCategory category, decimal amount) => new(category, Dollars(amount));

    public static PriceIndex Survey() => new(2023, 100m);

    public static PriceIndex Income() => new(2024, 125m);

    public static PriceIndex Basket() => new(2025, 110m);

    // The quintile q (1 to 5): q times the spending of the first, deciles of 7 500 $ and 22 500 $ times q in dollars of 2024, the last
    // 30 000 $ and 170 000 $.
    public static SpendingQuintile Quintile(int q) => new(
        Dollars(q == 5 ? 30000m : (15000m * q) - 7500m),
        Dollars(q == 5 ? 170000m : (15000m * q) + 7500m),
        FirstQuintile.Select(spending => Spent(spending.Category, spending.Amount * q)));

    public static CategorySpending[] CoupleWithChildren() => [Spent(BasketCategory.ChildrensClothing, 700m), Spent(BasketCategory.Toys, 300m)];

    public static CategorySpending[] LoneParent() => [Spent(BasketCategory.ChildrensClothing, 400m)];

    public static StoreFood StoreFood() => new(Dollars(1000m), [new StoreFoodCategory(Dollars(200m), new Rate(0.5m))]);

    public static HouseholdSpending Spending() =>
        new(Survey(), Income(), Basket(), Enumerable.Range(1, 5).Select(Quintile), CoupleWithChildren(), LoneParent(), StoreFood());

    public static OntarioSalesTaxRates Ontario() => new(new Rate(0.13m), new Rate(0.08m), new Rate(0.08m));

    // The QST of the other paper articles: 195 days at 9,975 %, then 170 days at zero.
    public static SalesTaxPeriod[] PaperPeriods() =>
    [
        new(new DateOnly(2026, 1, 1), new DateOnly(2026, 7, 14), new Rate(0.09975m)),
        new(new DateOnly(2026, 7, 15), new DateOnly(2026, 12, 31), new Rate(0m)),
    ];

    public static QuebecSalesTaxRates Quebec() => new(new Rate(0.05m), new Rate(0.09975m), new Rate(0m), PaperPeriods());

    public static SalesTaxParameters Parameters() => new(2026, Spending(), Ontario(), Quebec());

    // The basket of a household without children whose employment income of 33 000 $ is 30 000 $ in dollars of the survey, halfway
    // between the mean incomes of the quintiles 2 and 3: 2,5 times the spending of the first quintile.
    public static SalesTaxBasket HalfwayBasket() => Spending().BasketOf(Dollars(33000m), BasketHousehold.WithoutChildren);
}
