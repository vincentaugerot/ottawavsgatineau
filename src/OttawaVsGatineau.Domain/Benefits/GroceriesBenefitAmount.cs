using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Canada groceries and essentials benefit of a household for a payment period (data/reference-cases/README.md, lines
// benefits.groceries.*): the amounts of its adults, those of its children (none without children), the supplement of a single person,
// the reduction on its adjusted family net income, and the benefit, their sum less the reduction, never negative. A computation of the
// CRA, without a form of the taxpayer.
public sealed record GroceriesBenefitAmount
{
    public const string BaseAmountLine = "benefits.groceries.base-amount";
    public const string ChildAmountLine = "benefits.groceries.child-amount";
    public const string SingleSupplementLine = "benefits.groceries.single-supplement";
    public const string ReductionLine = "benefits.groceries.reduction";
    public const string BenefitLine = "benefits.groceries.benefit";

    public GroceriesBenefitAmount(Money baseAmount, Money? childAmount, Money singleSupplement, Money reduction)
    {
        if (baseAmount is null || baseAmount <= Money.Zero)
            throw new DomainException($"The amounts of the adults of the groceries and essentials benefit, {baseAmount}, are missing or not positive.");
        if (childAmount is not null && childAmount <= Money.Zero)
            throw new DomainException($"The amounts of the children of the groceries and essentials benefit, {childAmount}, are not positive: omit them without children.");
        if (singleSupplement is null || singleSupplement < Money.Zero)
            throw new DomainException($"The supplement of a single person of the groceries and essentials benefit, {singleSupplement}, is missing or negative.");
        if (reduction is null || reduction < Money.Zero)
            throw new DomainException($"The reduction of the groceries and essentials benefit, {reduction}, is missing or negative.");

        BaseAmount = baseAmount;
        ChildAmount = childAmount;
        SingleSupplement = singleSupplement;
        Reduction = reduction;
    }

    public Money BaseAmount { get; }

    // The amounts of the children; null without children.
    public Money? ChildAmount { get; }

    public Money SingleSupplement { get; }

    public Money Reduction { get; }

    public Money Benefit => (BaseAmount + (ChildAmount ?? Money.Zero) + SingleSupplement - Reduction).AtLeastZero();

    public ComputationTrace Trace => new(
    [
        new ComputationStep(BaseAmountLine, "Montants de base de l'Allocation canadienne pour l'épicerie et les besoins essentiels (ACEBE)", null, null, BaseAmount),
        .. ChildAmount is { } children ? [new ComputationStep(ChildAmountLine, "Montants pour enfants de l'ACEBE", null, null, children)] : Array.Empty<ComputationStep>(),
        new ComputationStep(SingleSupplementLine, "Supplément pour personne seule de l'ACEBE", null, null, SingleSupplement),
        new ComputationStep(ReductionLine, "Réduction de l'ACEBE selon le revenu familial net rajusté", null, null, Reduction),
        new ComputationStep(BenefitLine, "Allocation canadienne pour l'épicerie et les besoins essentiels", null, null, Benefit),
    ]);
}
