namespace OttawaVsGatineau.Domain.Taxation;

// The common form of the amounts that the Quebec income tax takes from the payroll contributions, whatever the plan and the province of
// employment (task 2.4): the deduction for the contributions to the pension plan (TP-1, line 248), from schedule U for the QPP or from
// the form LE-35 for the CPP, and, for an employment outside Quebec, the premium of the QPIP payable on the TP-1 (schedule R, line 439).
// Each amount is the step of the trace that the contributions give it, under the line identifier of the reference cases.
public sealed record QuebecContributionAmounts
{
    public QuebecContributionAmounts(PensionPlan plan, ComputationStep pensionDeduction, ComputationStep? outsideQuebecQpipPremium)
    {
        if (!Enum.IsDefined(plan))
            throw new DomainException($"The pension plan {plan} of the amounts of the Quebec income tax is not a plan.");
        if (pensionDeduction is null || pensionDeduction.LineId != PensionDeductionLineOf(plan))
            throw new DomainException($"The deduction for the contributions to the {plan} is not the step {PensionDeductionLineOf(plan)}: {pensionDeduction?.LineId}.");
        if (outsideQuebecQpipPremium is not null && outsideQuebecQpipPremium.LineId != QuebecIncomeTax.OutsideQuebecQpipPremiumLine)
            throw new DomainException($"The premium of the QPIP of the Quebec income tax is not the step {QuebecIncomeTax.OutsideQuebecQpipPremiumLine}: {outsideQuebecQpipPremium.LineId}.");
        foreach (var step in new[] { pensionDeduction, outsideQuebecQpipPremium })
        {
            if (step is not null && step.Amount < Money.Zero)
                throw new DomainException($"The amount {step.Amount} of the line {step.LineId} of the Quebec income tax is negative.");
        }

        Plan = plan;
        PensionDeduction = pensionDeduction;
        OutsideQuebecQpipPremium = outsideQuebecQpipPremium;
    }

    public PensionPlan Plan { get; }

    // Line 248.
    public ComputationStep PensionDeduction { get; }

    // Line 439, for an employment outside Quebec only.
    public ComputationStep? OutsideQuebecQpipPremium { get; }

    // The premium of the QPIP of line 439, nil without one.
    public Money OutsideQuebecQpipPremiumAmount => OutsideQuebecQpipPremium?.Amount ?? Money.Zero;

    public static string PensionDeductionLineOf(PensionPlan plan) =>
        plan == PensionPlan.Qpp ? QuebecIncomeTax.QppDeductionLine : QuebecIncomeTax.CppDeductionLine;

    // The step of line 248 for the plan, on the form and the line that the contributions follow.
    public static ComputationStep PensionDeductionStep(PensionPlan plan, string form, string formLine, Money amount) =>
        new(
            PensionDeductionLineOf(plan),
            plan == PensionPlan.Qpp ? "Déduction pour cotisation au RRQ" : "Déduction pour les cotisations supplémentaires au RPC",
            form,
            formLine,
            amount);

    // The step of line 439: the QPIP premium payable on an employment outside Quebec (schedule R, part B).
    public static ComputationStep OutsideQuebecQpipPremiumStep(string form, string formLine, Money amount) =>
        new(QuebecIncomeTax.OutsideQuebecQpipPremiumLine, "Cotisation au RQAP pour un emploi hors du Québec", form, formLine, amount);
}
