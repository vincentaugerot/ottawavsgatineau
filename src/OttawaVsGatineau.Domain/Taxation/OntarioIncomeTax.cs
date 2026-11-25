namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario income tax of a resident of Ontario for one year, from OntarioIncomeTaxParameters.TaxOn: each amount of the ON428 and of
// its schedule ON428-A it goes through, and their trace under the line identifiers of the reference cases
// (data/reference-cases/README.md). The base contributions of line 58240 are those of the plan of the employee, the CPP or, for an
// employer in Quebec, the QPP (task 2.4), each under its own line identifier. An adult of a couple (task 2.8) also has the amount for a
// spouse of line 58120, nil for the adult who does not claim it, the amounts transferred from the spouse of line 58640 (schedule
// ON(S2)), nil for a salaried adult under 65 (task 2.6), and the low-income tax credit of part B of the ON428-A, reduced on the higher of
// its own adjusted net income and that of the family; a person alone has none of these lines and fills part A. A parent without spouse
// (task 2.14) also has the amount for an eligible dependant of line 58160, and the adult who claims the reduction for its dependent
// children adds their part to it (line 75), without a line of its own.
public sealed record OntarioIncomeTax
{
    public const string TaxOnTaxableIncomeLine = "ontario.tax-on-taxable-income";
    public const string BasicPersonalAmountLine = "ontario.basic-personal-amount";
    public const string SpouseAmountLine = "ontario.spouse-amount";
    public const string EligibleDependantAmountLine = "ontario.eligible-dependant-amount";
    public const string CppBaseAmountLine = "ontario.cpp-base-amount";
    public const string QppBaseAmountLine = "ontario.qpp-base-amount";
    public const string EiPremiumAmountLine = "ontario.ei-premium-amount";
    public const string SpouseTransferLine = "ontario.spouse-transfer";
    public const string CreditAmountsLine = "ontario.credit-amounts";
    public const string NonRefundableCreditsLine = "ontario.non-refundable-credits";
    public const string BasicTaxLine = "ontario.basic-tax";
    public const string SurtaxLine = "ontario.surtax";
    public const string TaxBeforeReductionLine = "ontario.tax-before-reduction";
    public const string TaxReductionLine = "ontario.tax-reduction";
    public const string TaxAfterReductionLine = "ontario.tax-after-reduction";
    public const string LowIncomeTaxCreditMaximumLine = "ontario.lift.maximum";
    public const string AdjustedNetIncomeLine = "ontario.lift.adjusted-net-income";
    public const string FamilyAdjustedNetIncomeLine = "ontario.lift.family-adjusted-net-income";
    public const string LowIncomeTaxCreditReductionLine = "ontario.lift.reduction";
    public const string LowIncomeTaxCreditLine = "ontario.lift.credit";
    public const string TaxAfterLowIncomeTaxCreditLine = "ontario.tax-after-lift";
    public const string HealthPremiumLine = "ontario.health-premium";
    public const string TaxLine = "ontario.tax";

    public const string Form = "on428";

    public const string LowIncomeTaxCreditForm = "on428-a";

    // Schedule ON(S2), the amounts transferred from the spouse of line 58640.
    public const string SpouseTransferForm = "on-s2";

    public OntarioIncomeTax(
        PensionPlan plan,
        Money taxOnTaxableIncome,
        Money basicPersonalAmount,
        Money pensionBaseAmount,
        Money eiPremiumAmount,
        Money nonRefundableCredits,
        Money surtax,
        Money taxReduction,
        Money lowIncomeTaxCreditMaximum,
        Money adjustedNetIncome,
        Money lowIncomeTaxCreditReduction,
        Money healthPremium,
        Money? spouseAmount = null,
        Money? familyAdjustedNetIncome = null,
        Money? eligibleDependantAmount = null)
    {
        foreach (var (name, amount) in new[]
        {
            ("tax on the taxable income", taxOnTaxableIncome),
            ("basic personal amount", basicPersonalAmount),
            ("base contributions to the pension plan", pensionBaseAmount),
            ("EI premium", eiPremiumAmount),
            ("non-refundable credits", nonRefundableCredits),
            ("surtax", surtax),
            ("tax reduction", taxReduction),
            ("maximum of the low-income tax credit", lowIncomeTaxCreditMaximum),
            ("adjusted net income", adjustedNetIncome),
            ("reduction of the low-income tax credit", lowIncomeTaxCreditReduction),
            ("health premium", healthPremium),
        })
        {
            if (amount is null || amount < Money.Zero)
                throw new DomainException($"The {name} of the Ontario income tax, {amount}, is missing or negative.");
        }

        if (!Enum.IsDefined(plan))
            throw new DomainException($"The pension plan {plan} of the Ontario income tax is not a plan.");
        if ((spouseAmount is null) != (familyAdjustedNetIncome is null))
            throw new DomainException("The Ontario income tax of an adult of a couple needs both its amount for a spouse and the adjusted net income of the family, and that of a person alone neither.");
        if (spouseAmount is not null && spouseAmount < Money.Zero)
            throw new DomainException($"The amount for a spouse of the Ontario income tax, {spouseAmount}, is negative.");
        if (eligibleDependantAmount is not null && eligibleDependantAmount < Money.Zero)
            throw new DomainException($"The amount for an eligible dependant of the Ontario income tax, {eligibleDependantAmount}, is negative.");
        if (spouseAmount is not null && eligibleDependantAmount is not null)
            throw new DomainException("The Ontario income tax of an adult of a couple has no amount for an eligible dependant: only a person without spouse claims it.");
        if (familyAdjustedNetIncome is not null && familyAdjustedNetIncome < adjustedNetIncome)
            throw new DomainException($"The adjusted net income of the family, {familyAdjustedNetIncome}, is below that of the adult, {adjustedNetIncome}.");

        Plan = plan;
        TaxOnTaxableIncome = taxOnTaxableIncome;
        BasicPersonalAmount = basicPersonalAmount;
        PensionBaseAmount = pensionBaseAmount;
        EiPremiumAmount = eiPremiumAmount;
        SpouseAmount = spouseAmount;
        EligibleDependantAmount = eligibleDependantAmount;
        FamilyAdjustedNetIncome = familyAdjustedNetIncome;
        NonRefundableCredits = nonRefundableCredits;
        Surtax = surtax;

        if (taxReduction > TaxBeforeReduction)
            throw new DomainException($"The Ontario tax reduction, {taxReduction}, is above the Ontario tax before it, {TaxBeforeReduction}.");

        TaxReduction = taxReduction;
        LowIncomeTaxCreditMaximum = lowIncomeTaxCreditMaximum;
        AdjustedNetIncome = adjustedNetIncome;
        LowIncomeTaxCreditReduction = lowIncomeTaxCreditReduction;
        HealthPremium = healthPremium;
    }

    // The plan of the base contributions of line 58240.
    public PensionPlan Plan { get; }

    // Part A, line 8, then line 51.
    public Money TaxOnTaxableIncome { get; }

    // Line 58040.
    public Money BasicPersonalAmount { get; }

    // Line 58240: line 30800 of the T1, the base contributions to the CPP or to the QPP.
    public Money PensionBaseAmount { get; }

    // Line 58300: line 31200 of the T1.
    public Money EiPremiumAmount { get; }

    // Line 58120, for an adult of a couple: the amount for its spouse, nil when the other adult claims it; null for a person alone.
    public Money? SpouseAmount { get; }

    // Line 58160, for a parent without spouse: the amount for an eligible dependant; null for any other.
    public Money? EligibleDependantAmount { get; }

    // Whether the tax is that of an adult of a couple, whose ON428 has lines 58120 and 58640 and whose ON428-A fills part B.
    public bool OfACouple => SpouseAmount is not null;

    // Line 58640, for an adult of a couple: nil, a salaried adult under 65 having none of the amounts of schedule ON(S2) (task 2.6).
    public Money SpouseTransfer => Money.Zero;

    // Line 58800.
    public Money CreditAmounts =>
        BasicPersonalAmount + (SpouseAmount ?? Money.Zero) + (EligibleDependantAmount ?? Money.Zero) + PensionBaseAmount + EiPremiumAmount + (OfACouple ? SpouseTransfer : Money.Zero);

    // Line 58840, then 61500, without any donation.
    public Money NonRefundableCredits { get; }

    // Part C, line 53, then 61, 62 and 65: the tax less the credits, never negative, without any credit of lines 54 to 60 and 64.
    public Money BasicTax => (TaxOnTaxableIncome - NonRefundableCredits).AtLeastZero();

    // Part C, lines 66 to 68.
    public Money Surtax { get; }

    // Part C, line 69, then 71 and 73.
    public Money TaxBeforeReduction => BasicTax + Surtax;

    // Part C, lines 74 to 80.
    public Money TaxReduction { get; }

    // Part C, line 81, then 83 and 84.
    public Money TaxAfterReduction => TaxBeforeReduction - TaxReduction;

    // ON428-A, line 5, then 14.
    public Money LowIncomeTaxCreditMaximum { get; }

    // ON428-A, line 13, then 15.
    public Money AdjustedNetIncome { get; }

    // ON428-A, part B, line 35, for an adult of a couple: the adjusted net income of both spouses; null for a person alone.
    public Money? FamilyAdjustedNetIncome { get; }

    // ON428-A, part A, line 19, or part B, line 40 for an adult of a couple.
    public Money LowIncomeTaxCreditReduction { get; }

    // ON428-A, part A, line 20, then line 62140 of the ON428 (line 85): the credit computed, which may exceed the tax it reduces.
    public Money LowIncomeTaxCredit => (LowIncomeTaxCreditMaximum - LowIncomeTaxCreditReduction).AtLeastZero();

    // Part C, line 86, then 88: the tax after the reduction less the credit, never negative.
    public Money TaxAfterLowIncomeTaxCredit => (TaxAfterReduction - LowIncomeTaxCredit).AtLeastZero();

    // The part of the credit that reduces the tax, limited to the tax after the reduction: the amount TaxTips.ca shows (task 1.11).
    public Money LowIncomeTaxCreditUsed => TaxAfterReduction - TaxAfterLowIncomeTaxCredit;

    // Part C, line 89 and its grid: neither the reduction nor the credit reduces it.
    public Money HealthPremium { get; }

    // Part C, line 90, then line 42800 of the T1.
    public Money Tax => TaxAfterLowIncomeTaxCredit + HealthPremium;

    // Whether this tax was computed on that federal income tax: the same plan, credits of the contributions and net income.
    public bool WasComputedOn(FederalIncomeTax federal) =>
        federal is not null
        && Plan == federal.Contributions.Plan
        && PensionBaseAmount == federal.PensionBaseAmount
        && EiPremiumAmount == federal.EiPremiumAmount
        && AdjustedNetIncome == federal.NetIncome
        && OfACouple == federal.OfACouple;

    // The lines of the ON428-A: part A for a person alone, part B for an adult of a couple.
    private IEnumerable<ComputationStep> LowIncomeTaxCreditSteps => FamilyAdjustedNetIncome is { } family
        ?
        [
            new(LowIncomeTaxCreditMaximumLine, "Crédit maximal admissible du CIPFR", LowIncomeTaxCreditForm, "ligne 5 (puis 29)", LowIncomeTaxCreditMaximum),
            new(AdjustedNetIncomeLine, "Revenu net rajusté du CIPFR", LowIncomeTaxCreditForm, "ligne 13 (puis 30 et 33)", AdjustedNetIncome),
            new(FamilyAdjustedNetIncomeLine, "Revenu net familial rajusté du CIPFR", LowIncomeTaxCreditForm, "partie B, ligne 35", family),
            new(LowIncomeTaxCreditReductionLine, "Réduction du CIPFR selon le revenu", LowIncomeTaxCreditForm, "partie B, ligne 40", LowIncomeTaxCreditReduction),
            new(LowIncomeTaxCreditLine, "Crédit d'impôt pour les personnes et les familles à faible revenu (CIPFR)", LowIncomeTaxCreditForm, "partie B, ligne 41 (puis ON428, 62140, ligne 85)", LowIncomeTaxCredit),
        ]
        :
        [
            new(LowIncomeTaxCreditMaximumLine, "Crédit maximal admissible du CIPFR", LowIncomeTaxCreditForm, "ligne 5 (puis 14)", LowIncomeTaxCreditMaximum),
            new(AdjustedNetIncomeLine, "Revenu net rajusté du CIPFR", LowIncomeTaxCreditForm, "ligne 13 (puis 15)", AdjustedNetIncome),
            new(LowIncomeTaxCreditReductionLine, "Réduction du CIPFR selon le revenu", LowIncomeTaxCreditForm, "partie A, ligne 19", LowIncomeTaxCreditReduction),
            new(LowIncomeTaxCreditLine, "Crédit d'impôt pour les personnes et les familles à faible revenu (CIPFR)", LowIncomeTaxCreditForm, "partie A, ligne 20 (puis ON428, 62140, ligne 85)", LowIncomeTaxCredit),
        ];

    public ComputationTrace Trace => new(
    [
        new(TaxOnTaxableIncomeLine, "Impôt de l'Ontario sur le revenu imposable", Form, "partie A, ligne 8 (puis 51)", TaxOnTaxableIncome),
        new(BasicPersonalAmountLine, "Montant personnel de base de l'Ontario", Form, "58040 (ligne 9)", BasicPersonalAmount),
        .. SpouseAmount is { } spouseAmount
            ? [new ComputationStep(SpouseAmountLine, "Montant pour époux ou conjoint de fait de l'Ontario", Form, "58120 (lignes 11 à 13)", spouseAmount)]
            : Array.Empty<ComputationStep>(),
        .. EligibleDependantAmount is { } eligibleDependantAmount
            ? [new ComputationStep(EligibleDependantAmountLine, "Montant pour personne à charge admissible de l'Ontario", Form, "58160 (lignes 14 à 16)", eligibleDependantAmount)]
            : Array.Empty<ComputationStep>(),
        Plan == PensionPlan.Cpp
            ? new(CppBaseAmountLine, "Cotisations de base au RPC", Form, "58240 (ligne 19)", PensionBaseAmount)
            : new(QppBaseAmountLine, "Cotisations de base au RRQ", Form, "58240 (ligne 19)", PensionBaseAmount),
        new(EiPremiumAmountLine, "Cotisations à l'assurance-emploi", Form, "58300 (ligne 21)", EiPremiumAmount),
        .. OfACouple
            ? [new ComputationStep(SpouseTransferLine, "Montants transférés de l'époux ou conjoint de fait de l'Ontario", SpouseTransferForm, "lignes 1 à 11 (puis ON428, 58640, ligne 34)", SpouseTransfer)]
            : Array.Empty<ComputationStep>(),
        new(CreditAmountsLine, "Total des montants des crédits non remboursables de l'Ontario", Form, "58800 (ligne 44)", CreditAmounts),
        new(NonRefundableCreditsLine, "Crédits d'impôt non remboursables de l'Ontario", Form, "58840 (ligne 46), puis 61500 (ligne 50)", NonRefundableCredits),
        new(BasicTaxLine, "Impôt de l'Ontario après les crédits non remboursables", Form, "partie C, ligne 53 (puis 61, 62 et 65)", BasicTax),
        new(SurtaxLine, "Surtaxe de l'Ontario", Form, "partie C, lignes 66 à 68", Surtax),
        new(TaxBeforeReductionLine, "Impôt de l'Ontario avant la réduction", Form, "partie C, ligne 69 (puis 71 et 73)", TaxBeforeReduction),
        new(TaxReductionLine, "Réduction de l'impôt de l'Ontario", Form, "partie C, lignes 74 à 80", TaxReduction),
        new(TaxAfterReductionLine, "Impôt de l'Ontario après la réduction", Form, "partie C, ligne 81 (puis 83 et 84)", TaxAfterReduction),
        .. LowIncomeTaxCreditSteps,
        new(TaxAfterLowIncomeTaxCreditLine, "Impôt de l'Ontario après le CIPFR", Form, "partie C, ligne 86 (puis 88)", TaxAfterLowIncomeTaxCredit),
        new(HealthPremiumLine, "Contribution-santé de l'Ontario", Form, "partie C, ligne 89 et sa grille", HealthPremium),
        new(TaxLine, "Impôt de l'Ontario", Form, "partie C, ligne 90 (puis T1, 42800)", Tax),
    ]);
}
