using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Canada groceries and essentials benefit of a payment period, from July of the year to June of the next
// (data/<year>/federal/benefits.json, $.groceriesAndEssentialsBenefit; task 2.10): the amount of the adult and of its spouse, the
// amount of each child, the first child of a parent alone at the amount of a spouse, the supplement of a single person, whole for a
// parent alone and phased in on the net income of a person alone without children, then the reduction on the adjusted family net
// income above its threshold. The same benefit on both sides of the river. The one-time supplement of 2027, proposed and not adopted,
// is never computed (decision of the maintainer of 2026-11-25).
public sealed record GroceriesAndEssentialsBenefit
{
    public GroceriesAndEssentialsBenefit(
        Money adultAmount,
        Money spouseAmount,
        Money childAmount,
        Money singleParentFirstChildAmount,
        Money singleSupplementMaximum,
        Money singleSupplementPhaseInThreshold,
        Rate singleSupplementPhaseInRate,
        Money reductionThreshold,
        Rate reductionRate)
    {
        AdultAmount = Positive(adultAmount, "amount of the adult");
        SpouseAmount = Positive(spouseAmount, "amount of the spouse");
        ChildAmount = Positive(childAmount, "amount of a child");
        SingleParentFirstChildAmount = Positive(singleParentFirstChildAmount, "amount of the first child of a parent alone");
        SingleSupplementMaximum = Positive(singleSupplementMaximum, "maximum of the supplement of a single person");
        SingleSupplementPhaseInThreshold = Positive(singleSupplementPhaseInThreshold, "phase-in threshold of the supplement of a single person");
        SingleSupplementPhaseInRate = singleSupplementPhaseInRate
            ?? throw new DomainException("The groceries and essentials benefit needs the phase-in rate of the supplement of a single person.");
        ReductionThreshold = Positive(reductionThreshold, "reduction threshold");
        ReductionRate = reductionRate ?? throw new DomainException("The groceries and essentials benefit needs its reduction rate.");
    }

    public Money AdultAmount { get; }

    public Money SpouseAmount { get; }

    public Money ChildAmount { get; }

    public Money SingleParentFirstChildAmount { get; }

    public Money SingleSupplementMaximum { get; }

    public Money SingleSupplementPhaseInThreshold { get; }

    public Rate SingleSupplementPhaseInRate { get; }

    public Money ReductionThreshold { get; }

    public Rate ReductionRate { get; }

    // The benefit of a couple or of an adult alone with that number of children, on that adjusted family net income, which is the net
    // income of an adult alone.
    public GroceriesBenefitAmount For(bool couple, int children, Money adjustedFamilyNetIncome)
    {
        if (children < 0)
            throw new DomainException($"The groceries and essentials benefit needs a number of children, not {children}.");
        if (adjustedFamilyNetIncome is null || adjustedFamilyNetIncome < Money.Zero)
            throw new DomainException($"The adjusted family net income of the groceries and essentials benefit, {adjustedFamilyNetIncome}, is missing or negative.");

        var baseAmount = couple ? AdultAmount + SpouseAmount : AdultAmount;
        Money? childAmount = children == 0
            ? null
            : couple
                ? new Money(ChildAmount.Amount * children)
                : SingleParentFirstChildAmount + new Money(ChildAmount.Amount * (children - 1));
        var singleSupplement = couple
            ? Money.Zero
            : children > 0
                ? SingleSupplementMaximum
                : Money.Min(SingleSupplementMaximum, SingleSupplementPhaseInRate.Of((adjustedFamilyNetIncome - SingleSupplementPhaseInThreshold).AtLeastZero()));
        var reduction = ReductionRate.Of((adjustedFamilyNetIncome - ReductionThreshold).AtLeastZero());
        return new GroceriesBenefitAmount(baseAmount, childAmount, singleSupplement, reduction);
    }

    private static Money Positive(Money amount, string what) =>
        amount is not null && amount > Money.Zero
            ? amount
            : throw new DomainException($"The {what} of the groceries and essentials benefit, {amount}, is missing or not positive.");
}
