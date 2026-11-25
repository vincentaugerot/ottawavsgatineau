namespace OttawaVsGatineau.Domain.Taxation;

// The payroll parameters of one year for a resident of Quebec whose employer is outside Quebec, the commuter of Gatineau (task 2.4,
// docs/research/navetteur.md): the employer withholds the CPP and EI at the rate outside Quebec (data/<year>/federal/payroll.json);
// the T1 (schedule 10) brings EI back to the rate in Quebec and computes the QPIP payable, the TP-1 (schedule R) collects that QPIP
// and deducts the enhanced contributions to the CPP (form LE-35), with the QPIP of data/<year>/quebec/payroll.json and the thresholds
// of data/<year>/federal/settlement.json and data/<year>/quebec/settlement.json.
public sealed record QuebecCommuterPayrollParameters
{
    public QuebecCommuterPayrollParameters(int year, CppParameters cpp, EiParameters ei, EiParameters quebecEi, QpipParameters qpip, QppQuebecTaxTreatment cppQuebecTaxTreatment, Money minimumInsurableEarnings, Money qpipMinimumWorkIncome)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the payroll parameters of a commuter is not between 2000 and 2099.");
        if (minimumInsurableEarnings is null || minimumInsurableEarnings < Money.Zero)
            throw new DomainException($"The insurable earnings under which EI is refunded, {minimumInsurableEarnings}, are missing or negative.");
        if (qpipMinimumWorkIncome is null || qpipMinimumWorkIncome < Money.Zero)
            throw new DomainException($"The work income under which no QPIP is payable, {qpipMinimumWorkIncome}, is missing or negative.");

        Year = year;
        Cpp = cpp ?? throw new DomainException($"The payroll parameters of a commuter of {year} need those of the CPP.");
        Ei = ei ?? throw new DomainException($"The payroll parameters of a commuter of {year} need those of EI outside Quebec.");
        QuebecEi = quebecEi ?? throw new DomainException($"The payroll parameters of a commuter of {year} need those of EI in Quebec.");
        if (quebecEi.MaximumInsurableEarnings != ei.MaximumInsurableEarnings)
            throw new DomainException($"The maximum insurable earnings of EI in Quebec, {quebecEi.MaximumInsurableEarnings}, are not those outside Quebec, {ei.MaximumInsurableEarnings}.");
        Qpip = qpip ?? throw new DomainException($"The payroll parameters of a commuter of {year} need those of the QPIP.");
        CppQuebecTaxTreatment = cppQuebecTaxTreatment
            ?? throw new DomainException($"The payroll parameters of a commuter of {year} need the Quebec tax treatment of the CPP.");
        MinimumInsurableEarnings = minimumInsurableEarnings;
        QpipMinimumWorkIncome = qpipMinimumWorkIncome;
    }

    public int Year { get; }

    public CppParameters Cpp { get; }

    // EI at the rate outside Quebec, withheld by the employer.
    public EiParameters Ei { get; }

    // EI at the rate in Quebec, that the resident of Quebec owes (schedule 10, part C, line 20).
    public EiParameters QuebecEi { get; }

    public QpipParameters Qpip { get; }

    // The deduction of the enhanced contributions to the CPP on the TP-1 (LE-35), with the rates of $.cpp.quebecTaxTreatment.
    public QppQuebecTaxTreatment CppQuebecTaxTreatment { get; }

    // The insurable earnings at or under which every EI premium is refunded (schedule 10, part C; guide 5000-G, line 31200).
    public Money MinimumInsurableEarnings { get; }

    // The work income under which no QPIP is payable (schedule R).
    public Money QpipMinimumWorkIncome { get; }

    // The contributions of a commuter whose only income is this employment income for the whole year: the CPP and EI withheld outside
    // Quebec, EI at the rate in Quebec that the T1 keeps, and the QPIP payable on the employment income.
    public QuebecCommuterContributions ContributionsOn(Money employmentIncome)
    {
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income, {employmentIncome}, is missing or negative.");

        var ei = Ei.PremiumOn(employmentIncome);
        var quebecRatePremium = ei.InsurableEarnings <= MinimumInsurableEarnings ? Money.Zero : QuebecEi.PremiumOn(employmentIncome).Premium;
        var qpip = Qpip.PremiumOn(employmentIncome);
        var qpipPayable = employmentIncome < QpipMinimumWorkIncome ? new QpipPremium(qpip.InsurableEarnings, Money.Zero, qpip.FederalCreditShare) : qpip;

        return new QuebecCommuterContributions(Cpp.ContributionsOn(employmentIncome), ei, quebecRatePremium, qpipPayable, CppQuebecTaxTreatment);
    }
}
