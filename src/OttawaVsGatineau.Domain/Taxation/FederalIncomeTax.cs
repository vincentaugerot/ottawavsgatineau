namespace OttawaVsGatineau.Domain.Taxation;

// The federal income tax of a resident outside Quebec for one year, from FederalIncomeTaxParameters.TaxOn: each amount of the T1 it
// goes through, and their trace under the line identifiers of the reference cases (data/reference-cases/README.md).
public sealed record FederalIncomeTax
{
    public const string EmploymentIncomeLine = "federal.employment-income";
    public const string CppEnhancedDeductionLine = "federal.cpp-enhanced-deduction";
    public const string NetIncomeLine = "federal.net-income";
    public const string TaxableIncomeLine = "federal.taxable-income";
    public const string TaxOnTaxableIncomeLine = "federal.tax-on-taxable-income";
    public const string BasicPersonalAmountLine = "federal.basic-personal-amount";
    public const string CppBaseAmountLine = "federal.cpp-base-amount";
    public const string EiPremiumAmountLine = "federal.ei-premium-amount";
    public const string CanadaEmploymentAmountLine = "federal.canada-employment-amount";
    public const string CreditAmountsLine = "federal.credit-amounts";
    public const string NonRefundableCreditsLine = "federal.non-refundable-credits";
    public const string BasicTaxLine = "federal.basic-tax";
    public const string NetTaxLine = "federal.net-tax";

    public const string Form = "t1";

    public const string WorksheetForm = "t1-federal-worksheet";

    public FederalIncomeTax(
        Money employmentIncome,
        Money cppEnhancedDeduction,
        Money taxOnTaxableIncome,
        Money basicPersonalAmount,
        bool basicPersonalAmountReduced,
        Money cppBaseAmount,
        Money eiPremiumAmount,
        Money canadaEmploymentAmount,
        Money nonRefundableCredits)
    {
        foreach (var (name, amount) in new[]
        {
            ("employment income", employmentIncome),
            ("deduction of the enhanced CPP contributions", cppEnhancedDeduction),
            ("tax on the taxable income", taxOnTaxableIncome),
            ("basic personal amount", basicPersonalAmount),
            ("base CPP contributions", cppBaseAmount),
            ("EI premium", eiPremiumAmount),
            ("Canada employment amount", canadaEmploymentAmount),
            ("non-refundable credits", nonRefundableCredits),
        })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {name} of the federal income tax, {amount}, is missing or negative.");
        }

        if (cppEnhancedDeduction > employmentIncome)
            throw new DomainException($"The deduction of the enhanced CPP contributions, {cppEnhancedDeduction}, is above the employment income, {employmentIncome}.");
        if (canadaEmploymentAmount > employmentIncome)
            throw new DomainException($"The Canada employment amount, {canadaEmploymentAmount}, is above the employment income, {employmentIncome}.");

        EmploymentIncome = employmentIncome;
        CppEnhancedDeduction = cppEnhancedDeduction;
        TaxOnTaxableIncome = taxOnTaxableIncome;
        BasicPersonalAmount = basicPersonalAmount;
        BasicPersonalAmountReduced = basicPersonalAmountReduced;
        CppBaseAmount = cppBaseAmount;
        EiPremiumAmount = eiPremiumAmount;
        CanadaEmploymentAmount = canadaEmploymentAmount;
        NonRefundableCredits = nonRefundableCredits;
    }

    // Line 10100.
    public Money EmploymentIncome { get; }

    // Line 22215.
    public Money CppEnhancedDeduction { get; }

    // Line 23600: the employment income less the deduction, without any other.
    public Money NetIncome => EmploymentIncome - CppEnhancedDeduction;

    // Line 26000: the net income, without any deduction of step 4.
    public Money TaxableIncome => NetIncome;

    // Part A, then line 40400.
    public Money TaxOnTaxableIncome { get; }

    // Line 30000.
    public Money BasicPersonalAmount { get; }

    // Whether the basic personal amount is reduced for the net income, computed by the federal worksheet (line 30000, lines 1 to 11).
    public bool BasicPersonalAmountReduced { get; }

    // Line 30800.
    public Money CppBaseAmount { get; }

    // Line 31200.
    public Money EiPremiumAmount { get; }

    // Line 31260.
    public Money CanadaEmploymentAmount { get; }

    // Line 33500.
    public Money CreditAmounts => BasicPersonalAmount + CppBaseAmount + EiPremiumAmount + CanadaEmploymentAmount;

    // Line 33800, then 35000.
    public Money NonRefundableCredits { get; }

    // Line 42900: the tax less the credits, never negative.
    public Money BasicTax => (TaxOnTaxableIncome - NonRefundableCredits).AtLeastZero();

    // Line 42000: the basic federal tax, without any credit of lines 40500 to 41800.
    public Money NetTax => BasicTax;

    public ComputationTrace Trace => new(
    [
        new(EmploymentIncomeLine, "Revenus d'emploi", Form, "10100", EmploymentIncome),
        new(CppEnhancedDeductionLine, "Déduction pour les cotisations bonifiées au RPC", Form, "22215", CppEnhancedDeduction),
        new(NetIncomeLine, "Revenu net", Form, "23600", NetIncome),
        new(TaxableIncomeLine, "Revenu imposable", Form, "26000", TaxableIncome),
        new(TaxOnTaxableIncomeLine, "Impôt fédéral sur le revenu imposable", Form, "étape 5, partie A, ligne 76 (puis 40400)", TaxOnTaxableIncome),
        BasicPersonalAmountReduced
            ? new(BasicPersonalAmountLine, "Montant personnel de base", WorksheetForm, "ligne 30000, lignes 1 à 11 (puis T1, 30000)", BasicPersonalAmount)
            : new(BasicPersonalAmountLine, "Montant personnel de base", Form, "30000", BasicPersonalAmount),
        new(CppBaseAmountLine, "Cotisations de base au RPC pour les revenus d'emploi", Form, "30800", CppBaseAmount),
        new(EiPremiumAmountLine, "Cotisations à l'assurance-emploi", Form, "31200", EiPremiumAmount),
        new(CanadaEmploymentAmountLine, "Montant canadien pour emploi", Form, "31260", CanadaEmploymentAmount),
        new(CreditAmountsLine, "Total des montants des crédits non remboursables", Form, "33500", CreditAmounts),
        new(NonRefundableCreditsLine, "Crédits d'impôt non remboursables fédéraux", Form, "33800 (puis 35000)", NonRefundableCredits),
        new(BasicTaxLine, "Impôt fédéral de base", Form, "42900", BasicTax),
        new(NetTaxLine, "Impôt fédéral net", Form, "42000", NetTax),
    ]);
}
