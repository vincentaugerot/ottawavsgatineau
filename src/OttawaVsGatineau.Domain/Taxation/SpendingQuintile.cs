namespace OttawaVsGatineau.Domain.Taxation;

// A quintile of income of the household basket (docs/methods/panier.md, section 4): the mean income of each of its two deciles of the
// Canadian Income Survey, in dollars of the year of that survey, and the average spending per household of the quintile on each category
// of the basket of the Survey of Household Spending, a cell that Statistics Canada suppresses left out and never estimated. Each category
// once at most, and a daughter that its mother leaves out (BasketCategories.MotherOf) with its mother and no more than it.
public sealed record SpendingQuintile
{
    public SpendingQuintile(Money lowerDecileMeanIncome, Money upperDecileMeanIncome, IEnumerable<CategorySpending> spending)
    {
        if (spending is null)
            throw new DomainException("Spending cannot be missing.");
        if (spending.Contains(default!))
            throw new DomainException("Spending cannot hold a missing value.");
        if (lowerDecileMeanIncome is null || lowerDecileMeanIncome <= Money.Zero)
            throw new DomainException($"The mean income of the lower decile of a quintile, {lowerDecileMeanIncome}, is missing or not positive.");
        if (upperDecileMeanIncome is null || upperDecileMeanIncome < lowerDecileMeanIncome)
            throw new DomainException($"The mean income of the upper decile of a quintile, {upperDecileMeanIncome}, is missing or below that of its lower decile, {lowerDecileMeanIncome}.");
        if (spending.GroupBy(category => category.Category).FirstOrDefault(group => group.Count() > 1) is { } twice)
            throw new DomainException($"The spending of a quintile names {twice.Key} more than once.");
        foreach (var daughter in spending)
        {
            if (BasketCategories.MotherOf(daughter.Category) is not { } mother)
                continue;
            if (spending.FirstOrDefault(category => category.Category == mother) is not { } published)
                throw new DomainException($"The spending of a quintile on {daughter.Category} needs that on {mother}, which holds it.");
            if (spending.Where(category => BasketCategories.MotherOf(category.Category) == mother).Sum(category => category.Amount.Amount) > published.Amount.Amount)
                throw new DomainException($"The spending of a quintile on the daughters of {mother} is more than its own, {published.Amount}.");
        }

        LowerDecileMeanIncome = lowerDecileMeanIncome;
        UpperDecileMeanIncome = upperDecileMeanIncome;
        Spending = spending.ToList().AsReadOnly();
    }

    public Money LowerDecileMeanIncome { get; }
    public Money UpperDecileMeanIncome { get; }
    public IReadOnlyList<CategorySpending> Spending { get; }

    // The mean income of the quintile, that of its two deciles of the same size, exact (interpretation 2, section 4).
    public decimal MeanIncome => (LowerDecileMeanIncome.Amount + UpperDecileMeanIncome.Amount) / 2m;

    // The spending of the quintile on that category, null where Statistics Canada suppresses it.
    public Money? SpendingOn(BasketCategory category) => Spending.FirstOrDefault(spending => spending.Category == category)?.Amount;

    // A record compares a list by reference: SpendingQuintile compares the elements of its lists, in their order, so that two
    // SpendingQuintile built from equal lists are equal.
    public bool Equals(SpendingQuintile? other) =>
        other is not null
        && Equals(LowerDecileMeanIncome, other.LowerDecileMeanIncome)
        && Equals(UpperDecileMeanIncome, other.UpperDecileMeanIncome)
        && Spending.SequenceEqual(other.Spending);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(LowerDecileMeanIncome);
        hash.Add(UpperDecileMeanIncome);
        foreach (var item in Spending)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
