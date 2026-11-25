namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario amount for a spouse or common-law partner of one year (data/<year>/ontario/income-tax.json, $.spouseAmount; task 2.6): its
// base amount, less the net income of the spouse, limited to its maximum (ON428, line 58120, lines 11 to 13; TD1ON-WS of 2026, line 5).
public sealed record OntarioSpouseAmount
{
    public OntarioSpouseAmount(Money baseAmount, Money maximum)
    {
        if (baseAmount is null || baseAmount < Money.Zero)
            throw new DomainException($"The base amount of the Ontario amount for a spouse, {baseAmount}, is missing or negative.");
        if (maximum is null || maximum < Money.Zero)
            throw new DomainException($"The maximum of the Ontario amount for a spouse, {maximum}, is missing or negative.");
        if (maximum > baseAmount)
            throw new DomainException($"The maximum of the Ontario amount for a spouse, {maximum}, is above its base amount, {baseAmount}.");

        BaseAmount = baseAmount;
        Maximum = maximum;
    }

    public Money BaseAmount { get; }

    public Money Maximum { get; }

    // Line 58120: the base amount less the net income of the spouse (line 23600 of its return), never negative, limited to the maximum.
    public Money For(Money spouseNetIncome)
    {
        if (spouseNetIncome is null)
            throw new DomainException("The Ontario amount for a spouse needs the net income of the spouse.");

        return Money.Min(Maximum, (BaseAmount - spouseNetIncome).AtLeastZero());
    }
}
