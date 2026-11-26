namespace OttawaVsGatineau.Domain.Taxation;

// The sales taxes of a household of Gatineau in a year (data/reference-cases/README.md, lines sales-tax.* of Gatineau): its basket, then
// the GST and the QST on it, and the total of the line "Taxes de vente", their sum.
public sealed record GatineauSalesTax
{
    public GatineauSalesTax(SalesTaxBasket basket, Money gst, Money qst)
    {
        if (gst is null || gst < Money.Zero)
            throw new DomainException($"The GST on a basket, {gst}, is missing or negative.");
        if (qst is null || qst < Money.Zero)
            throw new DomainException($"The QST on a basket, {qst}, is missing or negative.");

        Basket = basket ?? throw new DomainException("The sales taxes of Gatineau need their basket.");
        Gst = gst;
        Qst = qst;
    }

    public SalesTaxBasket Basket { get; }
    public Money Gst { get; }
    public Money Qst { get; }

    // The sales taxes of the year.
    public Money Total => Gst + Qst;

    public ComputationTrace Trace => Basket.Trace.Then(new ComputationTrace(
    [
        new ComputationStep(QuebecSalesTaxRates.GstLine, "TPS sur le panier", null, null, Gst),
        new ComputationStep(QuebecSalesTaxRates.QstLine, "TVQ sur le panier", null, null, Qst),
        new ComputationStep(OttawaSalesTax.TotalLine, "Taxes de vente de l'année", null, null, Total),
    ]));
}
