namespace OttawaVsGatineau.Domain.Taxation;

// The federal income tax of one year, from FederalIncomeTaxParameters, whatever the province of residence, the plan and the province of
// employment: each amount of the T1 it goes through, and their trace under the line identifiers of the reference cases
// (data/reference-cases/README.md). It reads the amounts of the payroll contributions in their common form, FederalContributionAmounts
// (task 2.4), whose steps carry the form each situation follows; the province of residence names the T1 (5006-R or 5005-R), whose part A
// ends at line 76 or 77. QuebecResidentFederalIncomeTax holds it with the Quebec abatement. An adult of a couple (task 2.8) also has the
// amount for a spouse of line 30300 (schedule 5), nil for the adult who does not claim it, and the amounts transferred from the spouse of
// line 32600 (schedule 2), nil for a salaried adult under 65 (task 2.6); a person alone has neither line. A family (task 2.14) adds the
// deduction for child care expenses of line 21400 (T778) to the return of the adult who claims it, which lowers its net income, and
// the amount for an eligible dependant of line 30400 (schedule 5) to that of a parent without spouse; the other returns have neither
// line.
public sealed record FederalIncomeTax
{
    public const string EmploymentIncomeLine = "federal.employment-income";
    public const string ChildcareExpenseDeductionLine = "federal.childcare-expense-deduction";
    public const string CppEnhancedDeductionLine = "federal.cpp-enhanced-deduction";
    public const string NetIncomeLine = "federal.net-income";
    public const string TaxableIncomeLine = "federal.taxable-income";
    public const string TaxOnTaxableIncomeLine = "federal.tax-on-taxable-income";
    public const string BasicPersonalAmountLine = "federal.basic-personal-amount";
    public const string SpouseAmountLine = "federal.spouse-amount";
    public const string EligibleDependantAmountLine = "federal.eligible-dependant-amount";
    public const string CppBaseAmountLine = "federal.cpp-base-amount";
    public const string EiPremiumAmountLine = "federal.ei-premium-amount";
    public const string QpipOutsideQuebecAmountLine = "federal.qpip-outside-quebec-amount";
    public const string CanadaEmploymentAmountLine = "federal.canada-employment-amount";
    public const string SpouseTransferLine = "federal.spouse-transfer";
    public const string CreditAmountsLine = "federal.credit-amounts";
    public const string NonRefundableCreditsLine = "federal.non-refundable-credits";
    public const string BasicTaxLine = "federal.basic-tax";
    public const string NetTaxLine = "federal.net-tax";

    public const string Form = "t1";

    public const string WorksheetForm = "t1-federal-worksheet";

    // Schedule 5 of the T1, whose lines 1 to 5 compute the amount for a spouse of line 30300.
    public const string SpouseAmountForm = "t1-schedule-5";

    // Schedule 2 of the T1, the amounts transferred from the spouse of line 32600.
    public const string SpouseTransferForm = "t1-schedule-2";

    // Form T778, whose part B computes the deduction for child care expenses of line 21400.
    public const string ChildcareExpenseDeductionForm = "t778";

    public FederalIncomeTax(
        Province residence,
        Money employmentIncome,
        FederalContributionAmounts contributions,
        Money taxOnTaxableIncome,
        Money basicPersonalAmount,
        bool basicPersonalAmountReduced,
        Money canadaEmploymentAmount,
        Money nonRefundableCredits,
        Money? spouseAmount = null,
        Money? childcareExpenseDeduction = null,
        Money? eligibleDependantAmount = null)
    {
        if (!Enum.IsDefined(residence))
            throw new DomainException($"The province of residence {residence} of the federal income tax is not a province.");
        foreach (var (name, amount) in new[]
        {
            ("employment income", employmentIncome),
            ("tax on the taxable income", taxOnTaxableIncome),
            ("basic personal amount", basicPersonalAmount),
            ("Canada employment amount", canadaEmploymentAmount),
            ("non-refundable credits", nonRefundableCredits),
        })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {name} of the federal income tax, {amount}, is missing or negative.");
        }

        Contributions = contributions ?? throw new DomainException("The federal income tax needs the amounts of the payroll contributions.");
        if (contributions.EnhancedDeduction.Amount > employmentIncome)
            throw new DomainException($"The deduction of the enhanced contributions, {contributions.EnhancedDeduction.Amount}, is above the employment income, {employmentIncome}.");
        if (canadaEmploymentAmount > employmentIncome)
            throw new DomainException($"The Canada employment amount, {canadaEmploymentAmount}, is above the employment income, {employmentIncome}.");
        if (spouseAmount is not null && spouseAmount < Money.Zero)
            throw new DomainException($"The amount for a spouse of the federal income tax, {spouseAmount}, is negative.");
        if (childcareExpenseDeduction is not null && childcareExpenseDeduction < Money.Zero)
            throw new DomainException($"The deduction for child care expenses of the federal income tax, {childcareExpenseDeduction}, is negative.");
        if (eligibleDependantAmount is not null && eligibleDependantAmount < Money.Zero)
            throw new DomainException($"The amount for an eligible dependant of the federal income tax, {eligibleDependantAmount}, is negative.");
        if (spouseAmount is not null && eligibleDependantAmount is not null)
            throw new DomainException("The federal income tax of an adult of a couple has no amount for an eligible dependant: only a person without spouse claims it.");
        if ((childcareExpenseDeduction ?? Money.Zero) + contributions.EnhancedDeduction.Amount > employmentIncome)
            throw new DomainException($"The deductions of the federal income tax, {(childcareExpenseDeduction ?? Money.Zero) + contributions.EnhancedDeduction.Amount}, are above the employment income, {employmentIncome}.");

        Residence = residence;
        EmploymentIncome = employmentIncome;
        TaxOnTaxableIncome = taxOnTaxableIncome;
        BasicPersonalAmount = basicPersonalAmount;
        BasicPersonalAmountReduced = basicPersonalAmountReduced;
        CanadaEmploymentAmount = canadaEmploymentAmount;
        NonRefundableCredits = nonRefundableCredits;
        SpouseAmount = spouseAmount;
        ChildcareExpenseDeduction = childcareExpenseDeduction;
        EligibleDependantAmount = eligibleDependantAmount;
    }

    // The province of residence on December 31: the T1 that computes this tax.
    public Province Residence { get; }

    // Line 10100.
    public Money EmploymentIncome { get; }

    // The amounts of lines 22215, 30800, 31200 and, for a resident of Quebec, 31205 or 31210.
    public FederalContributionAmounts Contributions { get; }

    // Line 21400, for the adult of a family who claims it: the deduction for child care expenses of the T778; null for any other.
    public Money? ChildcareExpenseDeduction { get; }

    // Line 22215.
    public Money EnhancedDeduction => Contributions.EnhancedDeduction.Amount;

    // Line 23600: the employment income less the deduction for child care expenses and that of the enhanced contributions, without any
    // other.
    public Money NetIncome => EmploymentIncome - (ChildcareExpenseDeduction ?? Money.Zero) - EnhancedDeduction;

    // Line 26000: the net income, without any deduction of step 4.
    public Money TaxableIncome => NetIncome;

    // Part A, then line 40400.
    public Money TaxOnTaxableIncome { get; }

    // Line 30000.
    public Money BasicPersonalAmount { get; }

    // Whether the basic personal amount is reduced for the net income, computed by the federal worksheet (line 30000, lines 1 to 11).
    public bool BasicPersonalAmountReduced { get; }

    // Line 30300, for an adult of a couple: the amount for its spouse, nil when the other adult claims it; null for a person alone.
    public Money? SpouseAmount { get; }

    // Line 30400, for a parent without spouse: the amount for an eligible dependant; null for any other.
    public Money? EligibleDependantAmount { get; }

    // Whether the tax is that of an adult of a couple, whose T1 has lines 30300 and 32600.
    public bool OfACouple => SpouseAmount is not null;

    // Line 32600, for an adult of a couple: nil, a salaried adult under 65 having none of the amounts of schedule 2 (task 2.6).
    public Money SpouseTransfer => Money.Zero;

    // Line 30800: the base contributions to the CPP or to the QPP.
    public Money PensionBaseAmount => Contributions.BaseAmount.Amount;

    // Line 31200.
    public Money EiPremiumAmount => Contributions.EiPremium.Amount;

    // Line 31205 or 31210, nil outside Quebec.
    public Money ParentalInsuranceAmount => Contributions.ParentalInsuranceAmount;

    // Line 31260.
    public Money CanadaEmploymentAmount { get; }

    // Line 33500.
    public Money CreditAmounts =>
        BasicPersonalAmount + (SpouseAmount ?? Money.Zero) + (EligibleDependantAmount ?? Money.Zero) + Contributions.CreditAmounts + CanadaEmploymentAmount + (OfACouple ? SpouseTransfer : Money.Zero);

    // Line 33800, then 35000.
    public Money NonRefundableCredits { get; }

    // Line 42900: the tax less the credits, never negative.
    public Money BasicTax => (TaxOnTaxableIncome - NonRefundableCredits).AtLeastZero();

    // Line 42000: the basic federal tax, without any credit of lines 40500 to 41800.
    public Money NetTax => BasicTax;

    // The last line of part A of step 5: 76 on the T1 of a resident of Ontario (5006-R), 77 on that of a resident of Quebec (5005-R).
    private string PartALine => Residence == Province.Quebec ? "77" : "76";

    public ComputationTrace Trace => new(
    [
        new(EmploymentIncomeLine, "Revenus d'emploi", Form, "10100", EmploymentIncome),
        .. ChildcareExpenseDeduction is { } childcareExpenseDeduction
            ? [new ComputationStep(ChildcareExpenseDeductionLine, "Déduction pour frais de garde d'enfants", ChildcareExpenseDeductionForm, "partie B, lignes 4 à 9 (puis T1, 21400)", childcareExpenseDeduction)]
            : Array.Empty<ComputationStep>(),
        Contributions.EnhancedDeduction,
        new(NetIncomeLine, "Revenu net", Form, "23600", NetIncome),
        new(TaxableIncomeLine, "Revenu imposable", Form, "26000", TaxableIncome),
        new(TaxOnTaxableIncomeLine, "Impôt fédéral sur le revenu imposable", Form, $"étape 5, partie A, ligne {PartALine} (puis 40400)", TaxOnTaxableIncome),
        BasicPersonalAmountReduced
            ? new(BasicPersonalAmountLine, "Montant personnel de base", WorksheetForm, "ligne 30000, lignes 1 à 11 (puis T1, 30000)", BasicPersonalAmount)
            : new(BasicPersonalAmountLine, "Montant personnel de base", Form, "30000", BasicPersonalAmount),
        .. SpouseAmount is { } spouseAmount
            ? [new ComputationStep(SpouseAmountLine, "Montant pour époux ou conjoint de fait", SpouseAmountForm, "lignes 1 à 5 (puis T1, 30300)", spouseAmount)]
            : Array.Empty<ComputationStep>(),
        .. EligibleDependantAmount is { } eligibleDependantAmount
            ? [new ComputationStep(EligibleDependantAmountLine, "Montant pour une personne à charge admissible", SpouseAmountForm, "ligne 30400, lignes 1 à 5 (puis T1, 30400)", eligibleDependantAmount)]
            : Array.Empty<ComputationStep>(),
        .. Contributions.CreditSteps,
        new(CanadaEmploymentAmountLine, "Montant canadien pour emploi", Form, "31260", CanadaEmploymentAmount),
        .. OfACouple
            ? [new ComputationStep(SpouseTransferLine, "Montants transférés de l'époux ou conjoint de fait", SpouseTransferForm, "lignes 1 à 13 (puis T1, 32600)", SpouseTransfer)]
            : Array.Empty<ComputationStep>(),
        new(CreditAmountsLine, "Total des montants des crédits non remboursables", Form, "33500", CreditAmounts),
        new(NonRefundableCreditsLine, "Crédits d'impôt non remboursables fédéraux", Form, "33800 (puis 35000)", NonRefundableCredits),
        new(BasicTaxLine, "Impôt fédéral de base", Form, "42900", BasicTax),
        new(NetTaxLine, "Impôt fédéral net", Form, "42000", NetTax),
    ]);
}
