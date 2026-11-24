namespace OttawaVsGatineau.Domain.Taxation;

// The parameters of the employee contributions to the Quebec Pension Plan for one year (data/<year>/quebec/payroll.json, $.qpp): the
// maximum pensionable earnings and the basic exemption, the rates of the base contribution and of the first enhancement on the
// earnings between them, then the additional maximum and the rate of the second enhancement on the earnings between both maximums.
// The tax treatment of the contributions ($.qpp.federalTaxTreatment and $.qpp.quebecTaxTreatment) belongs to the income tax.
public sealed record QppParameters
{
    public QppParameters(
        Money maximumPensionableEarnings,
        Money basicExemption,
        Rate baseRate,
        Rate firstEnhancementRate,
        Money additionalMaximumPensionableEarnings,
        Rate secondEnhancementRate)
    {
        if (maximumPensionableEarnings is null || basicExemption is null || additionalMaximumPensionableEarnings is null
            || baseRate is null || firstEnhancementRate is null || secondEnhancementRate is null)
            throw new DomainException("The parameters of the QPP need every maximum, exemption and rate.");
        if (basicExemption < Money.Zero)
            throw new DomainException($"The basic exemption of the QPP, {basicExemption}, is negative.");
        if (maximumPensionableEarnings <= basicExemption)
            throw new DomainException($"The maximum pensionable earnings of the QPP, {maximumPensionableEarnings}, are not above its basic exemption, {basicExemption}.");
        if (additionalMaximumPensionableEarnings < maximumPensionableEarnings)
            throw new DomainException($"The additional maximum pensionable earnings of the QPP, {additionalMaximumPensionableEarnings}, are below its maximum pensionable earnings, {maximumPensionableEarnings}.");

        MaximumPensionableEarnings = maximumPensionableEarnings;
        BasicExemption = basicExemption;
        BaseRate = baseRate;
        FirstEnhancementRate = firstEnhancementRate;
        AdditionalMaximumPensionableEarnings = additionalMaximumPensionableEarnings;
        SecondEnhancementRate = secondEnhancementRate;
    }

    public Money MaximumPensionableEarnings { get; }

    public Money BasicExemption { get; }

    public Rate BaseRate { get; }

    public Rate FirstEnhancementRate { get; }

    public Money AdditionalMaximumPensionableEarnings { get; }

    public Rate SecondEnhancementRate { get; }

    // The contributions of an employee with these pensionable earnings for a whole year, as part 2 of schedule 8 of the T1 of a
    // resident of Quebec (5005-S8) computes them: the earnings up to the maximum less the exemption (line 7), never negative, at the
    // base rate (line 11) and at the rate of the first enhancement (line 12); the earnings between both maximums (line 4) at the rate
    // of the second enhancement (line 22).
    public QppContributions ContributionsOn(Money pensionableEarnings)
    {
        if (pensionableEarnings is null || pensionableEarnings < Money.Zero)
            throw new DomainException($"The pensionable earnings of the QPP, {pensionableEarnings}, are missing or negative.");

        var contributoryEarnings = (Money.Min(pensionableEarnings, MaximumPensionableEarnings) - BasicExemption).AtLeastZero();
        var secondContributoryEarnings =
            (Money.Min(pensionableEarnings, AdditionalMaximumPensionableEarnings) - MaximumPensionableEarnings).AtLeastZero();

        return new QppContributions(
            contributoryEarnings,
            secondContributoryEarnings,
            BaseRate.Of(contributoryEarnings),
            FirstEnhancementRate.Of(contributoryEarnings),
            SecondEnhancementRate.Of(secondContributoryEarnings));
    }
}
