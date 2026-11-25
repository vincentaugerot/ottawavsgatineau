using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The solidarity tax credit of Quebec of a payment period, from July of the year to June of the next (data/<year>/quebec/benefits.json,
// $.solidarityCredit; schedule D of the TP-1; task 2.11): its QST component, the base amount plus that of the spouse or of a person who
// lives alone (a parent who lives only with its minor children lives alone); its housing component, for a couple or a person alone or a
// parent alone, plus its amount for each child; less its rate on the family income above its threshold, never below the QST component
// alone reduced at the rate of a single component, nor below zero. The housing component needs no rent: only an eligible dwelling, the
// principal residence of the household on December 31 of the year before (decision of the maintainer of 2026-11-25).
public sealed record SolidarityCredit
{
    public SolidarityCredit(
        Money qstBaseAmount,
        Money qstSpouseAmount,
        Money qstLivingAloneAmount,
        Money housingCoupleAmount,
        Money housingSingleAmount,
        Money housingAmountPerChild,
        Money reductionThreshold,
        Rate reductionRate,
        Rate singleComponentReductionRate)
    {
        QstBaseAmount = Positive(qstBaseAmount, "base amount of the QST component");
        QstSpouseAmount = Positive(qstSpouseAmount, "amount of the spouse of the QST component");
        QstLivingAloneAmount = Positive(qstLivingAloneAmount, "amount of a person living alone of the QST component");
        HousingCoupleAmount = Positive(housingCoupleAmount, "amount of a couple of the housing component");
        HousingSingleAmount = Positive(housingSingleAmount, "amount of a person alone of the housing component");
        HousingAmountPerChild = Positive(housingAmountPerChild, "amount per child of the housing component");
        ReductionThreshold = Positive(reductionThreshold, "reduction threshold");
        ReductionRate = reductionRate ?? throw new DomainException("The solidarity tax credit needs its reduction rate.");
        SingleComponentReductionRate = singleComponentReductionRate
            ?? throw new DomainException("The solidarity tax credit needs the reduction rate of a single component.");
        if (singleComponentReductionRate.Fraction > reductionRate.Fraction)
            throw new DomainException($"The reduction rate of a single component of the solidarity tax credit, {singleComponentReductionRate.Fraction}, is above that of both, {reductionRate.Fraction}.");
    }

    public Money QstBaseAmount { get; }

    public Money QstSpouseAmount { get; }

    public Money QstLivingAloneAmount { get; }

    public Money HousingCoupleAmount { get; }

    public Money HousingSingleAmount { get; }

    public Money HousingAmountPerChild { get; }

    public Money ReductionThreshold { get; }

    public Rate ReductionRate { get; }

    public Rate SingleComponentReductionRate { get; }

    // The credit of a couple, or of an adult who lives alone or only with its children, tenant of an eligible dwelling, with that number
    // of children, on that family income (line 275 of both spouses).
    public SolidarityCreditAmount For(bool couple, int children, Money familyIncome)
    {
        if (children < 0)
            throw new DomainException($"The solidarity tax credit needs a number of children, not {children}.");
        if (familyIncome is null || familyIncome < Money.Zero)
            throw new DomainException($"The family income of the solidarity tax credit, {familyIncome}, is missing or negative.");

        var qst = QstBaseAmount + (couple ? QstSpouseAmount : QstLivingAloneAmount);
        var housing = (couple ? HousingCoupleAmount : HousingSingleAmount) + new Money(HousingAmountPerChild.Amount * children);
        var excess = (familyIncome - ReductionThreshold).AtLeastZero();
        var reduction = ReductionRate.Of(excess);
        var credit = Money.Max((qst + housing - reduction).AtLeastZero(), (qst - SingleComponentReductionRate.Of(excess)).AtLeastZero());
        return new SolidarityCreditAmount(couple, qst, housing, reduction, credit);
    }

    private static Money Positive(Money amount, string what) =>
        amount is not null && amount > Money.Zero
            ? amount
            : throw new DomainException($"The {what} of the solidarity tax credit, {amount}, is missing or not positive.");
}
