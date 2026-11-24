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

    public ComputationTrace Trace => Cpp.Trace.Then(Ei.Trace);
}
