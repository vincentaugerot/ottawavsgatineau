namespace OttawaVsGatineau.Domain.Taxation;

// The payroll parameters of one year for a resident outside Quebec whose employer is in Quebec, the reverse case of Ottawa (task 2.4,
// docs/research/navetteur.md, section 3): the employer withholds the QPP, EI at the rate in Quebec and the QPIP
// (data/<year>/quebec/payroll.json and data/<year>/federal/payroll.json); the T1 reconciles EI and the QPIP together on the T2204,
// against EI at the rate outside Quebec, with the threshold of data/<year>/federal/settlement.json.
public sealed record OntarioCommuterPayrollParameters
{
    public OntarioCommuterPayrollParameters(int year, QppParameters qpp, EiParameters ei, QpipParameters qpip, EiParameters outsideQuebecEi, Money minimumInsurableEarnings)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the payroll parameters of the reverse case is not between 2000 and 2099.");
        if (minimumInsurableEarnings is null || minimumInsurableEarnings < Money.Zero)
            throw new DomainException($"The insurable earnings under which EI is refunded, {minimumInsurableEarnings}, are missing or negative.");

        Year = year;
        Qpp = qpp ?? throw new DomainException($"The payroll parameters of the reverse case of {year} need those of the QPP.");
        Ei = ei ?? throw new DomainException($"The payroll parameters of the reverse case of {year} need those of EI in Quebec.");
        Qpip = qpip ?? throw new DomainException($"The payroll parameters of the reverse case of {year} need those of the QPIP.");
        OutsideQuebecEi = outsideQuebecEi
            ?? throw new DomainException($"The payroll parameters of the reverse case of {year} need those of EI outside Quebec.");
        if (outsideQuebecEi.MaximumInsurableEarnings != ei.MaximumInsurableEarnings)
            throw new DomainException($"The maximum insurable earnings of EI outside Quebec, {outsideQuebecEi.MaximumInsurableEarnings}, are not those in Quebec, {ei.MaximumInsurableEarnings}.");
        MinimumInsurableEarnings = minimumInsurableEarnings;
    }

    public int Year { get; }

    public QppParameters Qpp { get; }

    // EI at the rate in Quebec, withheld by the employer.
    public EiParameters Ei { get; }

    public QpipParameters Qpip { get; }

    // EI at the rate outside Quebec, that the resident outside Quebec owes (T2204, line 10).
    public EiParameters OutsideQuebecEi { get; }

    // The insurable earnings that the T2204 subtracts at line 7, the threshold of every EI premium.
    public Money MinimumInsurableEarnings { get; }

    // The contributions of the reverse case whose only income is this employment income for the whole year: the QPP, EI and the QPIP
    // withheld in Quebec, and what the T2204 compares them to.
    public OntarioCommuterContributions ContributionsOn(Money employmentIncome)
    {
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income, {employmentIncome}, is missing or negative.");

        var ei = Ei.PremiumOn(employmentIncome);
        return new OntarioCommuterContributions(
            Qpp.ContributionsOn(employmentIncome),
            ei,
            Qpip.PremiumOn(employmentIncome),
            OutsideQuebecEi.PremiumOn(employmentIncome).Premium,
            (ei.InsurableEarnings - MinimumInsurableEarnings).AtLeastZero());
    }
}
