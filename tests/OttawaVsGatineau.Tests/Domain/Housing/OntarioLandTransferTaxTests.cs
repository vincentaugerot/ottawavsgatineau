using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class OntarioLandTransferTaxTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.Brackets.ShouldBe(ValidBrackets);
        value.FirstTimeBuyerRefundMaximum.ShouldBe(ValidFirstTimeBuyerRefundMaximum);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Refuses_a_missing_Brackets()
    {
        Should.Throw<DomainException>(() => Create(null!, ValidFirstTimeBuyerRefundMaximum));
    }

    [Fact]
    public void Refuses_a_missing_value_in_Brackets()
    {
        Should.Throw<DomainException>(() => Create([default!], ValidFirstTimeBuyerRefundMaximum));
    }

    [Fact]
    public void Taxes_a_price_on_its_brackets_and_refunds_a_first_buyer_at_most_its_maximum()
    {
        Valid().TaxOn(new Money(500_000m)).ShouldBe(new Money(9_000m));
        Valid().FirstTimeBuyerRefundOf(new Money(9_000m)).ShouldBe(new Money(2_000m));
        Valid().FirstTimeBuyerRefundOf(new Money(1_500m)).ShouldBe(new Money(1_500m));
        new OntarioLandTransferTax(
            [
                new TransferTaxBracket(new Money(55_000m), new Rate(0.005m)), new TransferTaxBracket(new Money(250_000m), new Rate(0.01m)),
                new TransferTaxBracket(new Money(400_000m), new Rate(0.015m)), new TransferTaxBracket(new Money(2_000_000m), new Rate(0.02m)),
                new TransferTaxBracket(null, new Rate(0.025m)),
            ],
            new Money(4_000m)).TaxOn(new Money(400_000m)).ShouldBe(new Money(4_475m));
    }

    [Fact]
    public void Refuses_brackets_out_of_their_order_and_a_negative_refund()
    {
        Should.Throw<DomainException>(() => Create([], ValidFirstTimeBuyerRefundMaximum));
        Should.Throw<DomainException>(() => Create(ValidBrackets, new Money(-1m)));
    }

    // A valid OntarioLandTransferTax, built anew at each call from the valid value of each field below.
    private static OntarioLandTransferTax Valid() => Create(ValidBrackets, ValidFirstTimeBuyerRefundMaximum);

    private static OntarioLandTransferTax Create(IEnumerable<TransferTaxBracket> brackets, Money firstTimeBuyerRefundMaximum) =>
        new(brackets, firstTimeBuyerRefundMaximum);

    private static TransferTaxBracket[] ValidBrackets => [.. HomeSamples.LandTransferTax().Brackets];
    private static Money ValidFirstTimeBuyerRefundMaximum => new(2_000m);
}
