namespace OttawaVsGatineau.Domain.Taxation;

// The federal amount for a spouse or common-law partner of one year (data/<year>/federal/income-tax.json, $.spouseAmount; task 2.6):
// before the net income of the spouse, its base is a basic personal amount of its own, its maximum up to a net income of the claimant,
// its minimum from a higher one and the straight line between both, between the thresholds of $.basicPersonalAmount, on the net income
// of the claimant and not that of the spouse (schedule 5 of the T1, lines 1 to 5; TD1 of 2026, line 7).
public sealed record FederalSpouseAmount
{
    public FederalSpouseAmount(BasicPersonalAmount @base)
    {
        Base = @base ?? throw new DomainException("The federal amount for a spouse needs its maximum, its minimum and the thresholds of its reduction.");
    }

    // The amount before the net income of the spouse, for the net income of the claimant.
    public BasicPersonalAmount Base { get; }

    // Line 30300: the base for the net income of the claimant (schedule 5, line 1, which is also line 30000) less the net income of the
    // spouse (line 23600 of its return, schedule 5, line 4), never negative (line 5).
    public Money For(Money claimantNetIncome, Money spouseNetIncome)
    {
        if (claimantNetIncome is null || spouseNetIncome is null)
            throw new DomainException("The federal amount for a spouse needs the net income of the claimant and that of the spouse.");

        return (Base.For(claimantNetIncome) - spouseNetIncome).AtLeastZero();
    }
}
