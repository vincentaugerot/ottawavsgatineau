namespace OttawaVsGatineau.Domain.Taxation;

// A category of the food purchased from stores that the GST and the HST tax (docs/methods/panier.md, section 6): its spending by all
// the households of Canada (table 11-10-0125-01) and the part of it that is taxable (1, the whole category).
public sealed record StoreFoodCategory
{
    public StoreFoodCategory(Money spending, Rate taxablePart)
    {
        if (spending is null || spending < Money.Zero)
            throw new DomainException($"The spending on a taxable category of food, {spending}, is missing or negative.");

        Spending = spending;
        TaxablePart = taxablePart ?? throw new DomainException("A taxable category of food needs its taxable part.");
    }

    public Money Spending { get; }
    public Rate TaxablePart { get; }

    // The taxable spending of the category, exact.
    public decimal Taxable => Spending.Amount * TaxablePart.Fraction;
}
