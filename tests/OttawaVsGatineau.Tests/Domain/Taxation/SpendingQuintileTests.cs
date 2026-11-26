using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;
using static OttawaVsGatineau.Tests.Domain.Taxation.SalesTaxSamples;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class SpendingQuintileTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.LowerDecileMeanIncome.ShouldBe(ValidLowerDecileMeanIncome);
        value.UpperDecileMeanIncome.ShouldBe(ValidUpperDecileMeanIncome);
        value.Spending.ShouldBe(ValidSpending);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Spending()
    {
        Should.Throw<DomainException>(() => Create(ValidLowerDecileMeanIncome, ValidUpperDecileMeanIncome, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Spending()
    {
        Should.Throw<DomainException>(() => Create(ValidLowerDecileMeanIncome, ValidUpperDecileMeanIncome, [default!]));
    }

    [Fact]
    public void Its_mean_income_is_the_mean_of_its_two_deciles_and_it_gives_the_spending_it_publishes()
    {
        var quintile = Create(new Money(10000m), new Money(20001m), ValidSpending);

        quintile.MeanIncome.ShouldBe(15000.5m);
        quintile.SpendingOn(BasketCategory.Books).ShouldBe(new Money(40m));
        quintile.SpendingOn(BasketCategory.Pets).ShouldBeNull();
    }

    [Fact]
    public void Refuses_deciles_that_are_not_positive_or_out_of_order()
    {
        Should.Throw<DomainException>(() => Create(Money.Zero, ValidUpperDecileMeanIncome, ValidSpending));
        Should.Throw<DomainException>(() => Create(ValidLowerDecileMeanIncome, null!, ValidSpending));
        Should.Throw<DomainException>(() => Create(ValidUpperDecileMeanIncome, ValidLowerDecileMeanIncome, ValidSpending));
    }

    [Fact]
    public void Refuses_a_category_twice()
    {
        Should.Throw<DomainException>(() => Create(ValidLowerDecileMeanIncome, ValidUpperDecileMeanIncome, [Spent(BasketCategory.Pets, 1m), Spent(BasketCategory.Pets, 2m)]));
    }

    [Fact]
    public void Refuses_a_daughter_without_its_mother_or_daughters_above_their_mother()
    {
        Should.Throw<DomainException>(() => Create(ValidLowerDecileMeanIncome, ValidUpperDecileMeanIncome, [Spent(BasketCategory.Books, 40m)]));
        Should.Throw<DomainException>(() => Create(
            ValidLowerDecileMeanIncome,
            ValidUpperDecileMeanIncome,
            [Spent(BasketCategory.RecreationalVehicles, 100m), Spent(BasketCategory.RecreationalVehicleInsurance, 60m), Spent(BasketCategory.RecreationalVehicleRegistration, 41m)]));
    }

    // A valid SpendingQuintile, built anew at each call from the valid value of each field below.
    private static SpendingQuintile Valid() => Create(ValidLowerDecileMeanIncome, ValidUpperDecileMeanIncome, ValidSpending);

    private static SpendingQuintile Create(Money lowerDecileMeanIncome, Money upperDecileMeanIncome, IEnumerable<CategorySpending> spending) =>
        new(lowerDecileMeanIncome, upperDecileMeanIncome, spending);

    private static Money ValidLowerDecileMeanIncome => new(7500m);
    private static Money ValidUpperDecileMeanIncome => new(22500m);
    private static CategorySpending[] ValidSpending => [.. FirstQuintile.Select(spending => Spent(spending.Category, spending.Amount))];
}
