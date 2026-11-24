namespace OttawaVsGatineau.Domain.Taxation;

// The parameters of the employee premium to the Quebec parental insurance plan for one year (data/<year>/quebec/payroll.json, $.qpip):
// the maximum insurable earnings and the rate of the employee, and the share of the premium that the federal income tax credits
// ($.qpip.federalTaxTreatment.creditShare, line 31205 of the T1).
public sealed record QpipParameters
{
    public QpipParameters(Money maximumInsurableEarnings, Rate employeeRate, Rate federalCreditShare)
    {
        if (maximumInsurableEarnings is null || maximumInsurableEarnings <= Money.Zero)
            throw new DomainException($"The maximum insurable earnings of the QPIP, {maximumInsurableEarnings}, are missing or not positive.");

        MaximumInsurableEarnings = maximumInsurableEarnings;
        EmployeeRate = employeeRate ?? throw new DomainException("The parameters of the QPIP need the rate of the employee.");
        FederalCreditShare = federalCreditShare
            ?? throw new DomainException("The parameters of the QPIP need the share of the premium that the federal income tax credits.");
    }

    public Money MaximumInsurableEarnings { get; }

    public Rate EmployeeRate { get; }

    public Rate FederalCreditShare { get; }

    // The premium of an employee with these insurable earnings for a whole year: the earnings up to the maximum (box 56 of the T4)
    // at the rate of the employee (box 55 of the T4, line 31205 of the T1, line 97 of the TP-1).
    public QpipPremium PremiumOn(Money insurableEarnings)
    {
        if (insurableEarnings is null || insurableEarnings < Money.Zero)
            throw new DomainException($"The insurable earnings of the QPIP, {insurableEarnings}, are missing or negative.");

        var earnings = Money.Min(insurableEarnings, MaximumInsurableEarnings);
        return new QpipPremium(earnings, EmployeeRate.Of(earnings), FederalCreditShare);
    }
}
