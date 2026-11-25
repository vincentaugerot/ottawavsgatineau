namespace OttawaVsGatineau.Domain.Taxation;

// The payroll contributions of one year of a resident outside Quebec whose employer is in Quebec, from
// OntarioCommuterPayrollParameters.ContributionsOn (task 2.4, docs/research/navetteur.md, section 3): the QPP, which the T1 credits and
// deducts on the form RC381, and EI and the QPIP withheld in Quebec, which the T2204 counts together against EI at the rate outside
// Quebec and refunds above it. On the year, EI and the QPIP cost what EI costs an employee outside Quebec; only the QPP stays.
public sealed record OntarioCommuterContributions
{
    public const string OverpaymentLine = QuebecCommuterContributions.OverpaymentLine;

    // The form T2204 of the overpayment of EI premiums.
    public const string T2204Form = "t2204";

    public OntarioCommuterContributions(QppContributions qpp, EiPremium ei, QpipPremium qpip, Money requiredPremium, Money earningsAboveMinimum)
    {
        Qpp = qpp ?? throw new DomainException("The contributions of the reverse case need those of the QPP.");
        Ei = ei ?? throw new DomainException("The contributions of the reverse case need the EI premium withheld.");
        Qpip = qpip ?? throw new DomainException("The contributions of the reverse case need the QPIP premium withheld.");
        if (requiredPremium is null || requiredPremium < Money.Zero)
            throw new DomainException($"The EI premium at the rate outside Quebec, {requiredPremium}, is missing or negative.");
        if (earningsAboveMinimum is null || earningsAboveMinimum < Money.Zero)
            throw new DomainException($"The insurable earnings above the minimum, {earningsAboveMinimum}, are missing or negative.");
        if (earningsAboveMinimum > ei.InsurableEarnings)
            throw new DomainException($"The insurable earnings above the minimum, {earningsAboveMinimum}, are above the insurable earnings, {ei.InsurableEarnings}.");

        RequiredPremium = requiredPremium;
        EarningsAboveMinimum = earningsAboveMinimum;
    }

    public QppContributions Qpp { get; }

    // The EI premium withheld at the rate in Quebec (box 18 of the T4).
    public EiPremium Ei { get; }

    // The QPIP premium withheld (box 55 of the T4).
    public QpipPremium Qpip { get; }

    // T2204, line 10, then 12: EI at the rate outside Quebec on the insurable earnings of line 1.
    public Money RequiredPremium { get; }

    // T2204, line 7: the insurable earnings less the minimum, never negative.
    public Money EarningsAboveMinimum { get; }

    // T2204, line 9 (lines 4 and 6): EI and the QPIP withheld, counted together.
    public Money Withheld => Ei.Premium + Qpip.Premium;

    // T2204, line 15, then line 45000 of the T1: the least of the premiums withheld (line 9) and the higher of the premiums above the
    // insurable earnings over the minimum (line 8) and of those above the premium required (line 13).
    public Money Overpayment => Money.Min(
        Withheld,
        Money.Max((Withheld - EarningsAboveMinimum).AtLeastZero(), (Withheld - RequiredPremium).AtLeastZero()));

    // T2204, line 16, then line 31200: the least of lines 7, 9 and 12.
    public Money FederalEiAmount => Money.Min(Money.Min(EarningsAboveMinimum, Withheld), RequiredPremium);

    // What the reverse case pays on the year: the QPP, EI and the QPIP withheld, less the overpayment refunded.
    public Money Total => Qpp.Total + Withheld - Overpayment;

    // The amounts that the T1 of a resident outside Quebec takes from them: lines 22215 and 30800 of the RC381, 31200 of the T2204.
    public FederalContributionAmounts FederalAmounts => new(
        PensionPlan.Qpp,
        FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Qpp, QuebecCommuterContributions.Rc381DeductionForm, "partie 3b, ligne 93 (puis T1, 22215)", Qpp.FederalEnhancedDeduction),
        FederalContributionAmounts.BaseAmountStep(PensionPlan.Qpp, QuebecCommuterContributions.Rc381CreditForm, "partie 3b, ligne 81 (puis T1, 30800)", Qpp.FederalBaseAmount),
        FederalContributionAmounts.EiPremiumStep(T2204Form, "ligne 16 (puis T1, 31200)", FederalEiAmount),
        null);

    // The QPP on the RC381, EI and the QPIP on the T2204, then its overpayment.
    public ComputationTrace Trace => Qpp.Rc381Trace
        .Then(Ei.TraceOn(T2204Form, "ligne 1 (case 24 du T4)", "ligne 4 (case 18 du T4)"))
        .Then(Qpip.TraceOn(T2204Form, "ligne 4 (case 56 du T4)", "ligne 4 (case 55 du T4)"))
        .Then(new ComputationTrace(
        [
            new(OverpaymentLine, "Paiement en trop d'assurance-emploi", T2204Form, "ligne 15 (puis T1, 45000)", Overpayment),
        ]));
}
