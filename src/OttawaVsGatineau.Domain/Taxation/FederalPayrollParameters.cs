namespace OttawaVsGatineau.Domain.Taxation;

// The payroll parameters of data/<year>/federal/payroll.json for an employee outside Quebec: the Canada Pension Plan and
// employment insurance at the rate outside Quebec.
public sealed record FederalPayrollParameters
{
    public FederalPayrollParameters(int year, CppParameters cpp, EiParameters ei)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of payroll parameters is not between 2000 and 2099.");

        Year = year;
        Cpp = cpp ?? throw new DomainException($"The payroll parameters of {year} need those of the CPP.");
        Ei = ei ?? throw new DomainException($"The payroll parameters of {year} need those of EI.");
    }

    public int Year { get; }

    public CppParameters Cpp { get; }

    public EiParameters Ei { get; }

    // The contributions to the CPP then the premium of EI of an employee outside Quebec whose only income is this employment income
    // for the whole year: all of it is pensionable and insurable.
    public PayrollContributions ContributionsOn(Money employmentIncome) =>
        new(Cpp.ContributionsOn(employmentIncome), Ei.PremiumOn(employmentIncome));
}
