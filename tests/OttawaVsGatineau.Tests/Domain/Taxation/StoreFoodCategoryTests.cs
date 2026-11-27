using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class StoreFoodCategoryTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Spending.ShouldBe(ValidSpending);
        value.TaxablePart.ShouldBe(ValidTaxablePart);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Its_taxable_spending_is_its_spending_at_its_taxable_part_never_rounded()
    {
        Create(new Money(133.33m), new Rate(0.5m)).Taxable.ShouldBe(66.665m);
    }

    [Fact]
    public void Refuses_a_missing_or_negative_spending_and_a_missing_part()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidTaxablePart));
        Should.Throw<DomainException>(() => Create(new Money(-1m), ValidTaxablePart));
        Should.Throw<DomainException>(() => Create(ValidSpending, null!));
    }

    // A valid StoreFoodCategory, built anew at each call from the valid value of each field below.
    private static StoreFoodCategory Valid() => Create(ValidSpending, ValidTaxablePart);

    private static StoreFoodCategory Create(Money spending, Rate taxablePart) =>
        new(spending, taxablePart);

    private static Money ValidSpending => new(160m);
    private static Rate ValidTaxablePart => new(1m);
}
