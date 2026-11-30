using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// What a house of Ottawa costs its owner in a year (data/reference-cases/README.md, lines property.* and those of the energy; decision of
// the maintainer of 2026-11-30, task 5.17): its assessed value, the municipal tax and the education tax on it, the solid waste charge and
// the water bill, which make the line "Impôt foncier et services municipaux"; and its electricity and heating, the bills of Hydro Ottawa
// and of Enbridge Gas of the average house of Ontario, taxes included. The assessed value is a base, never paid.
public sealed record OttawaHomeCost
{
    public const string AssessedValueLine = "property.assessed-value";
    public const string MunicipalTaxLine = "property.municipal-tax";
    public const string TransitTaxLine = "property.transit-tax";
    public const string DebtTaxLine = "property.debt-tax";
    public const string SchoolTaxLine = "property.school-tax";
    public const string WasteLine = "property.waste";
    public const string TotalLine = "property.total";

    public const string AssessedValueLabel = "Valeur imposable de la maison : à Ottawa, le prix ramené au 1er janvier 2016 par l'indice des prix des logements neufs ; à Gatineau, la valeur au rôle, le prix divisé par le facteur comparatif";
    public const string MunicipalTaxLabel = "Impôt foncier municipal : le taux municipal urbain implicite à Ottawa, le taux de base de la taxe foncière générale à Gatineau";
    public const string SchoolTaxLabel = "Impôt scolaire : le taux scolaire résidentiel de l'Ontario à Ottawa, la taxe scolaire du Québec à Gatineau";
    public const string WasteLabel = "Ordures : les frais des déchets solides du compte d'impôt d'Ottawa, la compensation des matières résiduelles de Gatineau";
    public const string TotalLabel = "Impôt foncier et services municipaux de l'année";

    public OttawaHomeCost(Money assessedValue, Money municipalTax, Money schoolTax, Money waste, OttawaWaterBill water, HydroOttawaBill electricity, NaturalGasBill naturalGas)
    {
        foreach (var (amount, what) in new[] { (assessedValue, "assessed value"), (municipalTax, "municipal tax"), (schoolTax, "education tax"), (waste, "solid waste charge") })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {what} of a house of Ottawa, {amount}, is missing or negative.");
        }

        AssessedValue = assessedValue;
        MunicipalTax = municipalTax;
        SchoolTax = schoolTax;
        Waste = waste;
        Water = water ?? throw new DomainException("What a house of Ottawa costs needs its water bill.");
        Electricity = electricity ?? throw new DomainException("What a house of Ottawa costs needs its bills of electricity.");
        NaturalGas = naturalGas ?? throw new DomainException("What a house of Ottawa costs needs its bills of natural gas.");
    }

    public Money AssessedValue { get; }
    public Money MunicipalTax { get; }
    public Money SchoolTax { get; }
    public Money Waste { get; }
    public OttawaWaterBill Water { get; }
    public HydroOttawaBill Electricity { get; }
    public NaturalGasBill NaturalGas { get; }

    // The property tax and the municipal services of the year: the municipal and education taxes, the waste and the water.
    public Money PropertyTotal => MunicipalTax + SchoolTax + Waste + Water.Total;

    // The property tax of the year, municipal and education, without the waste nor the water: the occupancy cost of an owner for the
    // Ontario energy and property tax credit (decision of the maintainer of 2026-11-30, task 5.17).
    public Money PropertyTax => MunicipalTax + SchoolTax;

    // The electricity and the heating of the year, taxes included.
    public Money Energy => Electricity.Total + NaturalGas.Total;

    public ComputationTrace PropertyTrace => new ComputationTrace(
        [
            new ComputationStep(AssessedValueLine, AssessedValueLabel, null, null, AssessedValue),
            new ComputationStep(MunicipalTaxLine, MunicipalTaxLabel, null, null, MunicipalTax),
            new ComputationStep(SchoolTaxLine, SchoolTaxLabel, null, null, SchoolTax),
            new ComputationStep(WasteLine, WasteLabel, null, null, Waste),
        ])
        .Then(Water.Trace)
        .Then(new ComputationTrace([new ComputationStep(TotalLine, TotalLabel, null, null, PropertyTotal)]));

    public ComputationTrace EnergyTrace =>
        Electricity.Trace
            .Then(NaturalGas.Trace)
            .Then(new ComputationTrace([new ComputationStep(OttawaHousingCost.EnergyLine, OttawaHousingCost.EnergyLabel, null, null, Energy)]));
}
