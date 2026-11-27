namespace OttawaVsGatineau.Domain.Taxation;

// The basket of a household of a year (docs/methods/panier.md, section 7; data/reference-cases/README.md, lines sales-tax.*), the same
// on both sides of the river: the employment income of its adults in dollars of the survey, which places it in the quintiles, then the
// basket in dollars of its year, one line per treatment, each rounded once to the cent. It keeps what it read: its type of household,
// the quintiles of income whose spending it interpolates (1 to 5, one or two that follow each other), and the categories of the
// children whose spending of its type of household replaces that of a quintile, none without children.
public sealed record SalesTaxBasket
{
    public const string ReferenceIncomeLine = "sales-tax.reference-income";
    public const string GeneralLine = "sales-tax.basket.general";
    public const string ChildrensClothingLine = "sales-tax.basket.childrens-clothing";
    public const string BooksLine = "sales-tax.basket.books";
    public const string OtherPaperArticlesLine = "sales-tax.basket.other-paper-articles";
    public const string TotalLine = "sales-tax.basket.total";

    public SalesTaxBasket(int surveyYear, int basketYear, Money referenceIncome, Money general, Money childrensClothing, Money books, Money otherPaperArticles, BasketHousehold household, IEnumerable<int> quintiles, IEnumerable<BasketCategory> householdCategories)
    {
        if (quintiles is null)
            throw new DomainException("Quintiles cannot be missing.");
        if (householdCategories is null)
            throw new DomainException("HouseholdCategories cannot be missing.");
        if (householdCategories.Contains(default!))
            throw new DomainException("HouseholdCategories cannot hold a missing value.");
        if (surveyYear is < 1 or > 9999 || basketYear is < 1 or > 9999)
            throw new DomainException($"The years {surveyYear} and {basketYear} of a basket are not years of the calendar.");
        if (basketYear < surveyYear)
            throw new DomainException($"The basket in dollars of {basketYear} comes before its survey of {surveyYear}.");
        foreach (var (amount, what) in new[] { (referenceIncome, "reference income"), (general, "line at the general rate"), (childrensClothing, "children's clothing"), (books, "books"), (otherPaperArticles, "other paper articles") })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {what} of a basket, {amount}, is missing or negative.");
        }

        if (!Enum.IsDefined(household))
            throw new DomainException($"The type of household {(int)household} of a basket is not one of the survey.");
        var read = quintiles.ToList();
        if (read.Count is < 1 or > 2 || read.Any(quintile => quintile is < 1 or > HouseholdSpending.QuintileCount) || (read.Count == 2 && read[1] != read[0] + 1))
            throw new DomainException($"The quintiles {string.Join(", ", read)} of a basket are not one quintile from 1 to 5 or two that follow each other.");
        var categories = householdCategories.ToList();
        if (categories.Any(category => !Enum.IsDefined(category) || !BasketCategories.IsOfTheChildren(category)) || categories.Distinct().Count() != categories.Count)
            throw new DomainException("The categories that a basket takes from its type of household are not distinct categories of the children.");
        if (household == BasketHousehold.WithoutChildren && categories.Count > 0)
            throw new DomainException("A basket without children takes no category of the children from its type of household.");

        SurveyYear = surveyYear;
        BasketYear = basketYear;
        ReferenceIncome = referenceIncome;
        General = general;
        ChildrensClothing = childrensClothing;
        Books = books;
        OtherPaperArticles = otherPaperArticles;
        Household = household;
        Quintiles = read.AsReadOnly();
        HouseholdCategories = categories.AsReadOnly();
    }

    public int SurveyYear { get; }
    public int BasketYear { get; }
    public Money ReferenceIncome { get; }
    public Money General { get; }
    public Money ChildrensClothing { get; }
    public Money Books { get; }
    public Money OtherPaperArticles { get; }
    public BasketHousehold Household { get; }
    public IReadOnlyList<int> Quintiles { get; }
    public IReadOnlyList<BasketCategory> HouseholdCategories { get; }

    // The basket taxable on at least one side, the sum of its rounded lines.
    public Money Total => General + ChildrensClothing + Books + OtherPaperArticles;

    // The lines of the basket, the same on both sides, under the identifiers and the labels of the reference cases.
    public ComputationTrace Trace => new(
    [
        new ComputationStep(ReferenceIncomeLine, $"Revenu du foyer qui situe son panier, en dollars de {SurveyYear}", null, null, ReferenceIncome),
        new ComputationStep(GeneralLine, $"Panier au taux général des deux côtés, en dollars de {BasketYear}", null, null, General),
        new ComputationStep(ChildrensClothingLine, $"Vêtements pour enfants du panier, en dollars de {BasketYear}", null, null, ChildrensClothing),
        new ComputationStep(BooksLine, $"Livres du panier, en dollars de {BasketYear}", null, null, Books),
        new ComputationStep(OtherPaperArticlesLine, $"Autres articles en papier du panier, en dollars de {BasketYear}", null, null, OtherPaperArticles),
        new ComputationStep(TotalLine, $"Panier taxable d'au moins un côté, en dollars de {BasketYear}", null, null, Total),
    ]);

    // A record compares a list by reference: SalesTaxBasket compares the elements of its lists, in their order, so that two
    // SalesTaxBasket built from equal lists are equal.
    public bool Equals(SalesTaxBasket? other) =>
        other is not null
        && Equals(SurveyYear, other.SurveyYear)
        && Equals(BasketYear, other.BasketYear)
        && Equals(ReferenceIncome, other.ReferenceIncome)
        && Equals(General, other.General)
        && Equals(ChildrensClothing, other.ChildrensClothing)
        && Equals(Books, other.Books)
        && Equals(OtherPaperArticles, other.OtherPaperArticles)
        && Equals(Household, other.Household)
        && Quintiles.SequenceEqual(other.Quintiles)
        && HouseholdCategories.SequenceEqual(other.HouseholdCategories);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(SurveyYear);
        hash.Add(BasketYear);
        hash.Add(ReferenceIncome);
        hash.Add(General);
        hash.Add(ChildrensClothing);
        hash.Add(Books);
        hash.Add(OtherPaperArticles);
        hash.Add(Household);
        foreach (var item in Quintiles)
            hash.Add(item);
        foreach (var item in HouseholdCategories)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
