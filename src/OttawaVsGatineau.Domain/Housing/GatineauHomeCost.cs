using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// What a house of Gatineau costs its owner in a year (data/reference-cases/README.md, lines property.* and those of the energy; decision
// of the maintainer of 2026-11-30, task 5.17): its value on the roll, the general property tax at the base rate, the special taxes of the
// public transit and of the debt and the school tax on it, and the residual materials charge, which make the line "Impôt foncier et
// services municipaux", the water and the sewers being in the general tax; and its electricity and heating, the bills of Hydro-Québec of
// the average house of Quebec, taxes included.
public sealed record GatineauHomeCost
{
    public const string TransitTaxLabel = "Taxe foncière spéciale du transport en commun de Gatineau";
    public const string DebtTaxLabel = "Taxe foncière spéciale du service de la dette de Gatineau";

    public GatineauHomeCost(Money assessedValue, Money municipalTax, Money transitTax, Money debtTax, Money schoolTax, Money waste, HydroQuebecBill electricity)
    {
        foreach (var (amount, what) in new[]
                 {
                     (assessedValue, "value on the roll"), (municipalTax, "general property tax"), (transitTax, "special tax of the public transit"),
                     (debtTax, "special tax of the debt"), (schoolTax, "school tax"), (waste, "residual materials charge"),
                 })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {what} of a house of Gatineau, {amount}, is missing or negative.");
        }

        AssessedValue = assessedValue;
        MunicipalTax = municipalTax;
        TransitTax = transitTax;
        DebtTax = debtTax;
        SchoolTax = schoolTax;
        Waste = waste;
        Electricity = electricity ?? throw new DomainException("What a house of Gatineau costs needs its bills of electricity.");
    }

    public Money AssessedValue { get; }
    public Money MunicipalTax { get; }
    public Money TransitTax { get; }
    public Money DebtTax { get; }
    public Money SchoolTax { get; }
    public Money Waste { get; }
    public HydroQuebecBill Electricity { get; }

    // The property tax and the municipal services of the year.
    public Money PropertyTotal => MunicipalTax + TransitTax + DebtTax + SchoolTax + Waste;

    // The electricity and the heating of the year, taxes included: the bills of Hydro-Québec alone.
    public Money Energy => Electricity.Total;

    public ComputationTrace PropertyTrace => new(
    [
        new ComputationStep(OttawaHomeCost.AssessedValueLine, OttawaHomeCost.AssessedValueLabel, null, null, AssessedValue),
        new ComputationStep(OttawaHomeCost.MunicipalTaxLine, OttawaHomeCost.MunicipalTaxLabel, null, null, MunicipalTax),
        new ComputationStep(OttawaHomeCost.TransitTaxLine, TransitTaxLabel, null, null, TransitTax),
        new ComputationStep(OttawaHomeCost.DebtTaxLine, DebtTaxLabel, null, null, DebtTax),
        new ComputationStep(OttawaHomeCost.SchoolTaxLine, OttawaHomeCost.SchoolTaxLabel, null, null, SchoolTax),
        new ComputationStep(OttawaHomeCost.WasteLine, OttawaHomeCost.WasteLabel, null, null, Waste),
        new ComputationStep(OttawaHomeCost.TotalLine, OttawaHomeCost.TotalLabel, null, null, PropertyTotal),
    ]);

    public ComputationTrace EnergyTrace =>
        Electricity.Trace.Then(new ComputationTrace([new ComputationStep(OttawaHousingCost.EnergyLine, OttawaHousingCost.EnergyLabel, null, null, Energy)]));
}
