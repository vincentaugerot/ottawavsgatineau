namespace OttawaVsGatineau.Domain.Taxation;

// The parameters of the employee contributions to the Quebec Pension Plan for one year (data/<year>/quebec/payroll.json, $.qpp): the
// maximum pensionable earnings and the basic exemption, the rates of the base contribution and of the first enhancement on the
// earnings between them, then the additional maximum and the rate of the second enhancement on the earnings between both maximums,
// and how the federal ($.qpp.federalTaxTreatment) and the Quebec ($.qpp.quebecTaxTreatment) income taxes treat these contributions.
public sealed record QppParameters
{
    public QppParameters(
        Money maximumPensionableEarnings,
        Money basicExemption,
        Rate baseRate,
        Rate firstEnhancementRate,
        Money additionalMaximumPensionableEarnings,
        Rate secondEnhancementRate,
        CppTaxTreatment federalTaxTreatment,
        QppQuebecTaxTreatment quebecTaxTreatment)
    {
        if (maximumPensionableEarnings is null || basicExemption is null || additionalMaximumPensionableEarnings is null
            || baseRate is null || firstEnhancementRate is null || secondEnhancementRate is null)
            throw new DomainException("The parameters of the QPP need every maximum, exemption and rate.");
        if (federalTaxTreatment is null || quebecTaxTreatment is null)
            throw new DomainException("The parameters of the QPP need the federal and the Quebec tax treatments of its contributions.");
        if (basicExemption < Money.Zero)
            throw new DomainException($"The basic exemption of the QPP, {basicExemption}, is negative.");
        if (maximumPensionableEarnings <= basicExemption)
            throw new DomainException($"The maximum pensionable earnings of the QPP, {maximumPensionableEarnings}, are not above its basic exemption, {basicExemption}.");
        if (additionalMaximumPensionableEarnings < maximumPensionableEarnings)
            throw new DomainException($"The additional maximum pensionable earnings of the QPP, {additionalMaximumPensionableEarnings}, are below its maximum pensionable earnings, {maximumPensionableEarnings}.");

        if (federalTaxTreatment.CreditRate.Fraction + federalTaxTreatment.DeductionRate.Fraction != baseRate.Fraction + firstEnhancementRate.Fraction)
            throw new DomainException(
                "The credit rate and the deduction rate of the federal tax treatment of the QPP do not add up to its base rate plus the rate of its first enhancement: they must share the contributions at that rate between the credit and the deduction.");
        if (quebecTaxTreatment.DeductionRate.Fraction > baseRate.Fraction + firstEnhancementRate.Fraction)
            throw new DomainException(
                "The deduction rate of the Quebec tax treatment of the QPP is above its base rate plus the rate of its first enhancement: it would deduct more than the contributions at that rate.");

        MaximumPensionableEarnings = maximumPensionableEarnings;
        BasicExemption = basicExemption;
        BaseRate = baseRate;
        FirstEnhancementRate = firstEnhancementRate;
        AdditionalMaximumPensionableEarnings = additionalMaximumPensionableEarnings;
        SecondEnhancementRate = secondEnhancementRate;
        FederalTaxTreatment = federalTaxTreatment;
        QuebecTaxTreatment = quebecTaxTreatment;
    }

    public Money MaximumPensionableEarnings { get; }

    public Money BasicExemption { get; }

    public Rate BaseRate { get; }

    public Rate FirstEnhancementRate { get; }

    public Money AdditionalMaximumPensionableEarnings { get; }

    public Rate SecondEnhancementRate { get; }

    // The credit of the base contributions and the deduction of the enhanced contributions in the federal income tax.
    public CppTaxTreatment FederalTaxTreatment { get; }

    // The deduction of the enhanced contributions in the Quebec income tax.
    public QppQuebecTaxTreatment QuebecTaxTreatment { get; }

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
            SecondEnhancementRate.Of(secondContributoryEarnings),
            FederalTaxTreatment,
            QuebecTaxTreatment);
    }
}
