using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Ontario energy and property tax credit of a household of tenants for a payment period (data/reference-cases/README.md, lines
// benefits.ontario-energy-property.*; the worksheet of the CRA): the occupancy cost, its energy component and its property tax
// component, each at most the occupancy cost, the reduction on the adjusted family net income, and the credit, the two components less
// the reduction, never negative.
public sealed record OntarioEnergyAndPropertyTaxCreditAmount
{
    public const string OccupancyCostLine = "benefits.ontario-energy-property.occupancy-cost";
    public const string EnergyComponentLine = "benefits.ontario-energy-property.energy-component";
    public const string PropertyTaxComponentLine = "benefits.ontario-energy-property.property-tax-component";
    public const string ReductionLine = "benefits.ontario-energy-property.reduction";
    public const string CreditLine = "benefits.ontario-energy-property.credit";

    // The worksheet of the CRA for the credit of a person alone, or of a couple or a parent alone.
    public const string Form = "oeptc-worksheet";

    public OntarioEnergyAndPropertyTaxCreditAmount(Money occupancyCost, Money energyComponent, Money propertyTaxComponent, Money reduction)
    {
        if (occupancyCost is null || occupancyCost < Money.Zero)
            throw new DomainException($"The occupancy cost of the Ontario energy and property tax credit, {occupancyCost}, is missing or negative.");
        if (energyComponent is null || energyComponent < Money.Zero || energyComponent > occupancyCost)
            throw new DomainException($"The energy component of the Ontario energy and property tax credit, {energyComponent}, is missing, negative or above the occupancy cost, {occupancyCost}.");
        if (propertyTaxComponent is null || propertyTaxComponent < Money.Zero || propertyTaxComponent > occupancyCost)
            throw new DomainException($"The property tax component of the Ontario energy and property tax credit, {propertyTaxComponent}, is missing, negative or above the occupancy cost, {occupancyCost}.");
        if (reduction is null || reduction < Money.Zero)
            throw new DomainException($"The reduction of the Ontario energy and property tax credit, {reduction}, is missing or negative.");

        OccupancyCost = occupancyCost;
        EnergyComponent = energyComponent;
        PropertyTaxComponent = propertyTaxComponent;
        Reduction = reduction;
    }

    public Money OccupancyCost { get; }

    public Money EnergyComponent { get; }

    public Money PropertyTaxComponent { get; }

    public Money Reduction { get; }

    public Money Credit => (EnergyComponent + PropertyTaxComponent - Reduction).AtLeastZero();

    public ComputationTrace Trace => new(
    [
        new ComputationStep(OccupancyCostLine, "Coût d'habitation du crédit de l'Ontario pour les coûts d'énergie et les impôts fonciers (CIOCEIF)", Form, "étape 1", OccupancyCost),
        new ComputationStep(EnergyComponentLine, "Composante coûts d'énergie du CIOCEIF", Form, "étape 2", EnergyComponent),
        new ComputationStep(PropertyTaxComponentLine, "Composante impôts fonciers du CIOCEIF", Form, "étape 3", PropertyTaxComponent),
        new ComputationStep(ReductionLine, "Réduction du CIOCEIF selon le revenu", Form, "étape 4, lignes B et C", Reduction),
        new ComputationStep(CreditLine, "Crédit d'impôt de l'Ontario pour les coûts d'énergie et les impôts fonciers", Form, "étape 4, ligne D", Credit),
    ]);
}
