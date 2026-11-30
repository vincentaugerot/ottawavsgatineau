using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The water bill of a year of a house of Ottawa (data/reference-cases/README.md, lines property.water.*): its fixed charges and its
// consumption charges, each rounded once to the cent.
public sealed record OttawaWaterBill
{
    public const string FixedChargesLine = "property.water.fixed-charges";
    public const string ConsumptionChargesLine = "property.water.consumption-charges";

    public OttawaWaterBill(Money fixedCharges, Money consumptionCharges)
    {
        if (fixedCharges is null || fixedCharges < Money.Zero)
            throw new DomainException($"The fixed charges of a water bill, {fixedCharges}, are missing or negative.");
        if (consumptionCharges is null || consumptionCharges < Money.Zero)
            throw new DomainException($"The consumption charges of a water bill, {consumptionCharges}, are missing or negative.");

        FixedCharges = fixedCharges;
        ConsumptionCharges = consumptionCharges;
    }

    public Money FixedCharges { get; }
    public Money ConsumptionCharges { get; }

    public Money Total => FixedCharges + ConsumptionCharges;

    public ComputationTrace Trace => new(
    [
        new ComputationStep(FixedChargesLine, "Frais fixes de la facture d'eau d'Ottawa : l'eau et les eaux usées au jour, les incendies et les eaux pluviales au prorata des jours", null, null, FixedCharges),
        new ComputationStep(ConsumptionChargesLine, "Eau et eaux usées consommées à Ottawa, par tranches mensuelles, sur la consommation estimée", null, null, ConsumptionCharges),
    ]);
}
