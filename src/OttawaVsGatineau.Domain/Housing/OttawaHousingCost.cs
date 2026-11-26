using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// What a rented dwelling of Ottawa costs a household in a year (data/reference-cases/README.md, lines housing.*): its rent, and its
// electricity and heating, the bills of Hydro Ottawa and, when the rent does not include the heating, those of Enbridge Gas, taxes
// included.
public sealed record OttawaHousingCost
{
    public const string RentLine = "housing.rent";
    public const string EnergyLine = "housing.energy";

    public const string RentLabel = "Loyer annuel du logement : 12 fois le loyer mensuel moyen de son quartier, ou de la ville, pour son nombre de chambres";
    public const string EnergyLabel = "Électricité et chauffage : les factures d'électricité et de gaz naturel de l'année, taxes comprises";

    public OttawaHousingCost(Money annualRent, HydroOttawaBill electricity, NaturalGasBill? naturalGas)
    {
        if (annualRent is null || annualRent <= Money.Zero)
            throw new DomainException($"The annual rent of a dwelling, {annualRent}, is missing or not above zero.");
        if (electricity is null)
            throw new DomainException("What a dwelling of Ottawa costs needs its bills of electricity.");

        AnnualRent = annualRent;
        Electricity = electricity;
        NaturalGas = naturalGas;
    }

    public Money AnnualRent { get; }
    public HydroOttawaBill Electricity { get; }
    public NaturalGasBill? NaturalGas { get; }

    // The electricity and the heating of the year, taxes included.
    public Money Energy => Electricity.Total + (NaturalGas?.Total ?? Money.Zero);

    public ComputationTrace RentTrace => new([new ComputationStep(RentLine, RentLabel, null, null, AnnualRent)]);

    public ComputationTrace EnergyTrace =>
        Electricity.Trace
            .Then(NaturalGas?.Trace ?? ComputationTrace.Empty)
            .Then(new ComputationTrace([new ComputationStep(EnergyLine, EnergyLabel, null, null, Energy)]));
}
