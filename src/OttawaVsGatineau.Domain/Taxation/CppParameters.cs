namespace OttawaVsGatineau.Domain.Taxation;

// The parameters of the employee contributions to the Canada Pension Plan for one year (data/<year>/federal/payroll.json, $.cpp):
// the maximum pensionable earnings and the basic exemption, the rates of the base contribution and of the first enhancement on the
// earnings between them, then the additional maximum and the rate of the second enhancement on the earnings between both maximums,
// and how the income tax treats these contributions.
public sealed record CppParameters
{
    public CppParameters(
        Money maximumPensionableEarnings,
        Money basicExemption,
        Rate baseRate,
        Rate firstEnhancementRate,
        Money additionalMaximumPensionableEarnings,
        Rate secondEnhancementRate,
        CppTaxTreatment taxTreatment)
    {
        if (maximumPensionableEarnings is null || basicExemption is null || additionalMaximumPensionableEarnings is null
            || baseRate is null || firstEnhancementRate is null || secondEnhancementRate is null)
            throw new DomainException("The parameters of the CPP need every maximum, exemption and rate.");
        if (taxTreatment is null)
            throw new DomainException("The parameters of the CPP need the tax treatment of its contributions.");
        if (basicExemption < Money.Zero)
            throw new DomainException($"The basic exemption of the CPP, {basicExemption}, is negative.");
        if (maximumPensionableEarnings <= basicExemption)
            throw new DomainException($"The maximum pensionable earnings of the CPP, {maximumPensionableEarnings}, are not above its basic exemption, {basicExemption}.");
        if (additionalMaximumPensionableEarnings < maximumPensionableEarnings)
            throw new DomainException($"The additional maximum pensionable earnings of the CPP, {additionalMaximumPensionableEarnings}, are below its maximum pensionable earnings, {maximumPensionableEarnings}.");
        if (taxTreatment.CreditRate.Fraction + taxTreatment.DeductionRate.Fraction != baseRate.Fraction + firstEnhancementRate.Fraction)
            throw new DomainException(
                "The credit rate and the deduction rate of the tax treatment of the CPP do not add up to its base rate plus the rate of its first enhancement: they must share the contributions at that rate between the credit and the deduction.");

        MaximumPensionableEarnings = maximumPensionableEarnings;
        BasicExemption = basicExemption;
        BaseRate = baseRate;
        FirstEnhancementRate = firstEnhancementRate;
        AdditionalMaximumPensionableEarnings = additionalMaximumPensionableEarnings;
        SecondEnhancementRate = secondEnhancementRate;
        TaxTreatment = taxTreatment;
    }

    public Money MaximumPensionableEarnings { get; }

    public Money BasicExemption { get; }

    public Rate BaseRate { get; }

    public Rate FirstEnhancementRate { get; }

    public Money AdditionalMaximumPensionableEarnings { get; }

    public Rate SecondEnhancementRate { get; }

    public CppTaxTreatment TaxTreatment { get; }

    // The contributions of an employee with these pensionable earnings for a whole year, as part 3 of schedule 8 of the T1 computes
    // them: the earnings up to the maximum less the exemption (line 7), never negative, at the base rate (line 11) and at the rate of
    // the first enhancement (line 12); the earnings between both maximums (line 4) at the rate of the second enhancement (line 22).
    public CppContributions ContributionsOn(Money pensionableEarnings)
    {
        if (pensionableEarnings is null || pensionableEarnings < Money.Zero)
            throw new DomainException($"The pensionable earnings of the CPP, {pensionableEarnings}, are missing or negative.");

        var contributoryEarnings = (Money.Min(pensionableEarnings, MaximumPensionableEarnings) - BasicExemption).AtLeastZero();
        var secondContributoryEarnings =
            (Money.Min(pensionableEarnings, AdditionalMaximumPensionableEarnings) - MaximumPensionableEarnings).AtLeastZero();

        return new CppContributions(
            contributoryEarnings,
            secondContributoryEarnings,
            BaseRate.Of(contributoryEarnings),
            FirstEnhancementRate.Of(contributoryEarnings),
            SecondEnhancementRate.Of(secondContributoryEarnings),
            TaxTreatment);
    }
}
