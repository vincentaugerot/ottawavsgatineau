namespace OttawaVsGatineau.Domain.Taxation;

// The sales taxes of Gatineau on the basket (docs/methods/panier.md, section 6): the GST and the QST, the QST of the books (nil) and
// that of the other paper articles in its periods of effect, each starting the day after the end of the one before (at the general rate
// until July 14, 2026, nil from July 15).
public sealed record QuebecSalesTaxRates
{
    public const string GstLine = "sales-tax.gst";
    public const string QstLine = "sales-tax.qst";

    public QuebecSalesTaxRates(Rate gstRate, Rate qstRate, Rate booksQstRate, IEnumerable<SalesTaxPeriod> otherPaperArticlesQst)
    {
        if (otherPaperArticlesQst is null)
            throw new DomainException("OtherPaperArticlesQst cannot be missing.");
        if (otherPaperArticlesQst.Contains(default!))
            throw new DomainException("OtherPaperArticlesQst cannot hold a missing value.");
        var periods = otherPaperArticlesQst.ToList();
        if (periods.Count == 0)
            throw new DomainException("The QST of the other paper articles needs at least one period of effect.");
        for (var index = 1; index < periods.Count; index++)
        {
            if (!periods[index].Follows(periods[index - 1]))
                throw new DomainException(
                    $"The period {index} of the QST of the other paper articles starts on {periods[index].From:yyyy-MM-dd}, not the day after the end of the one before, {periods[index - 1].Until:yyyy-MM-dd}.");
        }

        GstRate = gstRate ?? throw new DomainException("The sales taxes of Gatineau need the rate of the GST.");
        QstRate = qstRate ?? throw new DomainException("The sales taxes of Gatineau need the rate of the QST.");
        BooksQstRate = booksQstRate ?? throw new DomainException("The sales taxes of Gatineau need the rate of the QST of the books.");
        OtherPaperArticlesQst = periods.AsReadOnly();
    }

    public Rate GstRate { get; }
    public Rate QstRate { get; }
    public Rate BooksQstRate { get; }
    public IReadOnlyList<SalesTaxPeriod> OtherPaperArticlesQst { get; }

    // Whether the periods of the QST of the other paper articles cover every day of that year.
    public bool Covers(int year) => SalesTaxPeriod.CoverYear(OtherPaperArticlesQst, year);

    // The GST and the QST on the basket of that year (section 7, rule 5), each on the rounded lines and rounded once to the cent: the GST
    // on the whole basket; the QST at its rate on the lines at the general rate and of the children's clothing, at that of the books on
    // the books, and on the other paper articles at the rate of each period, prorated to the days of the year it covers.
    public GatineauSalesTax On(SalesTaxBasket basket, int year)
    {
        ArgumentNullException.ThrowIfNull(basket);
        if (!Covers(year))
            throw new DomainException($"The periods of the QST of the other paper articles do not cover every day of {year}.");

        var days = new DateOnly(year, 12, 31).DayOfYear;
        var paperRateDays = OtherPaperArticlesQst.Sum(period => period.Rate.Fraction * period.DaysIn(year));
        return new GatineauSalesTax(
            basket,
            GstRate.Of(basket.Total),
            Money.RoundedToCentHalfUp(
                (QstRate.Fraction * (basket.General.Amount + basket.ChildrensClothing.Amount))
                + (BooksQstRate.Fraction * basket.Books.Amount)
                + (basket.OtherPaperArticles.Amount * paperRateDays / days)));
    }

    // A record compares a list by reference: QuebecSalesTaxRates compares the elements of its lists, in their order, so that two
    // QuebecSalesTaxRates built from equal lists are equal.
    public bool Equals(QuebecSalesTaxRates? other) =>
        other is not null
        && Equals(GstRate, other.GstRate)
        && Equals(QstRate, other.QstRate)
        && Equals(BooksQstRate, other.BooksQstRate)
        && OtherPaperArticlesQst.SequenceEqual(other.OtherPaperArticlesQst);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(GstRate);
        hash.Add(QstRate);
        hash.Add(BooksQstRate);
        foreach (var item in OtherPaperArticlesQst)
            hash.Add(item);
        return hash.ToHashCode();
    }
}
