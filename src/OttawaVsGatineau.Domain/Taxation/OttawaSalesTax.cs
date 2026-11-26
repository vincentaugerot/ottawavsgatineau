namespace OttawaVsGatineau.Domain.Taxation;

// The sales taxes of a household of Ottawa in a year (data/reference-cases/README.md, lines sales-tax.* of Ottawa): its basket, then
// the HST on it, its rebates deducted, and the total of the line "Taxes de vente", the HST alone.
public sealed record OttawaSalesTax
{
    public const string TotalLine = "sales-tax.total";

    public OttawaSalesTax(SalesTaxBasket basket, Money hst)
    {
        if (hst is null || hst < Money.Zero)
            throw new DomainException($"The HST on a basket, {hst}, is missing or negative.");

        Basket = basket ?? throw new DomainException("The sales taxes of Ottawa need their basket.");
        Hst = hst;
    }

    public SalesTaxBasket Basket { get; }
    public Money Hst { get; }

    // The sales taxes of the year.
    public Money Total => Hst;

    public ComputationTrace Trace => Basket.Trace.Then(new ComputationTrace(
    [
        new ComputationStep(OntarioSalesTaxRates.HstLine, "TVH sur le panier, remises de l'Ontario au point de vente déduites", null, null, Hst),
        new ComputationStep(TotalLine, "Taxes de vente de l'année", null, null, Total),
    ]));
}
