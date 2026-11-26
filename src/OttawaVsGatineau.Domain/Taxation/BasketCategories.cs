namespace OttawaVsGatineau.Domain.Taxation;

// The rules of the categories of the household basket that the method writes and the data do not (docs/methods/panier.md, sections 6
// and 7; "Ce qui change" of task 3.7): the treatment of each category on both sides, the four mother categories that leave out their
// daughters of another treatment, the two categories of the children, and the two daughters that no sales tax reaches, the insurance
// premiums and the registration of the recreational vehicles. A pure domain service: it reads nothing but its parameter.
public static class BasketCategories
{
    // The line of the basket of the category: the children's clothing, the books and the other paper articles have their own, every
    // other taxable category the general rate of each side.
    public static BasketTreatment TreatmentOf(BasketCategory category) =>
        category switch
        {
            BasketCategory.ChildrensClothing => BasketTreatment.ChildrensClothing,
            BasketCategory.Books => BasketTreatment.Books,
            BasketCategory.OtherPaperArticles => BasketTreatment.OtherPaperArticles,
            _ => BasketTreatment.General,
        };

    // The mother category whose published spending holds this daughter, which the basket takes out of it (rule 2 of section 7): the
    // children's clothing of the clothing and accessories, the toys of the recreation equipment, the insurance premiums and the
    // registration of the recreational vehicles of those vehicles, the books of the reading materials; null for any other category.
    public static BasketCategory? MotherOf(BasketCategory category) =>
        category switch
        {
            BasketCategory.ChildrensClothing => BasketCategory.ClothingAndAccessories,
            BasketCategory.Toys => BasketCategory.RecreationEquipment,
            BasketCategory.RecreationalVehicleInsurance => BasketCategory.RecreationalVehicles,
            BasketCategory.RecreationalVehicleRegistration => BasketCategory.RecreationalVehicles,
            BasketCategory.Books => BasketCategory.ReadingMaterials,
            _ => null,
        };

    // The categories of the children (section 5): nil for a household without children, and the spending of its type of household for
    // one with children, where that type and the quintile both publish it.
    public static bool IsOfTheChildren(BasketCategory category) => category is BasketCategory.ChildrensClothing or BasketCategory.Toys;

    // Whether the basket counts the category: every one but the insurance premiums and the registration of the recreational vehicles,
    // exempt or outside any sales tax, which the basket only takes out of their mother category (section 6).
    public static bool IsInTheBasket(BasketCategory category) =>
        category is not (BasketCategory.RecreationalVehicleInsurance or BasketCategory.RecreationalVehicleRegistration);
}
