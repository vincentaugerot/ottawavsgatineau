using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Housing;

public sealed class HomePurchaseTests
{
    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var value = Valid();

        value.TransferTax.ShouldBe(ValidTransferTax);
        value.FirstHomeRefund.ShouldBe(ValidFirstHomeRefund);
        value.FederalHomeBuyersCredit.ShouldBe(ValidFederalHomeBuyersCredit);
        value.QuebecHomeBuyersCredit.ShouldBe(ValidQuebecHomeBuyersCredit);
        value.ShouldBe(Valid());
    }

    [Fact]
    public void Totals_the_duties_less_the_refund_and_the_credits_and_traces_only_what_it_has()
    {
        Valid().Total.ShouldBe(new Money(13_000m - 5_875m - 1_252.50m - 1_400m));
        Valid().Trace.Steps.Select(step => step.LineId).ShouldBe(
        [
            HomePurchase.TransferTaxLine, HomePurchase.FirstHomeRefundLine, HomePurchase.FederalHomeBuyersCreditLine, HomePurchase.QuebecHomeBuyersCreditLine,
            HomePurchase.TotalLine,
        ]);
        var notFirst = Create(ValidTransferTax, null, null, null);
        notFirst.Total.ShouldBe(ValidTransferTax);
        notFirst.Trace.Steps.Select(step => step.LineId).ShouldBe([HomePurchase.TransferTaxLine, HomePurchase.TotalLine]);
        Create(new Money(4_000m), new Money(4_000m), new Money(1_400m), null).Total.ShouldBe(new Money(-1_400m));
    }

    [Fact]
    public void Refuses_negative_or_missing_duties_and_a_negative_credit()
    {
        Should.Throw<DomainException>(() => Create(null!, null, null, null));
        Should.Throw<DomainException>(() => Create(new Money(-1m), null, null, null));
        Should.Throw<DomainException>(() => Create(ValidTransferTax, new Money(-1m), null, null));
        Should.Throw<DomainException>(() => Create(ValidTransferTax, null, null, new Money(-1m)));
    }

    // A valid HomePurchase, built anew at each call from the valid value of each field below.
    private static HomePurchase Valid() => Create(ValidTransferTax, ValidFirstHomeRefund, ValidFederalHomeBuyersCredit, ValidQuebecHomeBuyersCredit);

    private static HomePurchase Create(Money transferTax, Money? firstHomeRefund, Money? federalHomeBuyersCredit, Money? quebecHomeBuyersCredit) =>
        new(transferTax, firstHomeRefund, federalHomeBuyersCredit, quebecHomeBuyersCredit);

    private static Money ValidTransferTax => new(13_000m);
    private static Money? ValidFirstHomeRefund => new(5_875m);
    private static Money? ValidFederalHomeBuyersCredit => new(1_252.50m);
    private static Money? ValidQuebecHomeBuyersCredit => new(1_400m);
}
