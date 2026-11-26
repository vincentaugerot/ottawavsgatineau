using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The electricity bills of Hydro-Québec of a year on rate D (data/reference-cases/README.md, lines electricity.* of Gatineau): the
// system access charges, the energy of the first block, the rest of the energy, then the GST and the QST, each on the bill before the
// taxes; each line the sum of the exact amounts of the days, rounded once to the cent.
public sealed record HydroQuebecBill
{
    public const string AccessFeeLine = "electricity.access-fee";
    public const string FirstBlockLine = "electricity.first-block";
    public const string RemainingEnergyLine = "electricity.remaining-energy";
    public const string GstLine = "electricity.gst";
    public const string QstLine = "electricity.qst";
    public const string TotalLine = "electricity.total";

    public HydroQuebecBill(Money accessFee, Money firstBlock, Money remainingEnergy, Money gst, Money qst)
    {
        foreach (var (amount, what) in new[] { (accessFee, "system access charges"), (firstBlock, "energy of the first block"), (remainingEnergy, "rest of the energy"), (gst, "GST"), (qst, "QST") })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {what} of a bill of Hydro-Québec, {amount}, is missing or negative.");
        }

        AccessFee = accessFee;
        FirstBlock = firstBlock;
        RemainingEnergy = remainingEnergy;
        Gst = gst;
        Qst = qst;
    }

    public Money AccessFee { get; }
    public Money FirstBlock { get; }
    public Money RemainingEnergy { get; }
    public Money Gst { get; }
    public Money Qst { get; }

    // The bill before the taxes, on which the GST and the QST are each computed.
    public Money BeforeTax => AccessFee + FirstBlock + RemainingEnergy;

    // The bills of the year, taxes included.
    public Money Total => BeforeTax + Gst + Qst;

    public ComputationTrace Trace => new(
    [
        new ComputationStep(AccessFeeLine, "Frais d'accès au réseau du tarif D d'Hydro-Québec", null, null, AccessFee),
        new ComputationStep(FirstBlockLine, "Énergie du tarif D jusqu'à 40 kWh par jour", null, null, FirstBlock),
        new ComputationStep(RemainingEnergyLine, "Reste de l'énergie du tarif D", null, null, RemainingEnergy),
        new ComputationStep(GstLine, "TPS sur la facture d'électricité", null, null, Gst),
        new ComputationStep(QstLine, "TVQ sur la facture d'électricité", null, null, Qst),
        new ComputationStep(TotalLine, "Facture d'électricité de l'année, taxes comprises", null, null, Total),
    ]);
}
