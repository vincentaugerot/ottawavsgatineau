using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Tests.Domain.Taxation;
using static OttawaVsGatineau.Tests.Features.Taxation.TaxationFiles;

namespace OttawaVsGatineau.Tests.Features.Taxation;

// The translation of the household basket and of its sales taxes (task 3.9) on the files of TaxationFiles, the sample of
// SalesTaxSamples: the parameters of the domain, every error at once with its file and its path, and the cited values read by what
// reads them.
public sealed class SalesTaxReferenceTests
{
    [Fact]
    public void Translates_the_four_files_into_the_parameters_of_the_domain()
    {
        var parameters = Translate();
        var sample = SalesTaxSamples.Parameters();

        (parameters.Year, parameters.Ontario, parameters.Quebec).ShouldBe((2026, sample.Ontario, sample.Quebec));
        (parameters.Spending.SurveyPriceIndex, parameters.Spending.IncomePriceIndex, parameters.Spending.BasketPriceIndex)
            .ShouldBe((sample.Spending.SurveyPriceIndex, sample.Spending.IncomePriceIndex, sample.Spending.BasketPriceIndex));
        parameters.Spending.MeanIncomesInSurveyDollars.ShouldBe(sample.Spending.MeanIncomesInSurveyDollars);
        foreach (var household in Enum.GetValues<BasketHousehold>())
        {
            parameters.InOttawa(new Money(33000m), household).ShouldBe(sample.InOttawa(new Money(33000m), household));
            parameters.InGatineau(new Money(0m), household).ShouldBe(sample.InGatineau(new Money(0m), household));
        }
    }

    [Fact]
    public void A_bound_without_its_day_is_the_first_or_the_last_day_of_its_month()
    {
        var periods = Translate().Quebec.OtherPaperArticlesQst;

        (periods[0].From, periods[0].Until).ShouldBe((new DateOnly(2026, 1, 1), new DateOnly(2026, 7, 14)));
        (periods[1].From, periods[1].Until).ShouldBe((new DateOnly(2026, 7, 15), new DateOnly(2026, 12, 31)));
    }

    [Fact]
    public void Classes_the_values_of_the_basket_by_their_quintile_or_their_type_of_household_and_gives_those_of_each_side()
    {
        var basket = new List<BasketValue>();
        var ottawa = new List<ReferenceValue>();
        var gatineau = new List<ReferenceValue>();
        var read = new List<ReferenceValue>();

        Translate(basketRead: basket, ottawaRead: ottawa, gatineauRead: gatineau, read: read);

        var (spending, federal, _, _) = Documents();
        foreach (var quintile in Enumerable.Range(1, 5))
            basket.Count(value => value.Quintile == quintile).ShouldBe(SalesTaxSamples.FirstQuintile.Length + 2, $"quintile {quintile}");
        basket.Where(value => value.Household is not null).Select(value => (value.Household, value.Category, value.Value)).ShouldBe(
        [
            (BasketHousehold.CoupleWithChildren, BasketCategory.ChildrensClothing, spending.Value("$.householdTypes.coupleWithChildren.childrensClothing")),
            (BasketHousehold.CoupleWithChildren, BasketCategory.Toys, spending.Value("$.householdTypes.coupleWithChildren.toys")),
            (BasketHousehold.LoneParent, BasketCategory.ChildrensClothing, spending.Value("$.householdTypes.loneParent.childrensClothing")),
        ], ignoreOrder: true);
        basket.Where(value => value.Quintile is null && value.Household is null).Select(value => value.Value).ShouldBe(
        [
            spending.Value("$.consumerPriceIndex[0].index"), spending.Value("$.consumerPriceIndex[1].index"), spending.Value("$.consumerPriceIndex[2].index"),
            spending.Value("$.storeFood.total"), spending.Value("$.storeFood.candies"), federal.Value("$.taxableStoreFood.candies"),
        ], ignoreOrder: true);
        ottawa.Select(value => value.Path).ShouldBe([SalesTaxReference.HstRate, SalesTaxReference.BooksRebate, SalesTaxReference.ChildrensClothingRebate], ignoreOrder: true);
        gatineau.Select(value => value.Path).ShouldBe(
        [
            SalesTaxReference.GstRate, SalesTaxReference.QstRate, SalesTaxReference.BooksQstRate,
            "$.basketRates.otherPaperArticles.periods[0].effectiveUntil.month", "$.basketRates.otherPaperArticles.periods[0].effectiveUntil.day",
            "$.basketRates.otherPaperArticles.periods[0].rate",
            "$.basketRates.otherPaperArticles.periods[1].effectiveFrom.month", "$.basketRates.otherPaperArticles.periods[1].effectiveFrom.day",
            "$.basketRates.otherPaperArticles.periods[1].rate",
        ], ignoreOrder: true);
        read.Count.ShouldBe(HouseholdSpendingValues.Count + FederalSalesTaxValues.Count + OntarioSalesTaxValues.Count + QuebecSalesTaxValues.Count);
    }

    [Fact]
    public void Gathers_the_errors_of_every_file_at_once_with_their_file_and_their_path()
    {
        var exception = Should.Throw<ReferenceDataException>(() => Translate(
            spending: HouseholdSpending(without: "quintiles[2].books"),
            ontario: OntarioSalesTax(changed: ("pointOfSaleRebates.books", 0.2m)),
            quebec: QuebecSalesTax(without: "qstRate")));

        exception.Errors.ShouldBe(
        [
            $"{QuebecSalesTaxFile}: $.qstRate: value missing.",
            $"{OntarioSalesTaxFile}: $.pointOfSaleRebates: A point-of-sale rebate of Ontario is more than the HST, 0.13.",
        ], ignoreOrder: true);
    }

    [Fact]
    public void Fails_on_a_rule_of_the_basket_at_the_path_of_its_group()
    {
        Should.Throw<ReferenceDataException>(() => Translate(spending: HouseholdSpending(changed: ("quintiles[2].books", 1000m))))
            .Errors.Single().ShouldStartWith($"{HouseholdSpendingFile}: $.quintiles[2]: The spending of a quintile on the daughters of ReadingMaterials");
        Should.Throw<ReferenceDataException>(() => Translate(spending: HouseholdSpending(changed: ("quintiles[0].unknownCategory", 1m))))
            .Errors.Single().ShouldBe($"{HouseholdSpendingFile}: $.quintiles[0].unknownCategory: 'unknownCategory' is not a category of the basket (docs/methods/panier.md, section 6).");
        Should.Throw<ReferenceDataException>(() => Translate(spending: HouseholdSpending(without: "storeFood.candies")))
            .Errors.ShouldBe([$"{HouseholdSpendingFile}: $.storeFood.candies: value missing."]);
    }

    [Fact]
    public void Fails_on_price_indexes_that_are_not_consecutive_or_whose_last_is_not_the_year_before_the_file()
    {
        Should.Throw<ReferenceDataException>(() => Translate(spending: HouseholdSpending(changed: ("consumerPriceIndex[1].year", 2022m))))
            .Errors.Single().ShouldBe($"{HouseholdSpendingFile}: $.consumerPriceIndex: the price indexes are not those of consecutive years, in their order.");
        var shifted = new Dictionary<string, decimal>(HouseholdSpendingValues, StringComparer.Ordinal)
        {
            ["consumerPriceIndex[0].year"] = 2024m,
            ["consumerPriceIndex[1].year"] = 2025m,
            ["consumerPriceIndex[2].year"] = 2026m,
        };
        Should.Throw<ReferenceDataException>(() => Translate(spending: File(SalesTaxReference.SpendingSubject, shifted)))
            .Errors.Single().ShouldBe($"{HouseholdSpendingFile}: $.consumerPriceIndex: the last price index is that of 2026, not of 2025, the year before the file.");
        Should.Throw<ReferenceDataException>(() => Translate(spending: HouseholdSpending(changed: ("consumerPriceIndex[0].year", 2023.5m))))
            .Errors.Single().ShouldStartWith($"{HouseholdSpendingFile}: $.consumerPriceIndex[0]: $.consumerPriceIndex[0].year is 2023.5, not a whole number.");
    }

    [Fact]
    public void Fails_on_another_count_of_deciles()
    {
        Should.Throw<ReferenceDataException>(() => Translate(spending: HouseholdSpending(changed: ("incomeDeciles[10].meanIncome", 200000m))))
            .Errors.ShouldContain($"{HouseholdSpendingFile}: $.incomeDeciles: the list holds 11 deciles, not 10.");
    }

    [Fact]
    public void Fails_on_a_bound_outside_the_calendar_and_on_periods_that_do_not_follow_each_other()
    {
        Should.Throw<ReferenceDataException>(() => Translate(quebec: QuebecSalesTax(changed: ("basketRates.otherPaperArticles.periods[0].effectiveUntil.day", 32m))))
            .Errors.Single().ShouldBe($"{QuebecSalesTaxFile}: $.basketRates.otherPaperArticles.periods[0].effectiveUntil: the day 32 is not a day of 2026-07.");
        Should.Throw<ReferenceDataException>(() => Translate(quebec: QuebecSalesTax(changed: ("basketRates.otherPaperArticles.periods[1].effectiveFrom.month", 13m))))
            .Errors.Single().ShouldBe($"{QuebecSalesTaxFile}: $.basketRates.otherPaperArticles.periods[1].effectiveFrom: 2026-13 is not a month of the calendar.");
        Should.Throw<ReferenceDataException>(() => Translate(quebec: QuebecSalesTax(changed: ("basketRates.otherPaperArticles.periods[1].effectiveFrom.day", 16m))))
            .Errors.Single().ShouldStartWith($"{QuebecSalesTaxFile}: $.basketRates.otherPaperArticles.periods: The period 1 of the QST of the other paper articles starts on 2026-07-16");
    }

    [Fact]
    public void Refuses_a_file_of_another_subject_or_year()
    {
        var (spending, federal, ontario, quebec) = Documents();

        Should.Throw<ArgumentException>(() => SalesTaxReference.Parameters(federal, federal, ontario, quebec));
        Should.Throw<ArgumentException>(() => SalesTaxReference.Parameters(spending, federal, quebec, quebec));
    }

    [Theory]
    [InlineData(BasketCategory.StoreFood, "storeFood")]
    [InlineData(BasketCategory.ChildrensClothing, "childrensClothing")]
    [InlineData(BasketCategory.TobaccoAlcoholCannabis, "tobaccoAlcoholCannabis")]
    public void The_key_of_a_category_is_its_name_in_camel_case(BasketCategory category, string key)
    {
        SalesTaxReference.KeyOf(category).ShouldBe(key);
        SalesTaxReference.CategoryOf(key).ShouldBe(category);
    }

    [Fact]
    public void Every_category_of_the_basket_is_a_key_of_the_real_household_spending_file()
    {
        var document = ReferenceCatalog.LoadEmbedded().Document(2026, Jurisdiction.Federal, SalesTaxReference.SpendingSubject);

        foreach (var category in Enum.GetValues<BasketCategory>())
        {
            Enumerable.Range(0, 5).Select(quintile => document.FindValue($"$.quintiles[{quintile}].{SalesTaxReference.KeyOf(category)}"))
                .ShouldContain(value => value != null, category.ToString());
        }

        SalesTaxReference.CategoryOf("total").ShouldBeNull();
    }

    private static SalesTaxParameters Translate(
        string? spending = null,
        string? ontario = null,
        string? quebec = null,
        ICollection<BasketValue>? basketRead = null,
        ICollection<ReferenceValue>? ottawaRead = null,
        ICollection<ReferenceValue>? gatineauRead = null,
        ICollection<ReferenceValue>? read = null)
    {
        var documents = Documents(spending, ontario, quebec);
        return SalesTaxReference.Parameters(documents.Spending, documents.Federal, documents.Ontario, documents.Quebec, basketRead, ottawaRead, gatineauRead, read);
    }

    private static (ReferenceDocument Spending, ReferenceDocument Federal, ReferenceDocument Ontario, ReferenceDocument Quebec) Documents(
        string? spending = null, string? ontario = null, string? quebec = null)
    {
        var catalog = Catalog(
            (HouseholdSpendingFile, spending ?? HouseholdSpending()),
            (FederalSalesTaxFile, FederalSalesTax()),
            (OntarioSalesTaxFile, ontario ?? OntarioSalesTax()),
            (QuebecSalesTaxFile, quebec ?? QuebecSalesTax()));
        return (
            catalog.Document(2026, Jurisdiction.Federal, SalesTaxReference.SpendingSubject),
            catalog.Document(2026, Jurisdiction.Federal, SalesTaxReference.Subject),
            catalog.Document(2026, Jurisdiction.Ontario, SalesTaxReference.Subject),
            catalog.Document(2026, Jurisdiction.Quebec, SalesTaxReference.Subject));
    }
}
