namespace OttawaVsGatineau.Domain.Taxation;

// What the household of an adult adds to its federal return (tasks 2.8 and 2.14): for an adult of a couple, its amount for a spouse of
// line 30300, nil when the other adult claims it; for the adult who claims it, the deduction for child care expenses of line 21400; for a
// parent without spouse, the amount for an eligible dependant of line 30400. A person alone without children has none: Alone. Each
// amount is null when the return does not have its line, and a line with a nil amount is still a line of the return.
public sealed record FederalClaims
{
    // A person alone without children: no line of a couple nor of a family.
    public static readonly FederalClaims Alone = new(null, null, null);

    public FederalClaims(Money? spouseAmount, Money? childcareExpenseDeduction, Money? eligibleDependantAmount)
    {
        foreach (var (name, amount) in new[]
        {
            ("amount for a spouse", spouseAmount),
            ("deduction for child care expenses", childcareExpenseDeduction),
            ("amount for an eligible dependant", eligibleDependantAmount),
        })
        {
            if (amount is not null && amount < Money.Zero)
                throw new DomainException($"The {name} of a federal return, {amount}, is negative.");
        }

        if (spouseAmount is not null && eligibleDependantAmount is not null)
            throw new DomainException("A federal return has either the amount for a spouse (30300) or the amount for an eligible dependant (30400), never both: only a person without spouse claims the second.");

        SpouseAmount = spouseAmount;
        ChildcareExpenseDeduction = childcareExpenseDeduction;
        EligibleDependantAmount = eligibleDependantAmount;
    }

    // Line 30300, for an adult of a couple; null for a person without spouse.
    public Money? SpouseAmount { get; }

    // Line 21400, for the adult who claims it; null for any other.
    public Money? ChildcareExpenseDeduction { get; }

    // Line 30400, for a parent without spouse; null for any other.
    public Money? EligibleDependantAmount { get; }

    // Whether the return is that of an adult of a couple.
    public bool OfACouple => SpouseAmount is not null;
}
