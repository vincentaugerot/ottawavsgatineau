namespace OttawaVsGatineau.Domain.Taxation;

// How the income tax treats the contributions of an employee to the Canada Pension Plan (data/<year>/federal/payroll.json,
// $.cpp.taxTreatment): the part of the contributory earnings at the credit rate, the base contribution, gives a non-refundable
// credit (line 30800 of the T1); the part at the deduction rate, the first enhancement, and the deducted share of the second
// enhancement are deducted from income (line 22215). The federal income tax treats the contributions of an employee to the Quebec
// Pension Plan the same way (data/<year>/quebec/payroll.json, $.qpp.federalTaxTreatment; schedule 8 of the T1 of a resident of
// Quebec, 5005-S8, part 2b).
public sealed record CppTaxTreatment
{
    public CppTaxTreatment(Rate creditRate, Rate deductionRate, Rate secondEnhancementDeductedShare)
    {
        CreditRate = creditRate ?? throw new DomainException("The tax treatment of the CPP needs its credit rate.");
        DeductionRate = deductionRate ?? throw new DomainException("The tax treatment of the CPP needs its deduction rate.");
        SecondEnhancementDeductedShare = secondEnhancementDeductedShare
            ?? throw new DomainException("The tax treatment of the CPP needs the deducted share of the second enhancement.");
    }

    public Rate CreditRate { get; }

    public Rate DeductionRate { get; }

    public Rate SecondEnhancementDeductedShare { get; }

    // The base contributions for employment income that give the credit (T1, line 30800; schedule 8, part 3b, line 36).
    public Money BaseAmountOf(CppContributions contributions)
    {
        ArgumentNullException.ThrowIfNull(contributions);
        return CreditRate.Of(contributions.ContributoryEarnings);
    }

    // The deduction for the enhanced contributions (T1, line 22215; schedule 8, part 3b, line 48).
    public Money EnhancedDeductionOf(CppContributions contributions)
    {
        ArgumentNullException.ThrowIfNull(contributions);
        return DeductionRate.Of(contributions.ContributoryEarnings) + SecondEnhancementDeductedShare.Of(contributions.SecondEnhancement);
    }

    // The base contributions to the QPP for employment income that give the credit (T1, line 30800; schedule 8 of Quebec, part 2b,
    // line 35).
    public Money BaseAmountOf(QppContributions contributions)
    {
        ArgumentNullException.ThrowIfNull(contributions);
        return CreditRate.Of(contributions.ContributoryEarnings);
    }

    // The deduction for the enhanced contributions to the QPP (T1, line 22215; schedule 8 of Quebec, part 2b, line 47).
    public Money EnhancedDeductionOf(QppContributions contributions)
    {
        ArgumentNullException.ThrowIfNull(contributions);
        return DeductionRate.Of(contributions.ContributoryEarnings) + SecondEnhancementDeductedShare.Of(contributions.SecondEnhancement);
    }
}
