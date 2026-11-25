namespace OttawaVsGatineau.Domain.Taxation;

// The common form of the amounts that the federal income tax takes from the payroll contributions, whatever the plan, the province of
// employment and the province of residence (task 2.4): the deduction of the enhanced contributions to the pension plan (T1, line
// 22215), the base contributions that give the credit (30800), the premium of employment insurance that gives the credit (31200), and,
// for a resident of Quebec, the premium of the QPIP that gives the credit (31205 when withheld, 31210 when payable on an employment
// outside Quebec). Each amount is the step of the trace that the contributions give it, under the line identifier of the reference
// cases and the form it follows (schedule 8, RC381, schedule 10 or T2204), so that FederalIncomeTaxParameters computes the tax once for
// every situation and its trace keeps the forms of each.
public sealed record FederalContributionAmounts
{
    public FederalContributionAmounts(PensionPlan plan, ComputationStep enhancedDeduction, ComputationStep baseAmount, ComputationStep eiPremium, ComputationStep? parentalInsurance)
    {
        if (!Enum.IsDefined(plan))
            throw new DomainException($"The pension plan {plan} of the amounts of the federal income tax is not a plan.");
        if (enhancedDeduction is null || enhancedDeduction.LineId != EnhancedDeductionLineOf(plan))
            throw new DomainException($"The deduction of the enhanced contributions to the {plan} is not the step {EnhancedDeductionLineOf(plan)}: {enhancedDeduction?.LineId}.");
        if (baseAmount is null || baseAmount.LineId != BaseAmountLineOf(plan))
            throw new DomainException($"The base contributions to the {plan} are not the step {BaseAmountLineOf(plan)}: {baseAmount?.LineId}.");
        if (eiPremium is null || eiPremium.LineId != FederalIncomeTax.EiPremiumAmountLine)
            throw new DomainException($"The premium of EI of the federal income tax is not the step {FederalIncomeTax.EiPremiumAmountLine}: {eiPremium?.LineId}.");
        if (parentalInsurance is not null
            && parentalInsurance.LineId is not (QuebecResidentFederalIncomeTax.QpipPremiumAmountLine or FederalIncomeTax.QpipOutsideQuebecAmountLine))
            throw new DomainException($"The premium of the QPIP of the federal income tax is not the step {QuebecResidentFederalIncomeTax.QpipPremiumAmountLine} nor {FederalIncomeTax.QpipOutsideQuebecAmountLine}: {parentalInsurance.LineId}.");
        foreach (var step in new[] { enhancedDeduction, baseAmount, eiPremium, parentalInsurance })
        {
            if (step is not null && step.Amount < Money.Zero)
                throw new DomainException($"The amount {step.Amount} of the line {step.LineId} of the federal income tax is negative.");
        }

        Plan = plan;
        EnhancedDeduction = enhancedDeduction;
        BaseAmount = baseAmount;
        EiPremium = eiPremium;
        ParentalInsurance = parentalInsurance;
    }

    public PensionPlan Plan { get; }

    // Line 22215.
    public ComputationStep EnhancedDeduction { get; }

    // Line 30800.
    public ComputationStep BaseAmount { get; }

    // Line 31200.
    public ComputationStep EiPremium { get; }

    // Line 31205 or 31210, for a resident of Quebec only.
    public ComputationStep? ParentalInsurance { get; }

    // The amount of the QPIP premium that gives the credit, nil without one.
    public Money ParentalInsuranceAmount => ParentalInsurance?.Amount ?? Money.Zero;

    // The credit amounts that the contributions give: lines 30800, 31200 and 31205 or 31210.
    public Money CreditAmounts => BaseAmount.Amount + EiPremium.Amount + ParentalInsuranceAmount;

    // The steps of the credits, in the order of the T1.
    public IEnumerable<ComputationStep> CreditSteps =>
        ParentalInsurance is null ? [BaseAmount, EiPremium] : [BaseAmount, EiPremium, ParentalInsurance];

    public static string EnhancedDeductionLineOf(PensionPlan plan) =>
        plan == PensionPlan.Cpp ? FederalIncomeTax.CppEnhancedDeductionLine : QuebecResidentFederalIncomeTax.QppEnhancedDeductionLine;

    public static string BaseAmountLineOf(PensionPlan plan) =>
        plan == PensionPlan.Cpp ? FederalIncomeTax.CppBaseAmountLine : QuebecResidentFederalIncomeTax.QppBaseAmountLine;

    // The step of line 22215 for the plan, on the form and the line that the contributions follow.
    public static ComputationStep EnhancedDeductionStep(PensionPlan plan, string form, string formLine, Money amount) =>
        new(
            EnhancedDeductionLineOf(plan),
            plan == PensionPlan.Cpp ? "Déduction pour les cotisations bonifiées au RPC" : "Déduction pour les cotisations bonifiées au RRQ",
            form,
            formLine,
            amount);

    // The step of line 30800 for the plan.
    public static ComputationStep BaseAmountStep(PensionPlan plan, string form, string formLine, Money amount) =>
        new(
            BaseAmountLineOf(plan),
            plan == PensionPlan.Cpp ? "Cotisations de base au RPC pour les revenus d'emploi" : "Cotisations de base au RRQ pour les revenus d'emploi",
            form,
            formLine,
            amount);

    // The step of line 31200.
    public static ComputationStep EiPremiumStep(string form, string formLine, Money amount) =>
        new(FederalIncomeTax.EiPremiumAmountLine, "Cotisations à l'assurance-emploi", form, formLine, amount);

    // The step of line 31205: the QPIP premium withheld by an employer in Quebec.
    public static ComputationStep QpipPremiumStep(string form, string formLine, Money amount) =>
        new(QuebecResidentFederalIncomeTax.QpipPremiumAmountLine, "Cotisations au régime provincial d'assurance parentale (RPAP)", form, formLine, amount);

    // The step of line 31210: the QPIP premium payable on an employment income outside Quebec (schedule 10, part B).
    public static ComputationStep QpipOutsideQuebecStep(string form, string formLine, Money amount) =>
        new(FederalIncomeTax.QpipOutsideQuebecAmountLine, "Cotisations au RPAP à payer sur le revenu d'emploi", form, formLine, amount);
}
