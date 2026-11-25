namespace OttawaVsGatineau.Domain.Taxation;

// What the household of a resident of Ontario adds to its ON428 (tasks 2.8 and 2.14): for an adult of a couple, its amount for a spouse
// of line 58120, nil when the other adult claims it, and the adjusted net income of the family of part B of the ON428-A; for a parent
// without spouse, the amount for an eligible dependant of line 58160; for the adult who claims it, the part of the tax reduction for its
// dependent children of line 75. A person alone without children has none: Alone.
public sealed record OntarioClaims
{
    // A person alone without children: no line of a couple nor of a family.
    public static readonly OntarioClaims Alone = new(null, null, null, null);

    public OntarioClaims(Money? spouseAmount, Money? familyAdjustedNetIncome, Money? eligibleDependantAmount, Money? dependantChildrenAmount)
    {
        foreach (var (name, amount) in new[]
        {
            ("amount for a spouse", spouseAmount),
            ("adjusted net income of the family", familyAdjustedNetIncome),
            ("amount for an eligible dependant", eligibleDependantAmount),
            ("part of the tax reduction for the dependent children", dependantChildrenAmount),
        })
        {
            if (amount is not null && amount < Money.Zero)
                throw new DomainException($"The {name} of an ON428, {amount}, is negative.");
        }

        if ((spouseAmount is null) != (familyAdjustedNetIncome is null))
            throw new DomainException("The ON428 of an adult of a couple needs both its amount for a spouse and the adjusted net income of the family, and that of a person without spouse neither.");
        if (spouseAmount is not null && eligibleDependantAmount is not null)
            throw new DomainException("An ON428 has either the amount for a spouse (58120) or the amount for an eligible dependant (58160), never both: only a person without spouse claims the second.");

        SpouseAmount = spouseAmount;
        FamilyAdjustedNetIncome = familyAdjustedNetIncome;
        EligibleDependantAmount = eligibleDependantAmount;
        DependantChildrenAmount = dependantChildrenAmount;
    }

    // Line 58120, for an adult of a couple; null for a person without spouse.
    public Money? SpouseAmount { get; }

    // ON428-A, part B, line 35, for an adult of a couple: the adjusted net income of both spouses; null for a person without spouse.
    public Money? FamilyAdjustedNetIncome { get; }

    // Line 58160, for a parent without spouse; null for any other.
    public Money? EligibleDependantAmount { get; }

    // Line 75, for the adult who claims the reduction for its dependent children; null for any other, whose reduction is that of a
    // person without dependants.
    public Money? DependantChildrenAmount { get; }

    // Whether the ON428 is that of an adult of a couple.
    public bool OfACouple => SpouseAmount is not null;
}
