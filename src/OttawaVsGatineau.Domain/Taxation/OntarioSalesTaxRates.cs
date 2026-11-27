namespace OttawaVsGatineau.Domain.Taxation;

// The sales tax of Ottawa on the basket (docs/methods/panier.md, section 6): the HST, and the point-of-sale rebates of the provincial
// part of the HST of Ontario on the books and on the children's clothing, each never more than the HST.
public sealed record OntarioSalesTaxRates
{
    public const string HstLine = "sales-tax.hst";

    public OntarioSalesTaxRates(Rate hstRate, Rate booksRebate, Rate childrensClothingRebate)
    {
        HstRate = hstRate ?? throw new DomainException("The sales tax of Ottawa needs the rate of the HST.");
        BooksRebate = booksRebate ?? throw new DomainException("The sales tax of Ottawa needs the point-of-sale rebate on the books.");
        ChildrensClothingRebate = childrensClothingRebate ?? throw new DomainException("The sales tax of Ottawa needs the point-of-sale rebate on the children's clothing.");
        if (booksRebate.Fraction > hstRate.Fraction || childrensClothingRebate.Fraction > hstRate.Fraction)
            throw new DomainException($"A point-of-sale rebate of Ontario is more than the HST, {hstRate.Fraction}.");
    }

    public Rate HstRate { get; }
    public Rate BooksRebate { get; }
    public Rate ChildrensClothingRebate { get; }

    // The HST on the basket (section 7, rule 5): the full rate on the lines at the general rate and of the other paper articles, the
    // rate less its rebate on the children's clothing and on the books, on the rounded lines, rounded once to the cent.
    public OttawaSalesTax On(SalesTaxBasket basket)
    {
        ArgumentNullException.ThrowIfNull(basket);
        var hst = HstRate.Fraction;
        return new OttawaSalesTax(
            basket,
            Money.RoundedToCentHalfUp(
                (hst * (basket.General.Amount + basket.OtherPaperArticles.Amount))
                + ((hst - ChildrensClothingRebate.Fraction) * basket.ChildrensClothing.Amount)
                + ((hst - BooksRebate.Fraction) * basket.Books.Amount)));
    }
}
