namespace OttawaVsGatineau.Domain.Taxation;

// What an employer in Ontario reads to withhold the income tax of each pay of one year (T4127, option 1, steps 1 to 6), never copied
// from the files of the income tax: the contributions to the CPP and the premium of EI of the pay (data/<year>/federal/payroll.json),
// the federal income tax parameters, their brackets with the constants of data/<year>/federal/withholding.json, and the Ontario income
// tax parameters, their brackets with the constants of data/<year>/ontario/withholding.json (task 2.5). PayWithholding.ByOntarioEmployer
// computes the withholdings.
public sealed record OntarioEmployerWithholdingParameters
{
    public OntarioEmployerWithholdingParameters(
        int year,
        CppParameters cpp,
        EiParameters ei,
        FederalIncomeTaxParameters federalIncomeTax,
        WithholdingBrackets federalBrackets,
        OntarioIncomeTaxParameters ontarioIncomeTax,
        WithholdingBrackets ontarioBrackets)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of the withholdings of an employer in Ontario is not between 2000 and 2099.");
        Cpp = cpp ?? throw new DomainException($"The withholdings of an employer in Ontario of {year} need the parameters of the CPP.");
        Ei = ei ?? throw new DomainException($"The withholdings of an employer in Ontario of {year} need the parameters of EI.");
        FederalIncomeTax = federalIncomeTax
            ?? throw new DomainException($"The withholdings of an employer in Ontario of {year} need the federal income tax parameters.");
        FederalBrackets = federalBrackets
            ?? throw new DomainException($"The withholdings of an employer in Ontario of {year} need the federal brackets of the withholdings.");
        OntarioIncomeTax = ontarioIncomeTax
            ?? throw new DomainException($"The withholdings of an employer in Ontario of {year} need the Ontario income tax parameters.");
        OntarioBrackets = ontarioBrackets
            ?? throw new DomainException($"The withholdings of an employer in Ontario of {year} need the Ontario brackets of the withholdings.");
        if (federalIncomeTax.Year != year || ontarioIncomeTax.Year != year)
            throw new DomainException($"The income tax parameters of the withholdings of an employer in Ontario are not all of the year {year}.");
        if (federalBrackets.Brackets != federalIncomeTax.Brackets)
            throw new DomainException("The federal brackets of the withholdings are not those of the federal income tax.");
        if (ontarioBrackets.Brackets != ontarioIncomeTax.Brackets)
            throw new DomainException("The Ontario brackets of the withholdings are not those of the Ontario income tax.");

        Year = year;
    }

    public int Year { get; }

    public CppParameters Cpp { get; }

    // Employment insurance at the rate of an employee outside Quebec.
    public EiParameters Ei { get; }

    public FederalIncomeTaxParameters FederalIncomeTax { get; }

    public WithholdingBrackets FederalBrackets { get; }

    public OntarioIncomeTaxParameters OntarioIncomeTax { get; }

    public WithholdingBrackets OntarioBrackets { get; }
}
