namespace OttawaVsGatineau.Domain.Taxation;

// The household basket of the Survey of Household Spending (docs/methods/panier.md, sections 4 to 7; decisions of the maintainer of
// 2026-11-26): the consumer price index of the year of the survey, of the year of the dollars of the deciles of the Canadian Income
// Survey and of the year of the basket, the five quintiles of income with their spending, the spending on the categories of the children
// of a couple with children and of a parent without spouse, and the food purchased from stores with its taxable categories. Its basket
// for a household: the categories of the two quintiles whose mean incomes frame the employment income of its adults, brought into the
// dollars of the survey, each interpolated between them, then summed by treatment and brought into the dollars of the basket.
public sealed record HouseholdSpending
{
    // The quintiles of income of the survey, from the lowest to the highest.
    public const int QuintileCount = 5;

    public HouseholdSpending(PriceIndex surveyPriceIndex, PriceIndex incomePriceIndex, PriceIndex basketPriceIndex, IEnumerable<SpendingQuintile> quintiles, IEnumerable<CategorySpending> coupleWithChildren, IEnumerable<CategorySpending> loneParent, StoreFood storeFood)
    {
        if (quintiles is null)
            throw new DomainException("Quintiles cannot be missing.");
        if (quintiles.Contains(default!))
            throw new DomainException("Quintiles cannot hold a missing value.");
        if (coupleWithChildren is null)
            throw new DomainException("CoupleWithChildren cannot be missing.");
        if (coupleWithChildren.Contains(default!))
            throw new DomainException("CoupleWithChildren cannot hold a missing value.");
        if (loneParent is null)
            throw new DomainException("LoneParent cannot be missing.");
        if (loneParent.Contains(default!))
            throw new DomainException("LoneParent cannot hold a missing value.");
        if (surveyPriceIndex is null || incomePriceIndex is null || basketPriceIndex is null)
            throw new DomainException("The household basket needs the price index of the survey, of the dollars of the deciles and of the basket.");
        if (basketPriceIndex.Year < surveyPriceIndex.Year)
            throw new DomainException($"The basket in dollars of {basketPriceIndex.Year} comes before its survey of {surveyPriceIndex.Year}.");
        if (quintiles.Count() != QuintileCount)
            throw new DomainException($"The household basket has {quintiles.Count()} quintiles of income, not {QuintileCount}.");
        if (quintiles.Zip(quintiles.Skip(1)).Any(pair => pair.Second.MeanIncome <= pair.First.MeanIncome))
            throw new DomainException("The mean incomes of the quintiles of the household basket do not rise from one quintile to the next.");
        foreach (var (type, what) in new[] { (coupleWithChildren, "a couple with children"), (loneParent, "a parent without spouse") })
        {
            if (type.FirstOrDefault(spending => !BasketCategories.IsOfTheChildren(spending.Category)) is { } other)
                throw new DomainException($"The spending of {what} names {other.Category}, not a category of the children.");
            if (type.GroupBy(spending => spending.Category).FirstOrDefault(group => group.Count() > 1) is { } twice)
                throw new DomainException($"The spending of {what} names {twice.Key} more than once.");
        }

        SurveyPriceIndex = surveyPriceIndex;
        IncomePriceIndex = incomePriceIndex;
        BasketPriceIndex = basketPriceIndex;
        Quintiles = quintiles.ToList().AsReadOnly();
        CoupleWithChildren = coupleWithChildren.ToList().AsReadOnly();
        LoneParent = loneParent.ToList().AsReadOnly();
        StoreFood = storeFood ?? throw new DomainException("The household basket needs the food purchased from stores.");
    }

    public PriceIndex SurveyPriceIndex { get; }
    public PriceIndex IncomePriceIndex { get; }
    public PriceIndex BasketPriceIndex { get; }
    public IReadOnlyList<SpendingQuintile> Quintiles { get; }
    public IReadOnlyList<CategorySpending> CoupleWithChildren { get; }
    public IReadOnlyList<CategorySpending> LoneParent { get; }
    public StoreFood StoreFood { get; }

    // The basket of a household of that employment income, the gross employment income of its adults, and of that type (section 7):
    // the income brought into the dollars of the survey and rounded to the cent; the quintiles whose mean incomes, in the same dollars,
    // frame it, the first below the mean income of the first, the last above that of the last; each category interpolated between them,
    // never rounded; each line of the basket the exact sum of the categories of its treatment brought into the dollars of the basket,
    // rounded once to the cent.
    public SalesTaxBasket BasketOf(Money employmentIncome, BasketHousehold household)
    {
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income of a household basket, {employmentIncome}, is missing or negative.");
        if (!Enum.IsDefined(household))
            throw new DomainException($"The type of household {(int)household} of a basket is not one of the survey.");

        var reference = Money.RoundedToCentHalfUp(employmentIncome.Amount * SurveyPriceIndex.Index / BasketPriceIndex.Index);
        var (lower, upper, weight) = Position(reference.Amount);
        var from = SpendingOf(Quintiles[lower], household);
        var to = SpendingOf(Quintiles[upper], household);

        var sums = Enum.GetValues<BasketTreatment>().ToDictionary(treatment => treatment, _ => 0m);
        foreach (var category in from.Spending.Keys.Union(to.Spending.Keys))
        {
            var start = from.Spending.GetValueOrDefault(category);
            sums[BasketCategories.TreatmentOf(category)] += start + (weight * (to.Spending.GetValueOrDefault(category) - start));
        }

        Money Line(BasketTreatment treatment) => Money.RoundedToCentHalfUp(sums[treatment] * BasketPriceIndex.Index / SurveyPriceIndex.Index);
        return new SalesTaxBasket(
            SurveyPriceIndex.Year,
            BasketPriceIndex.Year,
            reference,
            Line(BasketTreatment.General),
            Line(BasketTreatment.ChildrensClothing),
            Line(BasketTreatment.Books),
            Line(BasketTreatment.OtherPaperArticles),
            household,
            new[] { lower + 1, upper + 1 }.Distinct(),
            from.FromHousehold.Union(to.FromHousehold).Order());
    }

    // The mean income of each quintile in dollars of the survey, exact: the mean of its two deciles brought from the dollars of the
    // Canadian Income Survey.
    public IReadOnlyList<decimal> MeanIncomesInSurveyDollars =>
        [.. Quintiles.Select(quintile => quintile.MeanIncome * SurveyPriceIndex.Index / IncomePriceIndex.Index)];

    // The index of the quintiles that frame that income in dollars of the survey, and the weight of the upper one; a single quintile,
    // the first or the last, outside their mean incomes (no extrapolation, section 4).
    private (int Lower, int Upper, decimal Weight) Position(decimal income)
    {
        var means = MeanIncomesInSurveyDollars;
        if (income <= means[0])
            return (0, 0, 0m);
        if (income >= means[^1])
            return (means.Count - 1, means.Count - 1, 0m);

        var lower = Enumerable.Range(0, means.Count).Last(index => means[index] <= income);
        return (lower, lower + 1, (income - means[lower]) / (means[lower + 1] - means[lower]));
    }

    // The spending of a quintile that the basket of that type of household reads, in dollars of the survey (rules 2 and 3 of section 7):
    // each mother less its daughters published in the quintile; a category of the children nil without children, that of the type of
    // household where the quintile and the type both publish it, and left in its mother where the type suppresses it; the two daughters
    // that no sales tax reaches left out; the food purchased from stores at its taxable share. With the categories of the children whose
    // spending of the type of household it reads.
    private SpendingOfQuintile SpendingOf(SpendingQuintile quintile, BasketHousehold household)
    {
        var spending = quintile.Spending.ToDictionary(category => category.Category, category => category.Amount.Amount);
        var fromHousehold = new List<BasketCategory>();
        IReadOnlyList<CategorySpending>? type = household switch
        {
            BasketHousehold.CoupleWithChildren => CoupleWithChildren,
            BasketHousehold.LoneParent => LoneParent,
            _ => null,
        };

        foreach (var daughter in quintile.Spending)
        {
            if (BasketCategories.MotherOf(daughter.Category) is not { } mother)
                continue;

            if (!BasketCategories.IsOfTheChildren(daughter.Category))
            {
                spending[mother] -= daughter.Amount.Amount;
                continue;
            }

            if (type is null)
            {
                spending[mother] -= daughter.Amount.Amount;
                spending[daughter.Category] = 0m;
            }
            else if (type.FirstOrDefault(spent => spent.Category == daughter.Category) is { } ofType)
            {
                spending[mother] -= daughter.Amount.Amount;
                spending[daughter.Category] = ofType.Amount.Amount;
                fromHousehold.Add(daughter.Category);
            }
            else
            {
                spending.Remove(daughter.Category);
            }
        }

        foreach (var category in spending.Keys.Where(category => !BasketCategories.IsInTheBasket(category)).ToArray())
            spending.Remove(category);
        if (spending.ContainsKey(BasketCategory.StoreFood))
            spending[BasketCategory.StoreFood] *= StoreFood.TaxableShare;

        return new SpendingOfQuintile(spending, fromHousehold);
    }

    // A record compares a list by reference: HouseholdSpending compares the elements of its lists, in their order, so that two
    // HouseholdSpending built from equal lists are equal.
    public bool Equals(HouseholdSpending? other) =>
        other is not null
        && Equals(SurveyPriceIndex, other.SurveyPriceIndex)
        && Equals(IncomePriceIndex, other.IncomePriceIndex)
        && Equals(BasketPriceIndex, other.BasketPriceIndex)
        && Quintiles.SequenceEqual(other.Quintiles)
        && CoupleWithChildren.SequenceEqual(other.CoupleWithChildren)
        && LoneParent.SequenceEqual(other.LoneParent)
        && Equals(StoreFood, other.StoreFood);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(SurveyPriceIndex);
        hash.Add(IncomePriceIndex);
        hash.Add(BasketPriceIndex);
        foreach (var item in Quintiles)
            hash.Add(item);
        foreach (var item in CoupleWithChildren)
            hash.Add(item);
        foreach (var item in LoneParent)
            hash.Add(item);
        hash.Add(StoreFood);
        return hash.ToHashCode();
    }

    // The spending of one quintile that a basket reads, by category, and the categories of the children taken from the type of household.
    private sealed record SpendingOfQuintile(IReadOnlyDictionary<BasketCategory, decimal> Spending, IReadOnlyList<BasketCategory> FromHousehold);
}
