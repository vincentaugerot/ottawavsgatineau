namespace OttawaVsGatineau.Domain.Taxation;

// The parameters of the employee premium to employment insurance for one year (data/<year>/federal/payroll.json, $.ei): the
// maximum insurable earnings and the rate of the employee, outside Quebec ($.ei.employeeRate) or in Quebec ($.ei.quebecEmployeeRate).
public sealed record EiParameters
{
    public EiParameters(Money maximumInsurableEarnings, Rate employeeRate)
    {
        if (maximumInsurableEarnings is null || maximumInsurableEarnings <= Money.Zero)
            throw new DomainException($"The maximum insurable earnings of EI, {maximumInsurableEarnings}, are missing or not positive.");

        MaximumInsurableEarnings = maximumInsurableEarnings;
        EmployeeRate = employeeRate ?? throw new DomainException("The parameters of EI need the rate of the employee.");
    }

    public Money MaximumInsurableEarnings { get; }

    public Rate EmployeeRate { get; }

    // The premium of an employee with these insurable earnings for a whole year: the earnings up to the maximum (box 24 of the T4)
    // at the rate of the employee (box 18 of the T4, line 31200 of the T1).
    public EiPremium PremiumOn(Money insurableEarnings)
    {
        if (insurableEarnings is null || insurableEarnings < Money.Zero)
            throw new DomainException($"The insurable earnings of EI, {insurableEarnings}, are missing or negative.");

        var earnings = Money.Min(insurableEarnings, MaximumInsurableEarnings);
        return new EiPremium(earnings, EmployeeRate.Of(earnings));
    }
}
