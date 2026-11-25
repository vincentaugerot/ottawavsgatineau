namespace OttawaVsGatineau.Domain.Taxation;

// What an employer in Quebec reads to withhold the income tax of each pay of one year, never copied from the files of the income tax:
// the contributions to the QPP and the premiums of EI at the rate in Quebec and of the QPIP of the pay (data/<year>/quebec/payroll.json,
// data/<year>/federal/payroll.json), the federal income tax parameters with the Quebec abatement, their brackets with the constants of
// data/<year>/federal/withholding.json (T4127, option 1, for the employees in Quebec), and the Quebec income tax parameters, their
// brackets with the constants of data/<year>/quebec/withholding.json (TP-1015.F, part 2.1.1), task 2.5. PayWithholding.ByQuebecEmployer
// computes the withholdings.
public sealed record QuebecEmployerWithholdingParameters
{
    public QuebecEmployerWithholdingParameters(
        int year,
        QppParameters qpp,
        EiParameters ei,
        QpipParameters qpip,
        FederalIncomeTaxParameters federalIncomeTax,
        WithholdingBrackets federalBrackets,
        QuebecIncomeTaxParameters quebecIncomeTax,
        WithholdingBrackets quebecBrackets)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the withholdings of an employer in Quebec is not between 2000 and 2099.");
        Qpp = qpp ?? throw new DomainException($"The withholdings of an employer in Quebec of {year} need the parameters of the QPP.");
        Ei = ei ?? throw new DomainException($"The withholdings of an employer in Quebec of {year} need the parameters of EI.");
        Qpip = qpip ?? throw new DomainException($"The withholdings of an employer in Quebec of {year} need the parameters of the QPIP.");
        FederalIncomeTax = federalIncomeTax
            ?? throw new DomainException($"The withholdings of an employer in Quebec of {year} need the federal income tax parameters.");
        FederalBrackets = federalBrackets
            ?? throw new DomainException($"The withholdings of an employer in Quebec of {year} need the federal brackets of the withholdings.");
        QuebecIncomeTax = quebecIncomeTax
            ?? throw new DomainException($"The withholdings of an employer in Quebec of {year} need the Quebec income tax parameters.");
        QuebecBrackets = quebecBrackets
            ?? throw new DomainException($"The withholdings of an employer in Quebec of {year} need the Quebec brackets of the withholdings.");
        if (federalIncomeTax.Year != year || quebecIncomeTax.Year != year)
            throw new DomainException($"The income tax parameters of the withholdings of an employer in Quebec are not all of the year {year}.");
        if (federalBrackets.Brackets != federalIncomeTax.Brackets)
            throw new DomainException("The federal brackets of the withholdings are not those of the federal income tax.");
        if (quebecBrackets.Brackets != quebecIncomeTax.Brackets)
            throw new DomainException("The Quebec brackets of the withholdings are not those of the Quebec income tax.");

        Year = year;
    }

    public int Year { get; }

    public QppParameters Qpp { get; }

    // Employment insurance at the rate of an employee in Quebec.
    public EiParameters Ei { get; }

    public QpipParameters Qpip { get; }

    public FederalIncomeTaxParameters FederalIncomeTax { get; }

    public WithholdingBrackets FederalBrackets { get; }

    public QuebecIncomeTaxParameters QuebecIncomeTax { get; }

    public WithholdingBrackets QuebecBrackets { get; }
}
