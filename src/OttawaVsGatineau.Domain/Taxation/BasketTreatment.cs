namespace OttawaVsGatineau.Domain.Taxation;

// How the sales taxes of each side apply to a category of the basket (docs/methods/panier.md, section 6), one line of the basket each:
// the general rate on both sides, the children's clothing (the point-of-sale rebate of Ontario), the books (the same rebate, no QST),
// and the other paper articles (no QST from July 15, 2026).
public enum BasketTreatment
{
    General = 1,
    ChildrensClothing = 2,
    Books = 3,
    OtherPaperArticles = 4,
}
