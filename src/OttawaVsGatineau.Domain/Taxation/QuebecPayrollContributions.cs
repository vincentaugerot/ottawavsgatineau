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

    public ComputationTrace Trace => Qpp.Trace.Then(Ei.Trace).Then(Qpip.Trace);
}
