namespace OttawaVsGatineau.Domain.Taxation;

// The federal income tax parameters of one year (data/<year>/federal/income-tax.json): the brackets, the rate of the non-refundable
// credits, the basic personal amount, the maximum of the Canada employment amount and the rate of the refundable Quebec abatement.
public sealed record FederalIncomeTaxParameters
{
    public FederalIncomeTaxParameters(
        int year,
        BracketSchedule brackets,
        Rate nonRefundableCreditRate,
        BasicPersonalAmount basicPersonalAmount,
        Money canadaEmploymentAmount,
        Rate quebecAbatementRate)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of federal income tax parameters is not between 2000 and 2099.");
        if (canadaEmploymentAmount is null || canadaEmploymentAmount < Money.Zero)
            throw new DomainException($"The Canada employment amount of {year}, {canadaEmploymentAmount}, is missing or negative.");

        Year = year;
        Brackets = brackets ?? throw new DomainException($"The federal income tax parameters of {year} need their brackets.");
        NonRefundableCreditRate = nonRefundableCreditRate
            ?? throw new DomainException($"The federal income tax parameters of {year} need the rate of the non-refundable credits.");
        BasicPersonalAmount = basicPersonalAmount
            ?? throw new DomainException($"The federal income tax parameters of {year} need the basic personal amount.");
        CanadaEmploymentAmount = canadaEmploymentAmount;
        QuebecAbatementRate = quebecAbatementRate
            ?? throw new DomainException($"The federal income tax parameters of {year} need the rate of the Quebec abatement.");
    }

    public int Year { get; }

    public BracketSchedule Brackets { get; }

    public Rate NonRefundableCreditRate { get; }

    public BasicPersonalAmount BasicPersonalAmount { get; }

    // The maximum of the Canada employment amount, limited to the employment income (T4127, page 16, formula K4).
    public Money CanadaEmploymentAmount { get; }

    // The share of the basic federal tax of a resident of Quebec that the refundable Quebec abatement gives back (T1, line 44000;
    // T4127, page 16, formula T1 of the employees in Quebec).
    public Rate QuebecAbatementRate { get; }

    // The federal income tax of a resident outside Quebec whose only income is this employment income for the whole year, with these
    // contributions of an employee outside Quebec withheld on it (schedule 8 of the T1).
    public FederalIncomeTax TaxOn(Money employmentIncome, PayrollContributions contributions) =>
        TaxOn(employmentIncome, contributions?.FederalAmounts!);

    // The federal income tax of a resident outside Quebec whose only income is this employment income for the whole year, on the amounts
    // that the T1 takes from its payroll contributions, whatever the province of employment (task 2.4).
    public FederalIncomeTax TaxOn(Money employmentIncome, FederalContributionAmounts contributions) =>
        Compute(Province.Ontario, employmentIncome, contributions, FederalClaims.Alone);

    // The same federal income tax of an adult of a couple resident outside Quebec (task 2.8), with its amount for a spouse of line 30300
    // (CoupleParameters.FederalSpouseAmounts), nil when the other adult claims it.
    public FederalIncomeTax TaxOn(Money employmentIncome, FederalContributionAmounts contributions, Money spouseAmount) =>
        Compute(Province.Ontario, employmentIncome, contributions, OfACouple(spouseAmount));

    // The same federal income tax of an adult resident outside Quebec with what its household adds to its return (task 2.14): the amount
    // for a spouse of an adult of a couple, the deduction for child care expenses of the adult who claims it and the amount for an
    // eligible dependant of a parent without spouse.
    public FederalIncomeTax TaxOn(Money employmentIncome, FederalContributionAmounts contributions, FederalClaims claims) =>
        Compute(Province.Ontario, employmentIncome, contributions, claims);

    // The federal income tax of a resident of Quebec whose only income is this employment income for the whole year, with these
    // contributions of an employee in Quebec withheld on it (schedule 8 of Quebec, 5005-S8).
    public QuebecResidentFederalIncomeTax TaxOnQuebecResident(Money employmentIncome, QuebecPayrollContributions contributions) =>
        TaxOnQuebecResident(employmentIncome, contributions?.FederalAmounts!);

    // The federal income tax of a resident of Quebec whose only income is this employment income for the whole year, on the amounts that
    // the T1 of a resident of Quebec (5005-R) takes from its payroll contributions, whatever the province of employment: the tax of
    // the T1, then the refundable Quebec abatement (44000), the rate of the abatement of the basic federal tax.
    public QuebecResidentFederalIncomeTax TaxOnQuebecResident(Money employmentIncome, FederalContributionAmounts contributions) =>
        Abated(Compute(Province.Quebec, employmentIncome, contributions, FederalClaims.Alone));

    // The same federal income tax of an adult of a couple resident of Quebec (task 2.8), with its amount for a spouse of line 30300,
    // nil when the other adult claims it.
    public QuebecResidentFederalIncomeTax TaxOnQuebecResident(Money employmentIncome, FederalContributionAmounts contributions, Money spouseAmount) =>
        Abated(Compute(Province.Quebec, employmentIncome, contributions, OfACouple(spouseAmount)));

    // The same federal income tax of an adult resident of Quebec with what its household adds to its return (task 2.14).
    public QuebecResidentFederalIncomeTax TaxOnQuebecResident(Money employmentIncome, FederalContributionAmounts contributions, FederalClaims claims) =>
        Abated(Compute(Province.Quebec, employmentIncome, contributions, claims));

    private static FederalClaims OfACouple(Money spouseAmount) =>
        new(spouseAmount ?? throw new DomainException("The federal income tax of an adult of a couple needs its amount for a spouse, even nil."), null, null);

    private QuebecResidentFederalIncomeTax Abated(FederalIncomeTax federal) => new(federal, QuebecAbatementRate.Of(federal.BasicTax));

    // The federal income tax of the T1 of the province of residence, as it computes it, once for every situation: the deduction of the
    // enhanced contributions (line 22215) gives the net income (23600), which is also the taxable income (26000) without any deduction
    // of step 4; the tax on it by the brackets (part A, then 40400); the basic personal amount for the net income (30000), the base
    // contributions (30800), the EI premium (31200), for a resident of Quebec the QPIP premium (31205 or 31210), and the Canada
    // employment amount (31260) make the credit amounts (33500), at the rate of the credits (33800, then 35000); the basic federal tax
    // (42900) is the tax less the credits, never negative, and the net federal tax (42000) the same, without any other credit. An adult
    // of a couple adds its amount for a spouse (30300) and the amounts transferred from its spouse (32600, nil) to the credit amounts.
    // The adult of a family who claims the deduction for child care expenses (21400) subtracts it from the net income, before the basic
    // personal amount and the brackets read it, and a parent without spouse adds its amount for an eligible dependant (30400).
    private FederalIncomeTax Compute(Province residence, Money employmentIncome, FederalContributionAmounts contributions, FederalClaims claims)
    {
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income, {employmentIncome}, is missing or negative.");
        if (contributions is null)
            throw new DomainException("The federal income tax needs the payroll contributions of the employment income.");

        if (claims is null)
            throw new DomainException("The federal income tax needs what the household adds to the return, Alone for a person alone without children.");

        var enhancedDeduction = contributions.EnhancedDeduction.Amount;
        if (enhancedDeduction > employmentIncome)
            throw new DomainException($"The deduction of the enhanced contributions, {enhancedDeduction}, is above the employment income, {employmentIncome}.");

        var deductions = (claims.ChildcareExpenseDeduction ?? Money.Zero) + enhancedDeduction;
        if (deductions > employmentIncome)
            throw new DomainException($"The deductions, {deductions}, are above the employment income, {employmentIncome}.");

        var netIncome = employmentIncome - deductions;
        var basicPersonalAmount = BasicPersonalAmount.For(netIncome);
        var canadaEmploymentAmount = Money.Min(CanadaEmploymentAmount, employmentIncome);

        return new FederalIncomeTax(
            residence,
            employmentIncome,
            contributions,
            Brackets.TaxOn(netIncome),
            basicPersonalAmount,
            BasicPersonalAmount.IsReducedFor(netIncome),
            canadaEmploymentAmount,
            NonRefundableCreditRate.Of(
                basicPersonalAmount + (claims.SpouseAmount ?? Money.Zero) + (claims.EligibleDependantAmount ?? Money.Zero) + contributions.CreditAmounts + canadaEmploymentAmount),
            claims.SpouseAmount,
            claims.ChildcareExpenseDeduction,
            claims.EligibleDependantAmount);
    }
}
