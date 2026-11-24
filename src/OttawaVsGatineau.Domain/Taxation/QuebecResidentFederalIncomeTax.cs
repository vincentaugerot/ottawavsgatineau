namespace OttawaVsGatineau.Domain.Taxation;

// The federal income tax of a resident of Quebec for one year, from FederalIncomeTaxParameters.TaxOnQuebecResident: each amount of the
// T1 of a resident of Quebec (5005-R) it goes through, the refundable Quebec abatement, and their trace under the line identifiers of
// the reference cases (data/reference-cases/README.md). The same calculation as FederalIncomeTax outside Quebec, with the QPP in place
// of the CPP, the QPIP premium among the credits and the abatement.
public sealed record QuebecResidentFederalIncomeTax
{
    public const string EmploymentIncomeLine = FederalIncomeTax.EmploymentIncomeLine;
    public const string QppEnhancedDeductionLine = "federal.qpp-enhanced-deduction";
    public const string NetIncomeLine = FederalIncomeTax.NetIncomeLine;
    public const string TaxableIncomeLine = FederalIncomeTax.TaxableIncomeLine;
    public const string TaxOnTaxableIncomeLine = FederalIncomeTax.TaxOnTaxableIncomeLine;
    public const string BasicPersonalAmountLine = FederalIncomeTax.BasicPersonalAmountLine;
    public const string QppBaseAmountLine = "federal.qpp-base-amount";
    public const string EiPremiumAmountLine = FederalIncomeTax.EiPremiumAmountLine;
    public const string QpipPremiumAmountLine = "federal.qpip-premium-amount";
    public const string CanadaEmploymentAmountLine = FederalIncomeTax.CanadaEmploymentAmountLine;
    public const string CreditAmountsLine = FederalIncomeTax.CreditAmountsLine;
    public const string NonRefundableCreditsLine = FederalIncomeTax.NonRefundableCreditsLine;
    public const string BasicTaxLine = FederalIncomeTax.BasicTaxLine;
    public const string NetTaxLine = FederalIncomeTax.NetTaxLine;
    public const string QuebecAbatementLine = "federal.quebec-abatement";

    public const string Form = FederalIncomeTax.Form;

    public const string WorksheetForm = FederalIncomeTax.WorksheetForm;

    // Schedule 8 of the T1 of a resident of Quebec (5005-S8), whose part 2b gives the lines 22215 and 30800.
    public const string QppForm = QppContributions.Form;

    public QuebecResidentFederalIncomeTax(
        Money employmentIncome,
        Money qppEnhancedDeduction,
        Money taxOnTaxableIncome,
        Money basicPersonalAmount,
        bool basicPersonalAmountReduced,
        Money qppBaseAmount,
        Money eiPremiumAmount,
        Money qpipPremiumAmount,
        Money canadaEmploymentAmount,
        Money nonRefundableCredits,
        Money quebecAbatement)
    {
        foreach (var (name, amount) in new[]
        {
            ("employment income", employmentIncome),
            ("deduction of the enhanced QPP contributions", qppEnhancedDeduction),
            ("tax on the taxable income", taxOnTaxableIncome),
            ("basic personal amount", basicPersonalAmount),
            ("base QPP contributions", qppBaseAmount),
            ("EI premium", eiPremiumAmount),
            ("QPIP premium", qpipPremiumAmount),
            ("Canada employment amount", canadaEmploymentAmount),
            ("non-refundable credits", nonRefundableCredits),
            ("Quebec abatement", quebecAbatement),
        })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {name} of the federal income tax of a resident of Quebec, {amount}, is missing or negative.");
        }

        if (qppEnhancedDeduction > employmentIncome)
            throw new DomainException($"The deduction of the enhanced QPP contributions, {qppEnhancedDeduction}, is above the employment income, {employmentIncome}.");
        if (canadaEmploymentAmount > employmentIncome)
            throw new DomainException($"The Canada employment amount, {canadaEmploymentAmount}, is above the employment income, {employmentIncome}.");

        EmploymentIncome = employmentIncome;
        QppEnhancedDeduction = qppEnhancedDeduction;
        TaxOnTaxableIncome = taxOnTaxableIncome;
        BasicPersonalAmount = basicPersonalAmount;
        BasicPersonalAmountReduced = basicPersonalAmountReduced;
        QppBaseAmount = qppBaseAmount;
        EiPremiumAmount = eiPremiumAmount;
        QpipPremiumAmount = qpipPremiumAmount;
        CanadaEmploymentAmount = canadaEmploymentAmount;
        NonRefundableCredits = nonRefundableCredits;

        if (quebecAbatement > BasicTax)
            throw new DomainException($"The Quebec abatement, {quebecAbatement}, is above the basic federal tax, {BasicTax}.");

        QuebecAbatement = quebecAbatement;
    }

    // Line 10100.
    public Money EmploymentIncome { get; }

    // Line 22215.
    public Money QppEnhancedDeduction { get; }

    // Line 23600: the employment income less the deduction, without any other.
    public Money NetIncome => EmploymentIncome - QppEnhancedDeduction;

    // Line 26000: the net income, without any deduction of step 4.
    public Money TaxableIncome => NetIncome;

    // Part A, then line 40400.
    public Money TaxOnTaxableIncome { get; }

    // Line 30000.
    public Money BasicPersonalAmount { get; }

    // Whether the basic personal amount is reduced for the net income, computed by the federal worksheet (line 30000, lines 1 to 11).
    public bool BasicPersonalAmountReduced { get; }

    // Line 30800.
    public Money QppBaseAmount { get; }

    // Line 31200.
    public Money EiPremiumAmount { get; }

    // Line 31205.
    public Money QpipPremiumAmount { get; }

    // Line 31260.
    public Money CanadaEmploymentAmount { get; }

    // Line 33500.
    public Money CreditAmounts => BasicPersonalAmount + QppBaseAmount + EiPremiumAmount + QpipPremiumAmount + CanadaEmploymentAmount;

    // Line 33800, then 35000.
    public Money NonRefundableCredits { get; }

    // Line 42900: the tax less the credits, never negative.
    public Money BasicTax => (TaxOnTaxableIncome - NonRefundableCredits).AtLeastZero();

    // Line 42000: the basic federal tax, without any credit of lines 40500 to 41800.
    public Money NetTax => BasicTax;

    // Line 44000: a refundable credit of step 6, which does not reduce line 43500.
    public Money QuebecAbatement { get; }

    // The federal income tax that the resident of Quebec pays: the net federal tax less the abatement.
    public Money TaxAfterAbatement => NetTax - QuebecAbatement;

    public ComputationTrace Trace => new(
    [
        new(EmploymentIncomeLine, "Revenus d'emploi", Form, "10100", EmploymentIncome),
        new(QppEnhancedDeductionLine, "Déduction pour les cotisations bonifiées au RRQ", QppForm, "partie 2b, ligne 47 (puis T1, 22215)", QppEnhancedDeduction),
        new(NetIncomeLine, "Revenu net", Form, "23600", NetIncome),
        new(TaxableIncomeLine, "Revenu imposable", Form, "26000", TaxableIncome),
        new(TaxOnTaxableIncomeLine, "Impôt fédéral sur le revenu imposable", Form, "étape 5, partie A, ligne 77 (puis 40400)", TaxOnTaxableIncome),
        BasicPersonalAmountReduced
            ? new(BasicPersonalAmountLine, "Montant personnel de base", WorksheetForm, "ligne 30000, lignes 1 à 11 (puis T1, 30000)", BasicPersonalAmount)
            : new(BasicPersonalAmountLine, "Montant personnel de base", Form, "30000", BasicPersonalAmount),
        new(QppBaseAmountLine, "Cotisations de base au RRQ pour les revenus d'emploi", QppForm, "partie 2b, ligne 35 (puis T1, 30800)", QppBaseAmount),
        new(EiPremiumAmountLine, "Cotisations à l'assurance-emploi", Form, "31200", EiPremiumAmount),
        new(QpipPremiumAmountLine, "Cotisations au régime provincial d'assurance parentale (RPAP)", Form, "31205", QpipPremiumAmount),
        new(CanadaEmploymentAmountLine, "Montant canadien pour emploi", Form, "31260", CanadaEmploymentAmount),
        new(CreditAmountsLine, "Total des montants des crédits non remboursables", Form, "33500", CreditAmounts),
        new(NonRefundableCreditsLine, "Crédits d'impôt non remboursables fédéraux", Form, "33800 (puis 35000)", NonRefundableCredits),
        new(BasicTaxLine, "Impôt fédéral de base", Form, "42900", BasicTax),
        new(NetTaxLine, "Impôt fédéral net", Form, "42000", NetTax),
        new(QuebecAbatementLine, "Abattement du Québec remboursable", Form, "44000", QuebecAbatement),
    ]);
}
