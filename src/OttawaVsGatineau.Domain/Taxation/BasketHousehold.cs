namespace OttawaVsGatineau.Domain.Taxation;

// The type of household whose spending on the categories of the children replaces that of its quintile (docs/methods/panier.md,
// section 5): a household without children, whose categories of the children are nil, a couple with children ("Couples avec
// enfants") or a parent without spouse ("Ménages monoparentaux sans personne additionnelle") of the Survey of Household Spending.
public enum BasketHousehold
{
    WithoutChildren = 1,
    CoupleWithChildren = 2,
    LoneParent = 3,
}
