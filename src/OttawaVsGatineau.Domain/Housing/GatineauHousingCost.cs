using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// What a rented dwelling of Gatineau costs a household in a year (data/reference-cases/README.md, lines housing.*): its rent, and its
// electricity and heating, the bills of Hydro-Québec on rate D, taxes included, which hold the heating when the rent does not.
public sealed record GatineauHousingCost
{
    public GatineauHousingCost(Money annualRent, HydroQuebecBill electricity)
    {
        if (annualRent is null || annualRent <= Money.Zero)
            throw new DomainException($"The annual rent of a dwelling, {annualRent}, is missing or not above zero.");

        AnnualRent = annualRent;
        Electricity = electricity ?? throw new DomainException("What a dwelling of Gatineau costs needs its bills of electricity.");
    }

    public Money AnnualRent { get; }
    public HydroQuebecBill Electricity { get; }

    // The electricity and the heating of the year, taxes included: the bills of Hydro-Québec alone.
    public Money Energy => Electricity.Total;

    public ComputationTrace RentTrace => new([new ComputationStep(OttawaHousingCost.RentLine, OttawaHousingCost.RentLabel, null, null, AnnualRent)]);

    public ComputationTrace EnergyTrace =>
        Electricity.Trace.Then(new ComputationTrace([new ComputationStep(OttawaHousingCost.EnergyLine, OttawaHousingCost.EnergyLabel, null, null, Energy)]));
}
