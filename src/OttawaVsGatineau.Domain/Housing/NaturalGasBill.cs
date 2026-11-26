using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The natural gas bills of Enbridge Gas of a year on rate 1 (data/reference-cases/README.md, lines natural-gas.*): the customer charges,
// the delivery, the transportation, the gas supply, the cost adjustment (negative when it is a credit), then the HST on their sum; each
// line the sum of the exact amounts of the months, rounded once to the cent.
public sealed record NaturalGasBill
{
    public const string CustomerChargeLine = "natural-gas.customer-charge";
    public const string DeliveryLine = "natural-gas.delivery";
    public const string TransportationLine = "natural-gas.transportation";
    public const string CommodityLine = "natural-gas.commodity";
    public const string CostAdjustmentLine = "natural-gas.cost-adjustment";
    public const string HstLine = "natural-gas.hst";
    public const string TotalLine = "natural-gas.total";

    public NaturalGasBill(Money customerCharge, Money delivery, Money transportation, Money commodity, Money costAdjustment, Money hst)
    {
        foreach (var (amount, what) in new[] { (customerCharge, "customer charges"), (delivery, "delivery"), (transportation, "transportation"), (commodity, "gas supply"), (hst, "HST") })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {what} of a bill of Enbridge Gas, {amount}, is missing or negative.");
        }

        if (costAdjustment is null)
            throw new DomainException("A bill of Enbridge Gas needs its cost adjustment, even zero.");
        if (customerCharge + delivery + transportation + commodity + costAdjustment < Money.Zero)
            throw new DomainException($"The cost adjustment of a bill of Enbridge Gas, {costAdjustment}, takes off more than the rest of the bill.");

        CustomerCharge = customerCharge;
        Delivery = delivery;
        Transportation = transportation;
        Commodity = commodity;
        CostAdjustment = costAdjustment;
        Hst = hst;
    }

    public Money CustomerCharge { get; }
    public Money Delivery { get; }
    public Money Transportation { get; }
    public Money Commodity { get; }
    public Money CostAdjustment { get; }
    public Money Hst { get; }

    // The bill before the HST, on which the HST is computed.
    public Money BeforeTax => CustomerCharge + Delivery + Transportation + Commodity + CostAdjustment;

    // The bills of the year, taxes included.
    public Money Total => BeforeTax + Hst;

    public ComputationTrace Trace => new(
    [
        new ComputationStep(CustomerChargeLine, "Frais mensuels du client du tarif 1 d'Enbridge Gas", null, null, CustomerCharge),
        new ComputationStep(DeliveryLine, "Livraison du gaz naturel, par tranches mensuelles", null, null, Delivery),
        new ComputationStep(TransportationLine, "Transport du gaz naturel vers Enbridge", null, null, Transportation),
        new ComputationStep(CommodityLine, "Approvisionnement en gaz naturel", null, null, Commodity),
        new ComputationStep(CostAdjustmentLine, "Ajustement des coûts du gaz naturel, négatif quand c'est un crédit", null, null, CostAdjustment),
        new ComputationStep(HstLine, "TVH sur la facture de gaz naturel", null, null, Hst),
        new ComputationStep(TotalLine, "Facture de gaz naturel de l'année, taxes comprises", null, null, Total),
    ]);
}
