using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

public sealed class StoreFoodTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Total.ShouldBe(ValidTotal);
        value.Taxable.ShouldBe(ValidTaxable);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Taxable()
    {
        Should.Throw<DomainException>(() => Create(ValidTotal, null!));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Taxable()
    {
        Should.Throw<DomainException>(() => Create(ValidTotal, [default!]));
    }

    [Fact]
    public void Its_taxable_share_is_the_taxable_spending_over_the_total_never_rounded()
    {
        Valid().TaxableShare.ShouldBe(0.1m);
        Create(new Money(8579m), [new StoreFoodCategory(new Money(531m), new Rate(1m))]).TaxableShare.ShouldBe(531m / 8579m);
    }

    [Fact]
    public void Refuses_a_total_that_is_not_positive_or_below_its_taxable_spending()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidTaxable));
        Should.Throw<DomainException>(() => Create(Money.Zero, []));
        Should.Throw<DomainException>(() => Create(new Money(99m), ValidTaxable));
    }

    // A valid StoreFood, built anew at each call from the valid value of each field below.
    private static StoreFood Valid() => Create(ValidTotal, ValidTaxable);

    private static StoreFood Create(Money total, IEnumerable<StoreFoodCategory> taxable) =>
        new(total, taxable);

    private static Money ValidTotal => new(1000m);
    private static StoreFoodCategory[] ValidTaxable => [new(new Money(200m), new Rate(0.5m))];
}
