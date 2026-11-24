namespace OttawaVsGatineau.Domain.Taxation;

// How the Quebec income tax treats the contributions of an employee to the Quebec Pension Plan (data/<year>/quebec/payroll.json,
// $.qpp.quebecTaxTreatment): the part of the contributory earnings at the deduction rate, the first enhancement, and the deducted share
// of the second enhancement are deducted from income (line 248 of the TP-1, schedule U, part B). The TP-1 gives no credit for the base
// contribution.
public sealed record QppQuebecTaxTreatment
{
    public QppQuebecTaxTreatment(Rate deductionRate, Rate secondEnhancementDeductedShare)
    {
        DeductionRate = deductionRate ?? throw new DomainException("The Quebec tax treatment of the QPP needs its deduction rate.");
        SecondEnhancementDeductedShare = secondEnhancementDeductedShare
            ?? throw new DomainException("The Quebec tax treatment of the QPP needs the deducted share of the second enhancement.");
    }

    public Rate DeductionRate { get; }

    public Rate SecondEnhancementDeductedShare { get; }

    // The deduction for the contributions to the QPP (schedule U, part B, line 23, then line 248 of the TP-1): the deduction rate of the
    // contributory earnings (line 16) plus the deducted share of the second enhancement (line 22).
    public Money DeductionOf(QppContributions contributions)
    {
        ArgumentNullException.ThrowIfNull(contributions);
        return DeductionRate.Of(contributions.ContributoryEarnings) + SecondEnhancementDeductedShare.Of(contributions.SecondEnhancement);
    }
}
