using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Ontario sales tax credit of a household for a payment period (data/reference-cases/README.md, lines benefits.ontario-sales-tax.*):
// the amount of its persons, the reduction on its adjusted family net income, and the credit, never negative. A computation of the CRA
// for Ontario, without a form of the taxpayer.
public sealed record OntarioSalesTaxCreditAmount
{
    public const string BaseAmountLine = "benefits.ontario-sales-tax.base-amount";
    public const string ReductionLine = "benefits.ontario-sales-tax.reduction";
    public const string CreditLine = "benefits.ontario-sales-tax.credit";

    public OntarioSalesTaxCreditAmount(Money baseAmount, Money reduction)
    {
        if (baseAmount is null || baseAmount <= Money.Zero)
            throw new DomainException($"The Ontario sales tax credit of a household before its reduction, {baseAmount}, is missing or not positive.");
        if (reduction is null || reduction < Money.Zero)
            throw new DomainException($"The reduction of the Ontario sales tax credit, {reduction}, is missing or negative.");

        BaseAmount = baseAmount;
        Reduction = reduction;
    }

    public Money BaseAmount { get; }

    public Money Reduction { get; }

    public Money Credit => (BaseAmount - Reduction).AtLeastZero();

    public ComputationTrace Trace => new(
    [
        new ComputationStep(BaseAmountLine, "Crédit de taxe de vente de l'Ontario avant la réduction", null, null, BaseAmount),
        new ComputationStep(ReductionLine, "Réduction du crédit de taxe de vente de l'Ontario", null, null, Reduction),
        new ComputationStep(CreditLine, "Crédit de taxe de vente de l'Ontario", null, null, Credit),
    ]);
}
