using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Ontario energy and property tax credit of a payment period, part of the Ontario Trillium benefit, for a tenant under 64 of an
// ordinary dwelling (data/<year>/ontario/benefits.json, $.energyAndPropertyTaxCredit; the worksheet of the CRA; task 2.10): the
// occupancy cost, a share of the rent; the energy component, the lower of the occupancy cost and of its maximum; the property tax
// component, the lower of the occupancy cost and of its base amount plus the lower of its share of the occupancy cost and of its maximum;
// less its rate on the adjusted net income above the threshold of a person alone, or on the adjusted family net income above that of a
// family. The only benefit that reads the rent (decision of the maintainer, task 2.10): the comparison serves it only with a rent, or,
// since task 5.20, with the property tax of an owner, its occupancy cost as it is (the municipal and education taxes of the year, without
// the waste nor the water, decision of the maintainer of 2026-11-30, task 5.17).
public sealed record OntarioEnergyAndPropertyTaxCredit
{
    public OntarioEnergyAndPropertyTaxCredit(
        Rate rentOccupancyCostRate,
        Money energyComponentMaximum,
        Rate propertyTaxOccupancyCostRate,
        Money propertyTaxOccupancyCostMaximum,
        Money propertyTaxBaseAmount,
        Money singleReductionThreshold,
        Money familyReductionThreshold,
        Rate reductionRate)
    {
        EnergyComponentMaximum = Positive(energyComponentMaximum, "maximum of the energy component");
        PropertyTaxOccupancyCostMaximum = Positive(propertyTaxOccupancyCostMaximum, "maximum of the share of the occupancy cost of the property tax component");
        PropertyTaxBaseAmount = Positive(propertyTaxBaseAmount, "base amount of the property tax component");
        SingleReductionThreshold = Positive(singleReductionThreshold, "reduction threshold of a person alone");
        FamilyReductionThreshold = Positive(familyReductionThreshold, "reduction threshold of a family");
        RentOccupancyCostRate = rentOccupancyCostRate ?? throw new DomainException("The Ontario energy and property tax credit needs the share of the rent of the occupancy cost.");
        PropertyTaxOccupancyCostRate = propertyTaxOccupancyCostRate
            ?? throw new DomainException("The Ontario energy and property tax credit needs the share of the occupancy cost of its property tax component.");
        ReductionRate = reductionRate ?? throw new DomainException("The Ontario energy and property tax credit needs its reduction rate.");
    }

    public Rate RentOccupancyCostRate { get; }

    public Money EnergyComponentMaximum { get; }

    public Rate PropertyTaxOccupancyCostRate { get; }

    public Money PropertyTaxOccupancyCostMaximum { get; }

    public Money PropertyTaxBaseAmount { get; }

    public Money SingleReductionThreshold { get; }

    public Money FamilyReductionThreshold { get; }

    public Rate ReductionRate { get; }

    // The credit of a household that pays that annual rent, a family or a person alone, on that adjusted family net income.
    public OntarioEnergyAndPropertyTaxCreditAmount For(Money annualRent, bool family, Money adjustedFamilyNetIncome)
    {
        if (annualRent is null || annualRent < Money.Zero)
            throw new DomainException($"The annual rent of the Ontario energy and property tax credit, {annualRent}, is missing or negative.");
        if (adjustedFamilyNetIncome is null || adjustedFamilyNetIncome < Money.Zero)
            throw new DomainException($"The adjusted family net income of the Ontario energy and property tax credit, {adjustedFamilyNetIncome}, is missing or negative.");

        return Of(RentOccupancyCostRate.Of(annualRent), family, adjustedFamilyNetIncome);
    }

    // The credit of a household that owns its home and pays that property tax of the year, its occupancy cost as it is.
    public OntarioEnergyAndPropertyTaxCreditAmount ForPropertyTax(Money propertyTax, bool family, Money adjustedFamilyNetIncome)
    {
        if (propertyTax is null || propertyTax < Money.Zero)
            throw new DomainException($"The property tax of the Ontario energy and property tax credit, {propertyTax}, is missing or negative.");
        if (adjustedFamilyNetIncome is null || adjustedFamilyNetIncome < Money.Zero)
            throw new DomainException($"The adjusted family net income of the Ontario energy and property tax credit, {adjustedFamilyNetIncome}, is missing or negative.");

        return Of(propertyTax, family, adjustedFamilyNetIncome);
    }

    private OntarioEnergyAndPropertyTaxCreditAmount Of(Money occupancyCost, bool family, Money adjustedFamilyNetIncome)
    {
        var energy = Money.Min(occupancyCost, EnergyComponentMaximum);
        var propertyTax = Money.Min(occupancyCost, PropertyTaxBaseAmount + Money.Min(PropertyTaxOccupancyCostRate.Of(occupancyCost), PropertyTaxOccupancyCostMaximum));
        var threshold = family ? FamilyReductionThreshold : SingleReductionThreshold;
        return new OntarioEnergyAndPropertyTaxCreditAmount(occupancyCost, energy, propertyTax, ReductionRate.Of((adjustedFamilyNetIncome - threshold).AtLeastZero()));
    }

    private static Money Positive(Money amount, string what) =>
        amount is not null && amount > Money.Zero
            ? amount
            : throw new DomainException($"The {what} of the Ontario energy and property tax credit, {amount}, is missing or not positive.");
}
