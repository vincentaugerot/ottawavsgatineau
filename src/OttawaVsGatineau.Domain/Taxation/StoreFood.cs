namespace OttawaVsGatineau.Domain.Taxation;

// The food purchased from stores of all the households of Canada (docs/methods/panier.md, section 6, decision 4 (b)): its total and
// each of its taxable categories, whose share of the total is the part of the food of each quintile that the basket taxes.
public sealed record StoreFood
{
    public StoreFood(Money total, IEnumerable<StoreFoodCategory> taxable)
    {
        if (taxable is null)
            throw new DomainException("Taxable cannot be missing.");
        if (taxable.Contains(default!))
            throw new DomainException("Taxable cannot hold a missing value.");
        if (total is null || total <= Money.Zero)
            throw new DomainException($"The food purchased from stores, {total}, is missing or not positive.");
        if (taxable.Sum(category => category.Taxable) > total.Amount)
            throw new DomainException($"The taxable food purchased from stores is more than its total, {total}.");

        Total = total;
        Taxable = taxable.ToList().AsReadOnly();
    }

    public Money Total { get; }
    public IReadOnlyList<StoreFoodCategory> Taxable { get; }

    // The taxable share of the food purchased from stores, exact, never rounded: 531 $ of 8 579 $ in 2023.
    public decimal TaxableShare => Taxable.Sum(category => category.Taxable) / Total.Amount;

    // A record compares a list by reference: StoreFood compares the elements of its lists, in their order, so that two
    // StoreFood built from equal lists are equal.
    public bool Equals(StoreFood? other) =>
        other is not null
        && Equals(Total, other.Total)
        && Taxable.SequenceEqual(other.Taxable);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Total);
        foreach (var item in Taxable)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
