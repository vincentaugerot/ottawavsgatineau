namespace OttawaVsGatineau.Domain.Taxation;

// The Ontario income tax of a resident of Ontario for one year, from OntarioIncomeTaxParameters.TaxOn: each amount of the ON428 and of
// its schedule ON428-A it goes through, and their trace under the line identifiers of the reference cases
// (data/reference-cases/README.md). The base contributions of line 58240 are those of the plan of the employee, the CPP or, for an
// employer in Quebec, the QPP (task 2.4), each under its own line identifier.
public sealed record OntarioIncomeTax
{
    public const string TaxOnTaxableIncomeLine = "ontario.tax-on-taxable-income";
    public const string BasicPersonalAmountLine = "ontario.basic-personal-amount";
    public const string CppBaseAmountLine = "ontario.cpp-base-amount";
    public const string QppBaseAmountLine = "ontario.qpp-base-amount";
    public const string EiPremiumAmountLine = "ontario.ei-premium-amount";
    public const string CreditAmountsLine = "ontario.credit-amounts";
    public const string NonRefundableCreditsLine = "ontario.non-refundable-credits";
    public const string BasicTaxLine = "ontario.basic-tax";
    public const string SurtaxLine = "ontario.surtax";
    public const string TaxBeforeReductionLine = "ontario.tax-before-reduction";
    public const string TaxReductionLine = "ontario.tax-reduction";
    public const string TaxAfterReductionLine = "ontario.tax-after-reduction";
    public const string LowIncomeTaxCreditMaximumLine = "ontario.lift.maximum";
    public const string AdjustedNetIncomeLine = "ontario.lift.adjusted-net-income";
    public const string LowIncomeTaxCreditReductionLine = "ontario.lift.reduction";
    public const string LowIncomeTaxCreditLine = "ontario.lift.credit";
    public const string TaxAfterLowIncomeTaxCreditLine = "ontario.tax-after-lift";
    public const string HealthPremiumLine = "ontario.health-premium";
    public const string TaxLine = "ontario.tax";

    public const string Form = "on428";

    public const string LowIncomeTaxCreditForm = "on428-a";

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
        Money healthPremium)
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

        Plan = plan;
        TaxOnTaxableIncome = taxOnTaxableIncome;
        BasicPersonalAmount = basicPersonalAmount;
        PensionBaseAmount = pensionBaseAmount;
        EiPremiumAmount = eiPremiumAmount;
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

    // Line 58800.
    public Money CreditAmounts => BasicPersonalAmount + PensionBaseAmount + EiPremiumAmount;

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

    // ON428-A, part A, line 19.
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
        && AdjustedNetIncome == federal.NetIncome;

    public ComputationTrace Trace => new(
    [
        new(TaxOnTaxableIncomeLine, "Impôt de l'Ontario sur le revenu imposable", Form, "partie A, ligne 8 (puis 51)", TaxOnTaxableIncome),
        new(BasicPersonalAmountLine, "Montant personnel de base de l'Ontario", Form, "58040 (ligne 9)", BasicPersonalAmount),
        Plan == PensionPlan.Cpp
            ? new(CppBaseAmountLine, "Cotisations de base au RPC", Form, "58240 (ligne 19)", PensionBaseAmount)
            : new(QppBaseAmountLine, "Cotisations de base au RRQ", Form, "58240 (ligne 19)", PensionBaseAmount),
        new(EiPremiumAmountLine, "Cotisations à l'assurance-emploi", Form, "58300 (ligne 21)", EiPremiumAmount),
        new(CreditAmountsLine, "Total des montants des crédits non remboursables de l'Ontario", Form, "58800 (ligne 44)", CreditAmounts),
        new(NonRefundableCreditsLine, "Crédits d'impôt non remboursables de l'Ontario", Form, "58840 (ligne 46), puis 61500 (ligne 50)", NonRefundableCredits),
        new(BasicTaxLine, "Impôt de l'Ontario après les crédits non remboursables", Form, "partie C, ligne 53 (puis 61, 62 et 65)", BasicTax),
        new(SurtaxLine, "Surtaxe de l'Ontario", Form, "partie C, lignes 66 à 68", Surtax),
        new(TaxBeforeReductionLine, "Impôt de l'Ontario avant la réduction", Form, "partie C, ligne 69 (puis 71 et 73)", TaxBeforeReduction),
        new(TaxReductionLine, "Réduction de l'impôt de l'Ontario", Form, "partie C, lignes 74 à 80", TaxReduction),
        new(TaxAfterReductionLine, "Impôt de l'Ontario après la réduction", Form, "partie C, ligne 81 (puis 83 et 84)", TaxAfterReduction),
        new(LowIncomeTaxCreditMaximumLine, "Crédit maximal admissible du CIPFR", LowIncomeTaxCreditForm, "ligne 5 (puis 14)", LowIncomeTaxCreditMaximum),
        new(AdjustedNetIncomeLine, "Revenu net rajusté du CIPFR", LowIncomeTaxCreditForm, "ligne 13 (puis 15)", AdjustedNetIncome),
        new(LowIncomeTaxCreditReductionLine, "Réduction du CIPFR selon le revenu", LowIncomeTaxCreditForm, "partie A, ligne 19", LowIncomeTaxCreditReduction),
        new(LowIncomeTaxCreditLine, "Crédit d'impôt pour les personnes et les familles à faible revenu (CIPFR)", LowIncomeTaxCreditForm, "partie A, ligne 20 (puis ON428, 62140, ligne 85)", LowIncomeTaxCredit),
        new(TaxAfterLowIncomeTaxCreditLine, "Impôt de l'Ontario après le CIPFR", Form, "partie C, ligne 86 (puis 88)", TaxAfterLowIncomeTaxCredit),
        new(HealthPremiumLine, "Contribution-santé de l'Ontario", Form, "partie C, ligne 89 et sa grille", HealthPremium),
        new(TaxLine, "Impôt de l'Ontario", Form, "partie C, ligne 90 (puis T1, 42800)", Tax),
    ]);
}
