using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Benefits;

// The Ontario sales tax credit of a payment period, part of the Ontario Trillium benefit (data/<year>/ontario/benefits.json,
// $.salesTaxCredit; task 2.10): its amount for each person of the household, the adults and the children, less its rate on the adjusted
// net income above the threshold of a person alone without children, or on the adjusted family net income above that of a family, a
// couple or a parent alone. It never reads the rent.
public sealed record OntarioSalesTaxCredit
{
    public OntarioSalesTaxCredit(Money amountPerPerson, Money singleReductionThreshold, Money familyReductionThreshold, Rate reductionRate)
    {
        if (amountPerPerson is null || amountPerPerson <= Money.Zero)
            throw new DomainException($"The amount per person of the Ontario sales tax credit, {amountPerPerson}, is missing or not positive.");
        if (singleReductionThreshold is null || singleReductionThreshold <= Money.Zero)
            throw new DomainException($"The reduction threshold of a person alone of the Ontario sales tax credit, {singleReductionThreshold}, is missing or not positive.");
        if (familyReductionThreshold is null || familyReductionThreshold <= Money.Zero)
            throw new DomainException($"The reduction threshold of a family of the Ontario sales tax credit, {familyReductionThreshold}, is missing or not positive.");

        AmountPerPerson = amountPerPerson;
        SingleReductionThreshold = singleReductionThreshold;
        FamilyReductionThreshold = familyReductionThreshold;
        ReductionRate = reductionRate ?? throw new DomainException("The Ontario sales tax credit needs its reduction rate.");
    }

    public Money AmountPerPerson { get; }

    public Money SingleReductionThreshold { get; }

    public Money FamilyReductionThreshold { get; }

    public Rate ReductionRate { get; }

    // The credit of a household of that number of persons, a family or a person alone, on that adjusted family net income.
    public OntarioSalesTaxCreditAmount For(int persons, bool family, Money adjustedFamilyNetIncome)
    {
        if (persons < 1)
            throw new DomainException($"The Ontario sales tax credit needs at least one person, not {persons}.");
        if (adjustedFamilyNetIncome is null || adjustedFamilyNetIncome < Money.Zero)
            throw new DomainException($"The adjusted family net income of the Ontario sales tax credit, {adjustedFamilyNetIncome}, is missing or negative.");

        var threshold = family ? FamilyReductionThreshold : SingleReductionThreshold;
        return new OntarioSalesTaxCreditAmount(
            new Money(AmountPerPerson.Amount * persons),
            ReductionRate.Of((adjustedFamilyNetIncome - threshold).AtLeastZero()));
    }
}
