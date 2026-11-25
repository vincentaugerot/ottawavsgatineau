namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario amount for an eligible dependant of one year (data/<year>/ontario/income-tax.json, $.eligibleDependantAmount; task 2.9):
// its base amount, less the net income of the dependant, limited to its maximum (ON428, line 58160, lines 14 to 16; TD1ON-WS of 2026,
// line 6), the same rule as the amount for a spouse.
public sealed record OntarioEligibleDependantAmount
{
    public OntarioEligibleDependantAmount(Money baseAmount, Money maximum)
    {
        if (baseAmount is null || baseAmount < Money.Zero)
            throw new DomainException($"The base amount of the Ontario amount for an eligible dependant, {baseAmount}, is missing or negative.");
        if (maximum is null || maximum < Money.Zero)
            throw new DomainException($"The maximum of the Ontario amount for an eligible dependant, {maximum}, is missing or negative.");
        if (maximum > baseAmount)
            throw new DomainException($"The maximum of the Ontario amount for an eligible dependant, {maximum}, is above its base amount, {baseAmount}.");

        BaseAmount = baseAmount;
        Maximum = maximum;
    }

    public Money BaseAmount { get; }

    public Money Maximum { get; }

    // Line 58160: the base amount less the net income of the dependant, never negative, limited to the maximum.
    public Money For(Money dependantNetIncome)
    {
        if (dependantNetIncome is null || dependantNetIncome < Money.Zero)
            throw new DomainException($"The Ontario amount for an eligible dependant needs the net income of the dependant, zero or more, not {dependantNetIncome}.");

        return Money.Min(Maximum, (BaseAmount - dependantNetIncome).AtLeastZero());
    }
}
