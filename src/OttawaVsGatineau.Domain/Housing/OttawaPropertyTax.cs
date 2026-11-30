using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The property tax of a house of Ottawa (data/<year>/ottawa/property-tax.json; task 5.18): the New Housing Price Index of the month of
// the valuation date of MPAC, January 2016, and of the last month published, which bring a price of today back to an assessed value
// (docs/methods/valeur-imposable-ottawa.md, an estimate, decision of the maintainer of 2026-11-30, task 5.17), the municipal rate of a
// house of the urban area, the residential education rate of Ontario, and the solid waste charge of the tax bill of a house.
public sealed record OttawaPropertyTax
{
    public OttawaPropertyTax(decimal valuationIndex, decimal comparisonIndex, Rate municipalRate, Rate educationRate, Money solidWasteCharge)
    {
        if (valuationIndex <= 0m || comparisonIndex <= 0m)
            throw new DomainException($"The price indexes of the assessed value, {valuationIndex} and {comparisonIndex}, are not above zero.");
        if (solidWasteCharge is null || solidWasteCharge < Money.Zero)
            throw new DomainException($"The solid waste charge of a house, {solidWasteCharge}, is missing or negative.");

        ValuationIndex = valuationIndex;
        ComparisonIndex = comparisonIndex;
        MunicipalRate = municipalRate ?? throw new DomainException("The property tax of Ottawa needs its municipal rate.");
        EducationRate = educationRate ?? throw new DomainException("The property tax of Ottawa needs its education rate.");
        SolidWasteCharge = solidWasteCharge;
    }

    public decimal ValuationIndex { get; }
    public decimal ComparisonIndex { get; }
    public Rate MunicipalRate { get; }
    public Rate EducationRate { get; }
    public Money SolidWasteCharge { get; }

    // The assessed value of a house of that price: the price times the index of the valuation date divided by the index of the last
    // month, the ratio kept whole, rounded once to the cent, its half up.
    public Money AssessedValueOf(Money price)
    {
        if (price is null || price <= Money.Zero)
            throw new DomainException($"The price of a house, {price}, is missing or not above zero.");
        return Money.RoundedToCentHalfUp(price.Amount * ValuationIndex / ComparisonIndex);
    }
}
