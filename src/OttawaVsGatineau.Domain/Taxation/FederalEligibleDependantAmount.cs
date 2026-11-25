namespace OttawaVsGatineau.Domain.Taxation;

// The federal amount for an eligible dependant of one year (data/<year>/federal/income-tax.json, $.eligibleDependantAmount; task 2.9):
// the amount of a person without spouse who supports a child, as the amount for a spouse is that of a couple. Before the net income of
// the dependant, its base is a basic personal amount of its own, its maximum up to a net income of the claimant, its minimum from a
// higher one and the straight line between both, between the thresholds of $.basicPersonalAmount, on the net income of the claimant
// (schedule 5 of the T1, line 30400, lines 1 to 5; TD1 of 2026, line 8).
public sealed record FederalEligibleDependantAmount
{
    public FederalEligibleDependantAmount(BasicPersonalAmount @base)
    {
        Base = @base ?? throw new DomainException("The federal amount for an eligible dependant needs its maximum, its minimum and the thresholds of its reduction.");
    }

    // The amount before the net income of the dependant, for the net income of the claimant.
    public BasicPersonalAmount Base { get; }

    // Line 30400: the base for the net income of the claimant (schedule 5, line 1, which is also line 30000) less the net income of the
    // dependant (line 4), never negative (line 5).
    public Money For(Money claimantNetIncome, Money dependantNetIncome)
    {
        if (claimantNetIncome is null || dependantNetIncome is null)
            throw new DomainException("The federal amount for an eligible dependant needs the net income of the claimant and that of the dependant.");
        if (dependantNetIncome < Money.Zero)
            throw new DomainException($"The net income of the dependant, {dependantNetIncome}, is negative.");

        return (Base.For(claimantNetIncome) - dependantNetIncome).AtLeastZero();
    }
}
