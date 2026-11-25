using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Ontario child benefit of a household for a payment period (data/reference-cases/README.md, lines benefits.ontario-child.*): the
// maximum of its children, the reduction on its adjusted family net income, and the benefit, never negative. A computation of the CRA
// for Ontario, without a form of the taxpayer.
public sealed record OntarioChildBenefitAmount
{
    public const string BaseAmountLine = "benefits.ontario-child.base-amount";
    public const string ReductionLine = "benefits.ontario-child.reduction";
    public const string BenefitLine = "benefits.ontario-child.benefit";

    public OntarioChildBenefitAmount(Money baseAmount, Money reduction)
    {
        if (baseAmount is null || baseAmount <= Money.Zero)
            throw new DomainException($"The maximum of the Ontario child benefit of a household, {baseAmount}, is missing or not positive.");
        if (reduction is null || reduction < Money.Zero)
            throw new DomainException($"The reduction of the Ontario child benefit, {reduction}, is missing or negative.");

        BaseAmount = baseAmount;
        Reduction = reduction;
    }

    public Money BaseAmount { get; }

    public Money Reduction { get; }

    public Money Benefit => (BaseAmount - Reduction).AtLeastZero();

    public ComputationTrace Trace => new(
    [
        new ComputationStep(BaseAmountLine, "Montant maximal de la Prestation ontarienne pour enfants (POE)", null, null, BaseAmount),
        new ComputationStep(ReductionLine, "Réduction de la POE selon le revenu familial net rajusté", null, null, Reduction),
        new ComputationStep(BenefitLine, "Prestation ontarienne pour enfants", null, null, Benefit),
    ]);
}
