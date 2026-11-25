using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Childcare;

// What the childcare of a household of Ottawa costs in one year (task 2.14; data/reference-cases/README.md, lines childcare.*): the
// fees paid (T778, line 67950), the adjusted family income of the Ontario CARE credit (ON479-A, line 5), the credit (ON479-A, line 8,
// then ON479, line 63050), and the net cost, the fees less the credit. The federal deduction for child care expenses lowers the income
// tax of its claimant: it is a line of its federal return, not of this cost.
public sealed record OntarioChildcareCost
{
    public const string FeesLine = "childcare.fees";
    public const string FamilyIncomeLine = "childcare.ontario-credit.family-income";
    public const string CreditLine = "childcare.ontario-credit.credit";
    public const string TotalLine = "childcare.total";

    // Form T778, whose part A totals the child care expenses paid (line 67950).
    public const string FeesForm = "t778";

    // Form ON479-A, the worksheet of the Ontario CARE credit.
    public const string CreditForm = "on479-a";

    public OntarioChildcareCost(Money fees, Money familyIncome, Money credit)
    {
        if (fees is null || fees < Money.Zero)
            throw new DomainException($"The childcare fees of a household of Ottawa, {fees}, are missing or negative.");
        if (familyIncome is null || familyIncome < Money.Zero)
            throw new DomainException($"The adjusted family income of the Ontario credit for childcare expenses, {familyIncome}, is missing or negative.");
        if (credit is null || credit < Money.Zero)
            throw new DomainException($"The Ontario credit for childcare expenses, {credit}, is missing or negative.");
        if (credit > fees)
            throw new DomainException($"The Ontario credit for childcare expenses, {credit}, is above the fees paid, {fees}.");

        Fees = fees;
        FamilyIncome = familyIncome;
        Credit = credit;
    }

    public Money Fees { get; }

    public Money FamilyIncome { get; }

    public Money Credit { get; }

    // The net cost of the childcare: the fees less the refundable credit of Ontario.
    public Money Total => Fees - Credit;

    public ComputationTrace Trace => new(
    [
        new ComputationStep(FeesLine, "Frais de garde d'enfants payés dans l'année", FeesForm, "partie A, ligne 67950 (puis partie B, ligne 5)", Fees),
        new ComputationStep(FamilyIncomeLine, "Revenu familial rajusté du crédit de l'Ontario pour l'accès aux services de garde d'enfants (CARE)", CreditForm, "lignes 1 à 5", FamilyIncome),
        new ComputationStep(CreditLine, "Crédit d'impôt de l'Ontario pour l'accès aux services de garde d'enfants et l'allègement des dépenses (CARE)", CreditForm, "lignes 6 à 8 (puis ON479, 63050)", Credit),
        new ComputationStep(TotalLine, "Coût net de la garde : les frais moins le crédit remboursable de la province", null, null, Total),
    ]);
}
