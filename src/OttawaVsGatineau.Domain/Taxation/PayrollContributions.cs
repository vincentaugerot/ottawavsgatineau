namespace OttawaVsGatineau.Domain.Taxation;

// The payroll contributions of an employee outside Quebec for one year, from FederalPayrollParameters.ContributionsOn: those of the
// Canada Pension Plan and the premium of employment insurance, with their trace in the order of the reference cases.
public sealed record PayrollContributions
{
    public PayrollContributions(CppContributions cpp, EiPremium ei)
    {
        Cpp = cpp ?? throw new DomainException("The payroll contributions need those of the CPP.");
        Ei = ei ?? throw new DomainException("The payroll contributions need the premium of EI.");
    }

    public CppContributions Cpp { get; }

    public EiPremium Ei { get; }

    // What the employer withholds for the CPP and EI over the year.
    public Money Total => Cpp.Total + Ei.Premium;

    // The amounts that the T1 of a resident outside Quebec takes from them (schedule 8): lines 22215, 30800 and 31200.
    public FederalContributionAmounts FederalAmounts => new(
        PensionPlan.Cpp,
        FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Cpp, FederalIncomeTax.Form, "22215", Cpp.EnhancedDeduction),
        FederalContributionAmounts.BaseAmountStep(PensionPlan.Cpp, FederalIncomeTax.Form, "30800", Cpp.BaseAmount),
        FederalContributionAmounts.EiPremiumStep(FederalIncomeTax.Form, "31200", Ei.Premium),
        null);

    public ComputationTrace Trace => Cpp.Trace.Then(Ei.Trace);
}
