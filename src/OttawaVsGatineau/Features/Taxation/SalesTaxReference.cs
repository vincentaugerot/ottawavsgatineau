using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Features.Taxation;

// The translation of the household basket and of its sales taxes (task 3.9; format in data/README.md, tasks 3.7 and 3.8) into the
// parameters of the sales taxes of the domain, in the same form as PayrollReference: data/<year>/federal/household-spending.json, the
// basket of the Survey of Household Spending, and the three sales-tax.json, the rates of each side and the rules of the basket. Every
// error of every file at once in a ReferenceDataException, each naming the file and the path at fault, a rule between values at the path
// of their group. The list $.consumerPriceIndex holds the price index of consecutive years: the first is the year of the survey, the
// second the year of the dollars of $.incomeDeciles, and the last the year of the basket, the year before the file (decision 7 of
// docs/methods/panier.md). A bound of a period of effect without its day is the first day of its first month or the last day of its last
// month. Each cited value read is added to its list: those of the basket with what they belong to, a quintile or a type of household,
// those of Ottawa and those of Gatineau. The bounds of a period of the QST without their day, which only say its year, are read but give
// no confidence: the line cites the bounds that name their day, those of the change of rate (task 3.8); nor do the years of the price
// indexes, which only name the year of each index.
public static partial class SalesTaxReference
{
    public const string SpendingSubject = "household-spending";
    public const string Subject = "sales-tax";

    public const string ConsumerPriceIndex = "$.consumerPriceIndex";
    public const string IncomeDeciles = "$.incomeDeciles";
    public const string Quintiles = "$.quintiles";
    public const string HouseholdTypes = "$.householdTypes";
    public const string CoupleWithChildren = "$.householdTypes.coupleWithChildren";
    public const string LoneParent = "$.householdTypes.loneParent";
    public const string StoreFood = "$.storeFood";
    public const string StoreFoodTotal = "$.storeFood.total";

    public const string GstRate = "$.gstRate";
    public const string TaxableStoreFood = "$.taxableStoreFood";
    public const string HstRate = "$.hstRate";
    public const string PointOfSaleRebates = "$.pointOfSaleRebates";
    public const string BooksRebate = "$.pointOfSaleRebates.books";
    public const string ChildrensClothingRebate = "$.pointOfSaleRebates.childrensClothing";
    public const string QstRate = "$.qstRate";
    public const string BasketRates = "$.basketRates";
    public const string BooksQstRate = "$.basketRates.books";
    public const string OtherPaperArticlesPeriods = "$.basketRates.otherPaperArticles.periods";

    // The deciles of the Canadian Income Survey, two per quintile.
    public const int DecileCount = 10;

    // The key of a category of the basket in household-spending.json, its name in camel case, such as childrensClothing.
    public static string KeyOf(BasketCategory category)
    {
        var name = category.ToString();
        return char.ToLowerInvariant(name[0]) + name[1..];
    }

    // The category of the basket of that key, null for any other.
    public static BasketCategory? CategoryOf(string key) =>
        Enum.GetValues<BasketCategory>().Cast<BasketCategory?>().FirstOrDefault(category => KeyOf(category!.Value) == key);

    // The parameters of the sales taxes of the year of the four files, each read on its own so that the errors of all of them come at
    // once, with the cited values they read, by what reads them.
    public static SalesTaxParameters Parameters(
        ReferenceDocument spending,
        ReferenceDocument federal,
        ReferenceDocument ontario,
        ReferenceDocument quebec,
        ICollection<BasketValue>? basketRead = null,
        ICollection<ReferenceValue>? ottawaRead = null,
        ICollection<ReferenceValue>? gatineauRead = null,
        ICollection<ReferenceValue>? read = null)
    {
        Check(spending, Jurisdiction.Federal, SpendingSubject, spending.Year);
        Check(federal, Jurisdiction.Federal, Subject, spending.Year);
        Check(ontario, Jurisdiction.Ontario, Subject, spending.Year);
        Check(quebec, Jurisdiction.Quebec, Subject, spending.Year);

        var spendingRead = new List<ReferenceValue>();
        var federalRead = new List<ReferenceValue>();
        var ontarioRead = new List<ReferenceValue>();
        var quebecRead = new List<ReferenceValue>();
        var spendingReader = new ReferenceReader(spending, spendingRead);
        var federalReader = new ReferenceReader(federal, federalRead);
        var ontarioReader = new ReferenceReader(ontario, ontarioRead);
        var quebecReader = new ReferenceReader(quebec, quebecRead);

        var household = ReadSpending(spendingReader, spending, federalReader, federal);
        var gst = federalReader.Rate(GstRate);
        var hst = ontarioReader.Rate(HstRate);
        var booksRebate = ontarioReader.Rate(BooksRebate);
        var childrensClothingRebate = ontarioReader.Rate(ChildrensClothingRebate);
        var ontarioRates = ontarioReader.Build(PointOfSaleRebates, () => new OntarioSalesTaxRates(hst!, booksRebate!, childrensClothingRebate!));
        var qst = quebecReader.Rate(QstRate);
        var booksQst = quebecReader.Rate(BooksQstRate);
        var periods = Enumerable.Range(0, quebecReader.Count(OtherPaperArticlesPeriods))
            .Select(index => ReadPeriod(quebecReader, quebec, $"{OtherPaperArticlesPeriods}[{index}]"))
            .ToArray();
        var quebecRates = quebecReader.Build(OtherPaperArticlesPeriods, () => new QuebecSalesTaxRates(gst!, qst!, booksQst!, periods.Select(period => period!)));

        var others = new[] { federalReader, ontarioReader, quebecReader }.SelectMany(reader => reader.Errors).ToArray();
        if (others.Length > 0)
            throw new ReferenceDataException([.. spendingReader.Errors, .. others]);

        var parameters = spendingReader.Build("$", () => new SalesTaxParameters(spending.Year, household!, ontarioRates!, quebecRates!));
        var result = spendingReader.Result(parameters);

        foreach (var value in spendingRead.Where(value => !IsYearOfPriceIndex(value)))
            basketRead?.Add(BasketValueOf(value));
        foreach (var value in federalRead.Where(value => value.Path.StartsWith(TaxableStoreFood + ".", StringComparison.Ordinal)))
            basketRead?.Add(new BasketValue(null, null, null, value.Value));
        foreach (var value in ontarioRead)
            ottawaRead?.Add(value);
        foreach (var value in federalRead.Where(value => value.Path == GstRate).Concat(quebecRead.Where(value => GivesConfidence(quebec, value))))
            gatineauRead?.Add(value);
        foreach (var value in spendingRead.Concat(federalRead).Concat(ontarioRead).Concat(quebecRead))
            read?.Add(value);
        return result;
    }

    private static HouseholdSpending? ReadSpending(ReferenceReader reader, ReferenceDocument document, ReferenceReader federalReader, ReferenceDocument federal)
    {
        var indexes = Enumerable.Range(0, reader.Count(ConsumerPriceIndex))
            .Select(index =>
            {
                var group = $"{ConsumerPriceIndex}[{index}]";
                var year = reader.Number($"{group}.year");
                var value = reader.Number($"{group}.index");
                return reader.Build(group, () => new PriceIndex(WholeNumber(year!.Value, $"{group}.year"), value!.Value));
            })
            .ToArray();
        var priceIndexes = reader.Build(ConsumerPriceIndex, () => PriceIndexes(indexes.Select(index => index!).ToArray(), document.Year));

        var deciles = Enumerable.Range(0, reader.Count(IncomeDeciles))
            .Select(index => reader.Money($"{IncomeDeciles}[{index}].meanIncome"))
            .ToArray();
        reader.Build(IncomeDeciles, () => deciles.Length == DecileCount
            ? deciles
            : throw new Domain.DomainException($"the list holds {deciles.Length} deciles, not {DecileCount}."));

        var quintiles = Enumerable.Range(0, reader.Count(Quintiles))
            .Select(index =>
            {
                var group = $"{Quintiles}[{index}]";
                var spending = ReadCategories(reader, document, group);
                var lower = 2 * index < deciles.Length ? deciles[2 * index] : null;
                var upper = (2 * index) + 1 < deciles.Length ? deciles[(2 * index) + 1] : null;
                return reader.Build(group, () => new SpendingQuintile(lower!, upper!, spending.Select(category => category!)));
            })
            .ToArray();

        var coupleWithChildren = ReadCategories(reader, document, CoupleWithChildren);
        var loneParent = ReadCategories(reader, document, LoneParent);

        var total = reader.Money(StoreFoodTotal);
        var taxableKeys = KeysOf(document, StoreFood).Where(key => key != "total")
            .Union(KeysOf(federal, TaxableStoreFood), StringComparer.Ordinal)
            .ToArray();
        var taxable = taxableKeys
            .Select(key =>
            {
                var spending = reader.Money($"{StoreFood}.{key}");
                var part = federalReader.Rate($"{TaxableStoreFood}.{key}");
                return reader.Build($"{StoreFood}.{key}", () => new StoreFoodCategory(spending!, part!));
            })
            .ToArray();
        var storeFood = reader.Build(StoreFood, () => new Domain.Taxation.StoreFood(total!, taxable.Select(category => category!)));

        return reader.Build("$", () => new HouseholdSpending(
            priceIndexes!.Survey,
            priceIndexes.Income,
            priceIndexes.Basket,
            quintiles.Select(quintile => quintile!),
            coupleWithChildren.Select(category => category!),
            loneParent.Select(category => category!),
            storeFood!));
    }

    // The spending on each category of that group, in the order of the file, a key that names no category refused; a suppressed cell is
    // absent from the file and from the list.
    private static CategorySpending?[] ReadCategories(ReferenceReader reader, ReferenceDocument document, string group) =>
    [
        .. KeysOf(document, group).Select(key =>
        {
            var path = $"{group}.{key}";
            var amount = reader.Money(path);
            return reader.Build(path, () => CategoryOf(key) is { } category
                ? new CategorySpending(category, amount!)
                : throw new Domain.DomainException($"'{key}' is not a category of the basket (docs/methods/panier.md, section 6)."));
        }),
    ];

    // The price indexes of the survey, of the dollars of the deciles and of the basket, from consecutive years whose last is the year
    // before the file.
    private static PriceIndexesOfBasket PriceIndexes(PriceIndex[] indexes, int year)
    {
        if (indexes.Length < 2)
            throw new Domain.DomainException($"the list holds {indexes.Length} price indexes, not those of the survey, of the dollars of the deciles and of the basket.");
        if (indexes.Zip(indexes.Skip(1)).Any(pair => pair.Second.Year != pair.First.Year + 1))
            throw new Domain.DomainException("the price indexes are not those of consecutive years, in their order.");
        if (indexes[^1].Year != year - 1)
            throw new Domain.DomainException($"the last price index is that of {indexes[^1].Year}, not of {year - 1}, the year before the file.");

        return new PriceIndexesOfBasket(indexes[0], indexes[1], indexes[^1]);
    }

    // A period of effect of a rate whose bounds may name their day, the first or the last day of their month without it.
    private static SalesTaxPeriod? ReadPeriod(ReferenceReader reader, ReferenceDocument document, string group)
    {
        var from = ReadBound(reader, document, $"{group}.effectiveFrom", first: true);
        var until = ReadBound(reader, document, $"{group}.effectiveUntil", first: false);
        var rate = reader.Rate($"{group}.rate");
        return reader.Build(group, () => new SalesTaxPeriod(from!.Value, until!.Value, rate!));
    }

    private static DateOnly? ReadBound(ReferenceReader reader, ReferenceDocument document, string bound, bool first)
    {
        var year = reader.Number($"{bound}.year");
        var month = reader.Number($"{bound}.month");
        var day = document.FindValue($"{bound}.day") is null ? null : reader.Number($"{bound}.day");
        var date = reader.Build(bound, () =>
        {
            var (y, m) = (WholeNumber(year!.Value, $"{bound}.year"), WholeNumber(month!.Value, $"{bound}.month"));
            if (y is < 1 or > 9999 || m is < 1 or > 12)
                throw new Domain.DomainException($"{y}-{m} is not a month of the calendar.");
            var d = day is { } named ? WholeNumber(named, $"{bound}.day") : first ? 1 : DateTime.DaysInMonth(y, m);
            return d >= 1 && d <= DateTime.DaysInMonth(y, m)
                ? new BoundOfPeriod(new DateOnly(y, m, d))
                : throw new Domain.DomainException($"the day {d} is not a day of {y}-{m:00}.");
        });
        return date?.Date;
    }

    // What a cited value of household-spending.json belongs to: a quintile for its spending and the deciles of its income, a type of
    // household for the spending of that type on a category of the children, every basket otherwise.
    private static BasketValue BasketValueOf(ReferenceValue value)
    {
        if (QuintilePath().Match(value.Path) is { Success: true } quintile)
            return new BasketValue(int.Parse(quintile.Groups["index"].Value, System.Globalization.CultureInfo.InvariantCulture) + 1, null, null, value.Value);
        if (DecilePath().Match(value.Path) is { Success: true } decile)
            return new BasketValue((int.Parse(decile.Groups["index"].Value, System.Globalization.CultureInfo.InvariantCulture) / 2) + 1, null, null, value.Value);
        if (HouseholdTypePath().Match(value.Path) is { Success: true } type)
        {
            var household = type.Groups["type"].Value == "coupleWithChildren" ? BasketHousehold.CoupleWithChildren : BasketHousehold.LoneParent;
            return new BasketValue(null, household, CategoryOf(type.Groups["key"].Value), value.Value);
        }

        return new BasketValue(null, null, null, value.Value);
    }

    // Whether a value of the Quebec file gives the confidence of the line: every one but the year of a bound of a period, and its month
    // when the bound does not name its day.
    private static bool GivesConfidence(ReferenceDocument document, ReferenceValue value) =>
        BoundPath().Match(value.Path) is not { Success: true } bound
        || bound.Groups["part"].Value == "day"
        || (bound.Groups["part"].Value == "month" && document.FindValue($"{bound.Groups["bound"].Value}.day") is not null);

    // Whether the value is the year of a price index, which only names the year of its index and gives no confidence (task 3.8).
    private static bool IsYearOfPriceIndex(ReferenceValue value) =>
        value.Path.StartsWith(ConsumerPriceIndex + "[", StringComparison.Ordinal) && value.Path.EndsWith(".year", StringComparison.Ordinal);

    // The keys of the values directly in that group, in the order of the file.
    private static IEnumerable<string> KeysOf(ReferenceDocument document, string group) =>
        document.Values
            .Where(value => value.Path.StartsWith(group + ".", StringComparison.Ordinal) && !value.Path[(group.Length + 1)..].Contains('.'))
            .Select(value => value.Path[(group.Length + 1)..])
            .Distinct(StringComparer.Ordinal);

    private static void Check(ReferenceDocument document, Jurisdiction jurisdiction, string subject, int year)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (document.Jurisdiction != jurisdiction || document.Subject != subject)
            throw new ArgumentException($"{document.File} is not the file data/<year>/{jurisdiction.ToString().ToLowerInvariant()}/{subject}.json.", nameof(document));
        if (document.Year != year)
            throw new ArgumentException($"{document.File} is not of the year {year}.", nameof(document));
    }

    // A count that the file writes as a number, such as a year or a day, refused unless it is whole.
    private static int WholeNumber(decimal value, string path) =>
        value == decimal.Truncate(value) && value is >= int.MinValue and <= int.MaxValue
            ? (int)value
            : throw new Domain.DomainException($"{path} is {value}, not a whole number.");

    [GeneratedRegex(@"^\$\.quintiles\[(?<index>\d+)\]\.", RegexOptions.CultureInvariant)]
    private static partial Regex QuintilePath();

    [GeneratedRegex(@"^\$\.incomeDeciles\[(?<index>\d+)\]\.", RegexOptions.CultureInvariant)]
    private static partial Regex DecilePath();

    [GeneratedRegex(@"^\$\.householdTypes\.(?<type>coupleWithChildren|loneParent)\.(?<key>[A-Za-z]+)$", RegexOptions.CultureInvariant)]
    private static partial Regex HouseholdTypePath();

    [GeneratedRegex(@"^(?<bound>\$\.basketRates\.[A-Za-z]+\.periods\[\d+\]\.effective(?:From|Until))\.(?<part>year|month|day)$", RegexOptions.CultureInvariant)]
    private static partial Regex BoundPath();

    // The price indexes that the basket reads.
    private sealed record PriceIndexesOfBasket(PriceIndex Survey, PriceIndex Income, PriceIndex Basket);

    private sealed record BoundOfPeriod(DateOnly Date);
}

// A cited value of the household basket as the contract of Taxation gives it: the quintile it belongs to (1 to 5), its spending or the
// mean income of one of its deciles, or the type of household and the category of the children of its spending, or neither for a value
// that every basket reads, and its cited value.
public sealed record BasketValue(int? Quintile, BasketHousehold? Household, BasketCategory? Category, CitedValue Value);
