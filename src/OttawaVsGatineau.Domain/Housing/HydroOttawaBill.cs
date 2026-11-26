using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The electricity bills of Hydro Ottawa of a year (data/reference-cases/README.md, lines electricity.* of Ottawa): its electricity
// charges, its delivery charges, its regulatory charges, the Ontario Electricity Rebate, positive and taken off before the HST, and the
// HST on the bill after the rebate; each the sum of the exact amounts of the months, rounded once to the cent, the tax on the sum of the
// rounded lines before it.
public sealed record HydroOttawaBill
{
    public const string EnergyLine = "electricity.energy";
    public const string DeliveryLine = "electricity.delivery";
    public const string RegulatoryLine = "electricity.regulatory";
    public const string OntarioRebateLine = "electricity.ontario-rebate";
    public const string HstLine = "electricity.hst";
    public const string TotalLine = "electricity.total";

    public HydroOttawaBill(Money energy, Money delivery, Money regulatory, Money ontarioRebate, Money hst)
    {
        foreach (var (amount, what) in new[] { (energy, "electricity charges"), (delivery, "delivery charges"), (regulatory, "regulatory charges"), (ontarioRebate, "Ontario Electricity Rebate"), (hst, "HST") })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {what} of a bill of Hydro Ottawa, {amount}, are missing or negative.");
        }

        if (ontarioRebate > energy + delivery + regulatory)
            throw new DomainException($"The Ontario Electricity Rebate, {ontarioRebate}, is above the bill it is taken off, {energy + delivery + regulatory}.");

        Energy = energy;
        Delivery = delivery;
        Regulatory = regulatory;
        OntarioRebate = ontarioRebate;
        Hst = hst;
    }

    public Money Energy { get; }
    public Money Delivery { get; }
    public Money Regulatory { get; }
    public Money OntarioRebate { get; }
    public Money Hst { get; }

    // The bill before the HST, after the rebate, on which the HST is computed.
    public Money BeforeTax => Energy + Delivery + Regulatory - OntarioRebate;

    // The bills of the year, taxes included.
    public Money Total => BeforeTax + Hst;

    public ComputationTrace Trace => new(
    [
        new ComputationStep(EnergyLine, "Frais d'électricité de la grille tarifaire réglementée, plan par paliers", null, null, Energy),
        new ComputationStep(DeliveryLine, "Frais de livraison d'Hydro Ottawa : frais de service, avenants, transport et pertes en ligne", null, null, Delivery),
        new ComputationStep(RegulatoryLine, "Frais réglementaires de la facture d'Hydro Ottawa", null, null, Regulatory),
        new ComputationStep(OntarioRebateLine, "Remise de l'Ontario pour l'électricité, retranchée avant la TVH", null, null, OntarioRebate),
        new ComputationStep(HstLine, "TVH sur la facture d'électricité", null, null, Hst),
        new ComputationStep(TotalLine, "Facture d'électricité de l'année, taxes comprises", null, null, Total),
    ]);
}
