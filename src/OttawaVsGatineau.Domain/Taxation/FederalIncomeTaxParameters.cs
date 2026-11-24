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
    // contributions withheld on it, as the T1 computes it: the deduction of the enhanced CPP contributions (line 22215) gives the net
    // income (23600), which is also the taxable income (26000) without any deduction of step 4; the tax on it by the brackets (part A,
    // then 40400); the basic personal amount for the net income (30000), the base CPP contributions (30800), the EI premium (31200)
    // and the Canada employment amount (31260) make the credit amounts (33500), at the rate of the credits (33800, then 35000); the
    // basic federal tax (42900) is the tax less the credits, never negative, and the net federal tax (42000) the same, without any
    // other credit.
    public FederalIncomeTax TaxOn(Money employmentIncome, PayrollContributions contributions)
    {
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income, {employmentIncome}, is missing or negative.");
        if (contributions is null)
            throw new DomainException("The federal income tax needs the payroll contributions of the employment income.");

        var cppEnhancedDeduction = contributions.Cpp.EnhancedDeduction;
        if (cppEnhancedDeduction > employmentIncome)
            throw new DomainException($"The deduction of the enhanced CPP contributions, {cppEnhancedDeduction}, is above the employment income, {employmentIncome}.");

        var netIncome = employmentIncome - cppEnhancedDeduction;
        var basicPersonalAmount = BasicPersonalAmount.For(netIncome);
        var cppBaseAmount = contributions.Cpp.BaseAmount;
        var eiPremiumAmount = contributions.Ei.Premium;
        var canadaEmploymentAmount = Money.Min(CanadaEmploymentAmount, employmentIncome);

        return new FederalIncomeTax(
            employmentIncome,
            cppEnhancedDeduction,
            Brackets.TaxOn(netIncome),
            basicPersonalAmount,
            BasicPersonalAmount.IsReducedFor(netIncome),
            cppBaseAmount,
            eiPremiumAmount,
            canadaEmploymentAmount,
            NonRefundableCreditRate.Of(basicPersonalAmount + cppBaseAmount + eiPremiumAmount + canadaEmploymentAmount));
    }

    // The federal income tax of a resident of Quebec whose only income is this employment income for the whole year, with these
    // contributions withheld on it, as the T1 of a resident of Quebec (5005-R) computes it: the deduction of the enhanced QPP
    // contributions (line 22215, schedule 8 of Quebec) gives the net income (23600), which is also the taxable income (26000); the tax
    // on it by the brackets (part A, then 40400); the basic personal amount for the net income (30000), the base QPP contributions
    // (30800), the EI premium (31200), the QPIP premium (31205) and the Canada employment amount (31260) make the credit amounts
    // (33500), at the rate of the credits (33800, then 35000); the basic federal tax (42900) and the net federal tax (42000) as outside
    // Quebec; the refundable Quebec abatement (44000), the rate of the abatement of the basic federal tax.
    public QuebecResidentFederalIncomeTax TaxOnQuebecResident(Money employmentIncome, QuebecPayrollContributions contributions)
    {
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income, {employmentIncome}, is missing or negative.");
        if (contributions is null)
            throw new DomainException("The federal income tax needs the payroll contributions of the employment income.");

        var qppEnhancedDeduction = contributions.Qpp.FederalEnhancedDeduction;
        if (qppEnhancedDeduction > employmentIncome)
            throw new DomainException($"The deduction of the enhanced QPP contributions, {qppEnhancedDeduction}, is above the employment income, {employmentIncome}.");

        var netIncome = employmentIncome - qppEnhancedDeduction;
        var basicPersonalAmount = BasicPersonalAmount.For(netIncome);
        var qppBaseAmount = contributions.Qpp.FederalBaseAmount;
        var eiPremiumAmount = contributions.Ei.Premium;
        var qpipPremiumAmount = contributions.Qpip.FederalCreditAmount;
        var canadaEmploymentAmount = Money.Min(CanadaEmploymentAmount, employmentIncome);
        var taxOnTaxableIncome = Brackets.TaxOn(netIncome);
        var nonRefundableCredits =
            NonRefundableCreditRate.Of(basicPersonalAmount + qppBaseAmount + eiPremiumAmount + qpipPremiumAmount + canadaEmploymentAmount);

        return new QuebecResidentFederalIncomeTax(
            employmentIncome,
            qppEnhancedDeduction,
            taxOnTaxableIncome,
            basicPersonalAmount,
            BasicPersonalAmount.IsReducedFor(netIncome),
            qppBaseAmount,
            eiPremiumAmount,
            qpipPremiumAmount,
            canadaEmploymentAmount,
            nonRefundableCredits,
            QuebecAbatementRate.Of((taxOnTaxableIncome - nonRefundableCredits).AtLeastZero()));
    }
}
