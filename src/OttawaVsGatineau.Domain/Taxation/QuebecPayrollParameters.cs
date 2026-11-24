namespace OttawaVsGatineau.Domain.Taxation;

// The payroll parameters of an employee in Quebec for one year: the Quebec Pension Plan and the Quebec parental insurance plan of
// data/<year>/quebec/payroll.json, and employment insurance at the rate in Quebec of data/<year>/federal/payroll.json
// ($.ei.maximumInsurableEarnings and $.ei.quebecEmployeeRate).
public sealed record QuebecPayrollParameters
{
    public QuebecPayrollParameters(int year, QppParameters qpp, QpipParameters qpip, EiParameters ei)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of payroll parameters is not between 2000 and 2099.");

        Year = year;
        Qpp = qpp ?? throw new DomainException($"The payroll parameters of {year} in Quebec need those of the QPP.");
        Qpip = qpip ?? throw new DomainException($"The payroll parameters of {year} in Quebec need those of the QPIP.");
        Ei = ei ?? throw new DomainException($"The payroll parameters of {year} in Quebec need those of EI at the rate in Quebec.");
    }

    public int Year { get; }

    public QppParameters Qpp { get; }

    public QpipParameters Qpip { get; }

    // Employment insurance at the rate of an employee in Quebec.
    public EiParameters Ei { get; }

    // The contributions to the QPP, the premium of EI then that of the QPIP of an employee in Quebec whose only income is this
    // employment income for the whole year: all of it is pensionable and insurable.
    public QuebecPayrollContributions ContributionsOn(Money employmentIncome) =>
        new(Qpp.ContributionsOn(employmentIncome), Ei.PremiumOn(employmentIncome), Qpip.PremiumOn(employmentIncome));
}
