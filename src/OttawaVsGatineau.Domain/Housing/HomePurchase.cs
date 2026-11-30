using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// What the purchase of a house costs once on one side (data/reference-cases/README.md, lines purchase.*; decision 2 of the maintainer of
// 2026-11-30, task 5.17): the duties paid on the transfer, then, for a first home only, the refund of Ontario or the refundable credit of
// Quebec for the access to property, the federal home buyers' credit and, in Gatineau, the Quebec one. Its total is the duties less the
// refund and the credits, negative when they give back more than the duties. A section apart, which never changes what is left in a year.
public sealed record HomePurchase
{
    public const string TransferTaxLine = "purchase.transfer-tax";
    public const string FirstHomeRefundLine = "purchase.first-home-refund";
    public const string FederalHomeBuyersCreditLine = "purchase.federal-home-buyers-credit";
    public const string QuebecHomeBuyersCreditLine = "purchase.quebec-home-buyers-credit";
    public const string TotalLine = "purchase.total";

    public HomePurchase(Money transferTax, Money? firstHomeRefund, Money? federalHomeBuyersCredit, Money? quebecHomeBuyersCredit)
    {
        if (transferTax is null || transferTax < Money.Zero)
            throw new DomainException($"The duties paid on the transfer of a house, {transferTax}, are missing or negative.");
        foreach (var (amount, what) in new[] { (firstHomeRefund, "refund of a first home"), (federalHomeBuyersCredit, "federal home buyers' credit"), (quebecHomeBuyersCredit, "Quebec home buyers' credit") })
        {
            if (amount is not null && amount < Money.Zero)
                throw new DomainException($"The {what}, {amount}, is negative.");
        }

        TransferTax = transferTax;
        FirstHomeRefund = firstHomeRefund;
        FederalHomeBuyersCredit = federalHomeBuyersCredit;
        QuebecHomeBuyersCredit = quebecHomeBuyersCredit;
    }

    public Money TransferTax { get; }
    public Money? FirstHomeRefund { get; }
    public Money? FederalHomeBuyersCredit { get; }
    public Money? QuebecHomeBuyersCredit { get; }

    // The duties less the refund and the credits of a first home.
    public Money Total => TransferTax - (FirstHomeRefund ?? Money.Zero) - (FederalHomeBuyersCredit ?? Money.Zero) - (QuebecHomeBuyersCredit ?? Money.Zero);

    public ComputationTrace Trace => new(
    [
        new ComputationStep(TransferTaxLine, "Droits payés à l'achat de la maison : les droits de cession immobilière de l'Ontario, les droits de mutation de Gatineau", null, null, TransferTax),
        .. FirstHomeRefund is { } refund
            ? [new ComputationStep(FirstHomeRefundLine, "Remboursement des droits de cession de l'Ontario, ou crédit d'impôt remboursable du Québec pour l'accès à la propriété, d'un premier logement", null, null, refund)]
            : Array.Empty<ComputationStep>(),
        .. FederalHomeBuyersCredit is { } federal
            ? [new ComputationStep(FederalHomeBuyersCreditLine, "Crédit d'impôt fédéral pour l'achat d'une première habitation, net de l'abattement du Québec à Gatineau", null, null, federal)]
            : Array.Empty<ComputationStep>(),
        .. QuebecHomeBuyersCredit is { } quebec
            ? [new ComputationStep(QuebecHomeBuyersCreditLine, "Crédit d'impôt du Québec pour l'achat d'une première habitation", null, null, quebec)]
            : Array.Empty<ComputationStep>(),
        new ComputationStep(TotalLine, "Ce que l'achat coûte une seule fois : les droits, moins le remboursement et les crédits d'un premier logement", null, null, Total),
    ]);
}
