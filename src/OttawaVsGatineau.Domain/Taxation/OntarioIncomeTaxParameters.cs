namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario income tax parameters of one year (data/<year>/ontario/income-tax.json): the brackets, the rate of the non-refundable
// credits, the basic personal amount, the surtax, the health premium, the tax reduction and the low-income tax credit (LIFT).
public sealed record OntarioIncomeTaxParameters
{
    public OntarioIncomeTaxParameters(
        int year,
        BracketSchedule brackets,
        Rate nonRefundableCreditRate,
        Money basicPersonalAmount,
        OntarioSurtax surtax,
        OntarioHealthPremium healthPremium,
        OntarioTaxReduction taxReduction,
        LowIncomeTaxCredit lowIncomeTaxCredit)
    {
        if (year is < 2000 or > 2099)
            throw new DomainException($"The year {year} of Ontario income tax parameters is not between 2000 and 2099.");
        if (basicPersonalAmount is null || basicPersonalAmount < Money.Zero)
            throw new DomainException($"The Ontario basic personal amount of {year}, {basicPersonalAmount}, is missing or negative.");

        Year = year;
        Brackets = brackets ?? throw new DomainException($"The Ontario income tax parameters of {year} need their brackets.");
        NonRefundableCreditRate = nonRefundableCreditRate
            ?? throw new DomainException($"The Ontario income tax parameters of {year} need the rate of the non-refundable credits.");
        BasicPersonalAmount = basicPersonalAmount;
        Surtax = surtax ?? throw new DomainException($"The Ontario income tax parameters of {year} need the surtax.");
        HealthPremium = healthPremium ?? throw new DomainException($"The Ontario income tax parameters of {year} need the health premium.");
        TaxReduction = taxReduction ?? throw new DomainException($"The Ontario income tax parameters of {year} need the tax reduction.");
        LowIncomeTaxCredit = lowIncomeTaxCredit
            ?? throw new DomainException($"The Ontario income tax parameters of {year} need the low-income tax credit.");
    }

    public int Year { get; }

    public BracketSchedule Brackets { get; }

    public Rate NonRefundableCreditRate { get; }

    public Money BasicPersonalAmount { get; }

    public OntarioSurtax Surtax { get; }

    public OntarioHealthPremium HealthPremium { get; }

    public OntarioTaxReduction TaxReduction { get; }

    public LowIncomeTaxCredit LowIncomeTaxCredit { get; }

    // The Ontario income tax of a person without spouse nor dependant whose federal income tax is this one, as the ON428 of 2025 and
    // its schedule ON428-A compute it: the tax on the federal taxable income by the brackets (part A); the basic personal amount, the
    // base CPP contributions (line 30800 of the T1) and the EI premium (31200) make the credit amounts (58800), at the rate of the
    // credits (58840, then 61500); the basic tax is the tax less the credits, never negative (part C, line 53); the surtax on it
    // (lines 66 to 68), then the tax reduction on the basic tax plus the surtax (lines 74 to 80); the low-income tax credit, the lesser
    // of its maximum and its rate of the employment income (line 10100), reduced on the federal net income (23600), the adjusted net
    // income without any other line, reduces what is left without making it negative (line 86); the health premium on the taxable
    // income is added last (line 89).
    public OntarioIncomeTax TaxOn(FederalIncomeTax federal)
    {
        if (federal is { OfACouple: true })
            throw new DomainException("The Ontario income tax of an adult of a couple needs its amount for a spouse and the adjusted net income of the family.");

        return Compute(federal, OntarioClaims.Alone);
    }

    // The Ontario income tax of an adult of a couple (task 2.8), whose federal income tax is that of an adult of a couple: its amount
    // for a spouse of line 58120 (CoupleParameters.OntarioSpouseAmounts), nil when the other adult claims it, and the amounts
    // transferred from the spouse of line 58640, nil, add to the credit amounts; the low-income tax credit is reduced on the higher of
    // the excess of its adjusted net income over the individual threshold and of the excess of the adjusted net income of the family
    // (part B, line 35: that of both spouses) over the family threshold (part B, lines 36 to 40).
    public OntarioIncomeTax TaxOn(FederalIncomeTax federal, Money spouseAmount, Money familyAdjustedNetIncome)
    {
        if (federal is { OfACouple: false })
            throw new DomainException("The Ontario income tax of an adult of a couple needs the federal income tax of an adult of a couple.");
        if (spouseAmount is null || familyAdjustedNetIncome is null)
            throw new DomainException("The Ontario income tax of an adult of a couple needs its amount for a spouse, even nil, and the adjusted net income of the family.");

        return Compute(federal!, new OntarioClaims(spouseAmount, familyAdjustedNetIncome, null, null));
    }

    // The Ontario income tax of an adult with what its household adds to its ON428 (task 2.14): those of an adult of a couple, whose
    // federal income tax is that of an adult of a couple, the amount for an eligible dependant of line 58160 of a parent without spouse,
    // added to the credit amounts, and the part of the tax reduction for the dependent children of the adult who claims it (line 75),
    // added to the basic amount of the reduction.
    public OntarioIncomeTax TaxOn(FederalIncomeTax federal, OntarioClaims claims)
    {
        if (claims is null)
            throw new DomainException("The Ontario income tax needs what the household adds to the ON428, Alone for a person alone without children.");
        if (federal is not null && federal.OfACouple != claims.OfACouple)
            throw new DomainException("The Ontario income tax of an adult of a couple needs the federal income tax of an adult of a couple, and that of a person without spouse that of a person without spouse.");

        return Compute(federal!, claims);
    }

    private OntarioIncomeTax Compute(FederalIncomeTax federal, OntarioClaims claims)
    {
        if (federal is null)
            throw new DomainException("The Ontario income tax needs the federal income tax of the same income.");
        var (spouseAmount, familyAdjustedNetIncome) = (claims.SpouseAmount, claims.FamilyAdjustedNetIncome);
        if (federal.Residence != Province.Ontario)
            throw new DomainException($"The Ontario income tax needs the federal income tax of a resident of Ontario, not of {federal.Residence}.");

        var taxableIncome = federal.TaxableIncome;
        var taxOnTaxableIncome = Brackets.TaxOn(taxableIncome);
        var nonRefundableCredits = NonRefundableCreditRate.Of(
            BasicPersonalAmount + (spouseAmount ?? Money.Zero) + (claims.EligibleDependantAmount ?? Money.Zero) + federal.PensionBaseAmount + federal.EiPremiumAmount);
        var basicTax = (taxOnTaxableIncome - nonRefundableCredits).AtLeastZero();
        var surtax = Surtax.On(basicTax);

        return new OntarioIncomeTax(
            federal.Contributions.Plan,
            taxOnTaxableIncome,
            BasicPersonalAmount,
            federal.PensionBaseAmount,
            federal.EiPremiumAmount,
            nonRefundableCredits,
            surtax,
            claims.DependantChildrenAmount is { } dependantChildrenAmount
                ? TaxReduction.For(basicTax + surtax, dependantChildrenAmount)
                : TaxReduction.For(basicTax + surtax),
            LowIncomeTaxCredit.MaximumFor(federal.EmploymentIncome),
            federal.NetIncome,
            familyAdjustedNetIncome is null
                ? LowIncomeTaxCredit.ReductionFor(federal.NetIncome)
                : LowIncomeTaxCredit.ReductionFor(federal.NetIncome, familyAdjustedNetIncome),
            HealthPremium.On(taxableIncome),
            spouseAmount,
            familyAdjustedNetIncome,
            claims.EligibleDependantAmount);
    }
}
