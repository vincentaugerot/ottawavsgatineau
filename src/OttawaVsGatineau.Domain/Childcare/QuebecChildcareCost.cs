using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// What the childcare of a household of Gatineau costs in one year (task 2.14; data/reference-cases/README.md, lines childcare.*): the
// fees paid, the reduced contribution of the subsidized places and the price of the others (T778, line 67950, which the federal
// deduction reads), the expenses that give right to the Quebec credit (schedule C, line 85), the family income (line 80), the credit
// (lines 92 to 98, then TP-1, line 455), and the net cost, the fees less the credit.
public sealed record QuebecChildcareCost
{
    public const string FeesLine = OntarioChildcareCost.FeesLine;
    public const string EligibleExpensesLine = "childcare.quebec-credit.eligible-expenses";
    public const string FamilyIncomeLine = "childcare.quebec-credit.family-income";
    public const string CreditLine = "childcare.quebec-credit.credit";
    public const string TotalLine = OntarioChildcareCost.TotalLine;

    // Schedule C of the TP-1, the Quebec credit for childcare expenses.
    public const string CreditForm = "tp1-schedule-c";

    public QuebecChildcareCost(Money fees, Money eligibleExpenses, Money familyIncome, Money credit)
    {
        if (fees is null || fees < Money.Zero)
            throw new DomainException($"The childcare fees of a household of Gatineau, {fees}, are missing or negative.");
        if (eligibleExpenses is null || eligibleExpenses < Money.Zero || eligibleExpenses > fees)
            throw new DomainException($"The expenses that give right to the Quebec credit for childcare expenses, {eligibleExpenses}, are missing, negative or above the fees paid, {fees}.");
        if (familyIncome is null || familyIncome < Money.Zero)
            throw new DomainException($"The family income of the Quebec credit for childcare expenses, {familyIncome}, is missing or negative.");
        if (credit is null || credit < Money.Zero || credit > eligibleExpenses)
            throw new DomainException($"The Quebec credit for childcare expenses, {credit}, is missing, negative or above its eligible expenses, {eligibleExpenses}.");

        Fees = fees;
        EligibleExpenses = eligibleExpenses;
        FamilyIncome = familyIncome;
        Credit = credit;
    }

    public Money Fees { get; }

    public Money EligibleExpenses { get; }

    public Money FamilyIncome { get; }

    public Money Credit { get; }

    // The net cost of the childcare: the fees less the refundable credit of Quebec.
    public Money Total => Fees - Credit;

    public ComputationTrace Trace => new(
    [
        new ComputationStep(FeesLine, "Frais de garde d'enfants payés dans l'année", OntarioChildcareCost.FeesForm, "partie A, ligne 67950 (puis partie B, ligne 5)", Fees),
        new ComputationStep(EligibleExpensesLine, "Frais de garde admissibles au crédit d'impôt du Québec", CreditForm, "ligne 85 (lignes 39 à 50)", EligibleExpenses),
        new ComputationStep(FamilyIncomeLine, "Revenu familial du crédit d'impôt pour frais de garde d'enfants du Québec", CreditForm, "ligne 80 (lignes 76 et 78)", FamilyIncome),
        new ComputationStep(CreditLine, "Crédit d'impôt remboursable pour frais de garde d'enfants du Québec", CreditForm, "lignes 92 à 98 (puis TP-1, 455)", Credit),
        new ComputationStep(TotalLine, "Coût net de la garde : les frais moins le crédit remboursable de la province", null, null, Total),
    ]);
}
