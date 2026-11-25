namespace OttawaVsGatineau.Domain.Taxation;

// The brackets of an income tax as the formulas of the withholdings read them (T4127, chapter 8, table 8.1; TP-1015.F, part 2.1.1):
// the brackets of the income tax of the same jurisdiction (data/<year>/<jurisdiction>/income-tax.json, $.brackets), held as they are,
// never copied, and the constant of each one (data/<year>/<jurisdiction>/withholding.json, $.taxConstants), one per bracket in the same
// order. The tax of an annual taxable income is then its rate of the bracket less its constant, the constant standing for the tax of the
// brackets below, rounded to the dollar by the publisher, so never recomputed from them.
public sealed record WithholdingBrackets
{
    public WithholdingBrackets(BracketSchedule brackets, IEnumerable<Money> constants)
    {
        Brackets = brackets ?? throw new DomainException("The brackets of the withholdings need the brackets of the income tax.");
        var all = constants?.ToArray() ?? throw new DomainException("The brackets of the withholdings need their constants.");
        if (all.Any(constant => constant is null))
            throw new DomainException("A constant of the brackets of the withholdings is missing.");
        if (all.Length != brackets.Brackets.Count)
            throw new DomainException($"The brackets of the withholdings have {all.Length} constants for {brackets.Brackets.Count} brackets: one per bracket, in the same order.");
        if (all.Any(constant => constant < Money.Zero))
            throw new DomainException("A constant of the brackets of the withholdings is negative.");
        for (var index = 1; index < all.Length; index++)
        {
            if (all[index] < all[index - 1])
                throw new DomainException($"The constant of the bracket {index + 1} of the withholdings, {all[index]}, is below that of the bracket below, {all[index - 1]}.");
        }

        Constants = Array.AsReadOnly(all);
    }

    public BracketSchedule Brackets { get; }

    // The constant of each bracket, K or KP of the T4127, K of the TP-1015.F, in the order of the brackets.
    public IReadOnlyList<Money> Constants { get; }

    // The tax of this annual taxable income, A of the T4127: the rate of its bracket of the income rounded to the cent, less the constant
    // of that bracket (R × A − K, V × A − KP, T × I − K), never below zero. An income equal to a ceiling is in that bracket.
    public Money TaxOn(Money annualTaxableIncome)
    {
        if (annualTaxableIncome is null || annualTaxableIncome < Money.Zero)
            throw new DomainException($"The annual taxable income of a withholding, {annualTaxableIncome}, is missing or negative.");

        for (var index = 0; index < Brackets.Brackets.Count; index++)
        {
            var bracket = Brackets.Brackets[index];
            if (bracket.UpTo is not { } ceiling || annualTaxableIncome <= ceiling)
                return (bracket.Rate.Of(annualTaxableIncome) - Constants[index]).AtLeastZero();
        }

        throw new InvalidOperationException("The last tax bracket has no ceiling: unreachable.");
    }

    public bool Equals(WithholdingBrackets? other) =>
        other is not null && Brackets == other.Brackets && Constants.SequenceEqual(other.Constants);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Brackets);
        foreach (var constant in Constants)
            hash.Add(constant);
        return hash.ToHashCode();
    }
}
