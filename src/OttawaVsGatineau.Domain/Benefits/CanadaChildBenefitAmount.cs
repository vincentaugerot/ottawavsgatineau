using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Canada child benefit of a household for a payment period (data/reference-cases/README.md, lines benefits.canada-child.*): the
// maximum of its children, the reduction on its adjusted family net income, and the benefit, the maximum less the reduction, never
// negative. A computation of the CRA, without a form of the taxpayer.
public sealed record CanadaChildBenefitAmount
{
    public const string BaseAmountLine = "benefits.canada-child.base-amount";
    public const string ReductionLine = "benefits.canada-child.reduction";
    public const string BenefitLine = "benefits.canada-child.benefit";

    public CanadaChildBenefitAmount(Money baseAmount, Money reduction)
    {
        if (baseAmount is null || baseAmount <= Money.Zero)
            throw new DomainException($"The maximum of the Canada child benefit of a household, {baseAmount}, is missing or not positive.");
        if (reduction is null || reduction < Money.Zero)
            throw new DomainException($"The reduction of the Canada child benefit, {reduction}, is missing or negative.");

        BaseAmount = baseAmount;
        Reduction = reduction;
    }

    public Money BaseAmount { get; }

    public Money Reduction { get; }

    public Money Benefit => (BaseAmount - Reduction).AtLeastZero();

    public ComputationTrace Trace => new(
    [
        new ComputationStep(BaseAmountLine, "Montant maximal de l'Allocation canadienne pour enfants (ACE), selon l'âge des enfants", null, null, BaseAmount),
        new ComputationStep(ReductionLine, "Réduction de l'ACE selon le revenu familial net rajusté et le nombre d'enfants", null, null, Reduction),
        new ComputationStep(BenefitLine, "Allocation canadienne pour enfants", null, null, Benefit),
    ]);
}
