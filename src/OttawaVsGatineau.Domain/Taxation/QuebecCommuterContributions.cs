namespace OttawaVsGatineau.Domain.Taxation;

// The payroll contributions of one year of a resident of Quebec whose employer is outside Quebec, from
// QuebecCommuterPayrollParameters.ContributionsOn (task 2.4, docs/research/navetteur.md, section 3): the CPP and EI withheld outside
// Quebec, which the T1 reconciles on the form RC381 and on schedule 10, and the QPIP payable on the employment income, which the TP-1
// collects on schedule R once the T1 has transferred the overpayment of EI to it. On the year, EI and the QPIP cost what they cost an
// employee in Quebec; only the CPP stays.
public sealed record QuebecCommuterContributions
{
    public const string OverpaymentLine = "ei.overpayment";
    public const string NetOverpaymentLine = "ei.net-overpayment";

    // Schedule 10 of the T1 of a resident of Quebec (5005-S10).
    public const string Schedule10Form = "t1-schedule-10";

    // Pages 8 and 9 of the form RC381, part 3b, which give lines 30800 and 22215.
    public const string Rc381CreditForm = "rc381-page-8";
    public const string Rc381DeductionForm = "rc381-page-9";

    public QuebecCommuterContributions(CppContributions cpp, EiPremium ei, Money quebecRatePremium, QpipPremium qpipPayable, QppQuebecTaxTreatment cppQuebecTaxTreatment)
    {
        Cpp = cpp ?? throw new DomainException("The contributions of a commuter need those of the CPP.");
        Ei = ei ?? throw new DomainException("The contributions of a commuter need the EI premium withheld.");
        if (quebecRatePremium is null || quebecRatePremium < Money.Zero)
            throw new DomainException($"The EI premium at the rate in Quebec, {quebecRatePremium}, is missing or negative.");
        if (quebecRatePremium > ei.Premium)
            throw new DomainException($"The EI premium at the rate in Quebec, {quebecRatePremium}, is above the premium withheld outside Quebec, {ei.Premium}.");

        QuebecRatePremium = quebecRatePremium;
        QpipPayable = qpipPayable ?? throw new DomainException("The contributions of a commuter need the QPIP payable.");
        CppQuebecTaxTreatment = cppQuebecTaxTreatment
            ?? throw new DomainException("The contributions of a commuter need the Quebec tax treatment of the CPP.");
    }

    public CppContributions Cpp { get; }

    // The EI premium withheld at the rate outside Quebec (box 18 of the T4, schedule 10, part C, line 21).
    public EiPremium Ei { get; }

    // The EI premium at the rate in Quebec on the same insurable earnings (schedule 10, part C, line 20), nil at or under the minimum.
    public Money QuebecRatePremium { get; }

    // The QPIP payable on the employment income (schedule 10, part B, line 15; schedule R, part B, line 37), nil under the minimum.
    public QpipPremium QpipPayable { get; }

    public QppQuebecTaxTreatment CppQuebecTaxTreatment { get; }

    // Schedule 10, part C, line 23, then line 45000 of the T1: the EI withheld above the premium at the rate in Quebec.
    public Money Overpayment => Ei.Premium - QuebecRatePremium;

    // Schedule 10, part C, line 24, then line 31200: the premium at the rate in Quebec, at most the premium withheld.
    public Money FederalEiAmount => Money.Min(QuebecRatePremium, Ei.Premium);

    // Schedule 10, part B, line 17, then line 31210: the share of the QPIP payable that gives the federal credit.
    public Money FederalQpipAmount => QpipPayable.FederalCreditAmount;

    // Line 45100 of the T1 (lines 157 to 159): the overpayment less the QPIP of line 31210, which the CRA transfers to Revenu Québec.
    public Money NetOverpayment => (Overpayment - FederalQpipAmount).AtLeastZero();

    // Schedule R, part B, line 44, then line 439 of the TP-1: the QPIP payable less the part of the overpayment transferred (lines
    // 45000 less 45100 of the T1), never negative.
    public Money OutsideQuebecQpipPremium => (QpipPayable.Premium - (Overpayment - NetOverpayment)).AtLeastZero();

    // Line 248 of the TP-1 (LE-35, part 1.4, line 79): the deduction of the enhanced contributions to the CPP.
    public Money QuebecDeduction => CppQuebecTaxTreatment.DeductionOn(Cpp.ContributoryEarnings, Cpp.SecondEnhancement);

    // What the commuter pays on the year: the CPP and EI withheld, less the net overpayment refunded, plus the QPIP of line 439.
    public Money Total => Cpp.Total + Ei.Premium - NetOverpayment + OutsideQuebecQpipPremium;

    // The amounts that the T1 of a resident of Quebec takes from them: lines 22215 and 30800 of the RC381, 31200 and 31210 of schedule 10.
    public FederalContributionAmounts FederalAmounts => new(
        PensionPlan.Cpp,
        FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Cpp, Rc381DeductionForm, "partie 3b, ligne 93 (puis T1, 22215)", Cpp.EnhancedDeduction),
        FederalContributionAmounts.BaseAmountStep(PensionPlan.Cpp, Rc381CreditForm, "partie 3b, ligne 81 (puis T1, 30800)", Cpp.BaseAmount),
        FederalContributionAmounts.EiPremiumStep(Schedule10Form, "partie C, ligne 24 (puis T1, 31200)", FederalEiAmount),
        FederalContributionAmounts.QpipOutsideQuebecStep(Schedule10Form, "partie B, ligne 17 (puis T1, 31210)", FederalQpipAmount));

    // The amounts that the TP-1 takes from them: the deduction of line 248 of the LE-35 and the QPIP of line 439 of schedule R.
    public QuebecContributionAmounts QuebecAmounts => new(
        PensionPlan.Cpp,
        QuebecContributionAmounts.PensionDeductionStep(PensionPlan.Cpp, QuebecIncomeTax.Le35Form, "partie 1.4, ligne 79 (puis TP-1, 248)", QuebecDeduction),
        QuebecContributionAmounts.OutsideQuebecQpipPremiumStep(QuebecIncomeTax.ScheduleRForm, "partie B, ligne 44 (puis TP-1, 439)", OutsideQuebecQpipPremium));

    // The step of line 45100 of the T1, which follows the federal income tax in the trace of the case.
    public ComputationStep NetOverpaymentStep =>
        new(NetOverpaymentLine, "Paiement net en trop d'assurance-emploi", FederalIncomeTax.Form, "45100 (lignes 157 à 159)", NetOverpayment);

    // The CPP on the RC381, EI on schedule 10, then its overpayment.
    public ComputationTrace Trace => Cpp.Rc381Trace
        .Then(Ei.TraceOn(Schedule10Form, "partie C, ligne 18 (case 24 du T4)", "partie C, ligne 21 (case 18 du T4)"))
        .Then(new ComputationTrace(
        [
            new(OverpaymentLine, "Paiement en trop d'assurance-emploi", Schedule10Form, "partie C, ligne 23 (puis T1, 45000)", Overpayment),
        ]));
}
