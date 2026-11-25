namespace OttawaVsGatineau.Domain.Taxation;

// The payroll contributions of an employee in Quebec for one year, from QuebecPayrollParameters.ContributionsOn: those of the Quebec
// Pension Plan, the premium of employment insurance at the rate in Quebec and the premium of the Quebec parental insurance plan, with
// their trace in the order of the reference cases.
public sealed record QuebecPayrollContributions
{
    public QuebecPayrollContributions(QppContributions qpp, EiPremium ei, QpipPremium qpip)
    {
        Qpp = qpp ?? throw new DomainException("The payroll contributions in Quebec need those of the QPP.");
        Ei = ei ?? throw new DomainException("The payroll contributions in Quebec need the premium of EI.");
        Qpip = qpip ?? throw new DomainException("The payroll contributions in Quebec need the premium of the QPIP.");
    }

    public QppContributions Qpp { get; }

    public EiPremium Ei { get; }

    public QpipPremium Qpip { get; }

    // What the employer withholds for the QPP, EI and the QPIP over the year.
    public Money Total => Qpp.Total + Ei.Premium + Qpip.Premium;

    // The amounts that the T1 of a resident of Quebec takes from them (schedule 8 of Quebec): lines 22215, 30800, 31200 and 31205.
    public FederalContributionAmounts FederalAmounts => new(
        PensionPlan.Qpp,
        FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Qpp, QppContributions.Form, "partie 2b, ligne 47 (puis T1, 22215)", Qpp.FederalEnhancedDeduction),
        FederalContributionAmounts.BaseAmountStep(PensionPlan.Qpp, QppContributions.Form, "partie 2b, ligne 35 (puis T1, 30800)", Qpp.FederalBaseAmount),
        FederalContributionAmounts.EiPremiumStep(FederalIncomeTax.Form, "31200", Ei.Premium),
        FederalContributionAmounts.QpipPremiumStep(FederalIncomeTax.Form, "31205", Qpip.FederalCreditAmount));

    // The amount that the TP-1 takes from them: the deduction of schedule U at line 248.
    public QuebecContributionAmounts QuebecAmounts => new(
        PensionPlan.Qpp,
        QuebecContributionAmounts.PensionDeductionStep(PensionPlan.Qpp, QuebecIncomeTax.ScheduleUForm, "partie B, ligne 23 (puis TP-1, 248)", Qpp.QuebecDeduction),
        null);

    public ComputationTrace Trace => Qpp.Trace.Then(Ei.Trace).Then(Qpip.Trace);
}
