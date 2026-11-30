using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The municipal taxes of a house of Gatineau (data/<year>/gatineau/property-tax.json; task 5.18): the comparative factor of the roll of
// the year, which brings a price of the year back to its value on the roll, that of the school tax, the base rate of the general
// property tax of the residential category (without the rates of a neighbourhood unit, decision of the maintainer of 2026-11-30, task
// 5.17), the special taxes of the public transit and of the debt, and the residual materials charge of a dwelling.
public sealed record GatineauPropertyTax
{
    public GatineauPropertyTax(decimal comparativeFactor, decimal schoolComparativeFactor, Rate baseRate, Rate transitRate, Rate debtRate, Money residualMaterialsCharge)
    {
        if (comparativeFactor <= 0m || schoolComparativeFactor <= 0m)
            throw new DomainException($"The comparative factors of the roll, {comparativeFactor} and {schoolComparativeFactor}, are not above zero.");
        if (residualMaterialsCharge is null || residualMaterialsCharge < Money.Zero)
            throw new DomainException($"The residual materials charge of a dwelling, {residualMaterialsCharge}, is missing or negative.");

        ComparativeFactor = comparativeFactor;
        SchoolComparativeFactor = schoolComparativeFactor;
        BaseRate = baseRate ?? throw new DomainException("The municipal taxes of Gatineau need the base rate of the general property tax.");
        TransitRate = transitRate ?? throw new DomainException("The municipal taxes of Gatineau need the rate of the special tax of the public transit.");
        DebtRate = debtRate ?? throw new DomainException("The municipal taxes of Gatineau need the rate of the special tax of the debt.");
        ResidualMaterialsCharge = residualMaterialsCharge;
    }

    public decimal ComparativeFactor { get; }
    public decimal SchoolComparativeFactor { get; }
    public Rate BaseRate { get; }
    public Rate TransitRate { get; }
    public Rate DebtRate { get; }
    public Money ResidualMaterialsCharge { get; }

    // The value on the roll of a house sold at that price: the price divided by the comparative factor, rounded once to the cent, its
    // half up.
    public Money AssessedValueOf(Money price)
    {
        if (price is null || price <= Money.Zero)
            throw new DomainException($"The price of a house, {price}, is missing or not above zero.");
        return Money.RoundedToCentHalfUp(price.Amount / ComparativeFactor);
    }

    // The standardized value of the school tax: the value on the roll times the comparative factor of the school tax, rounded to the cent.
    public Money UniformValueOf(Money assessedValue) => Money.RoundedToCentHalfUp(assessedValue.Amount * SchoolComparativeFactor);

    // The base of the transfer duties of a house of that price and that value on the roll: the highest of its price and of its value on
    // the roll times the comparative factor, rounded to the cent (the amount of the deed being its price).
    public Money TransferBaseOf(Money price, Money assessedValue) =>
        Money.Max(price, Money.RoundedToCentHalfUp(assessedValue.Amount * ComparativeFactor));
}
