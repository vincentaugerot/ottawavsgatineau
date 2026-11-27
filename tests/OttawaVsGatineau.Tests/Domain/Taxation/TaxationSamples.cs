using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Tests.Domain.Taxation;

// Parameters of example for the tests of the domain, in round numbers: the real parameters of a year are tested against the
// reference cases, in tests/OttawaVsGatineau.Tests/Features/Taxation/.
internal static class TaxationSamples
{
    public static Money Dollars(decimal amount) => new(amount);

    public static CppParameters Cpp() => new(
        maximumPensionableEarnings: Dollars(70000m),
        basicExemption: Dollars(3500m),
        baseRate: new Rate(0.05m),
        firstEnhancementRate: new Rate(0.01m),
        additionalMaximumPensionableEarnings: Dollars(80000m),
        secondEnhancementRate: new Rate(0.04m),
        taxTreatment: CppTaxTreatment());

    // The base rate gives the credit, the first enhancement and the whole second enhancement are deducted.
    public static CppTaxTreatment CppTaxTreatment() => new(new Rate(0.05m), new Rate(0.01m), new Rate(1m));

    public static EiParameters Ei() => new(Dollars(65000m), new Rate(0.016m));

    public static QppParameters Qpp() => new(
        maximumPensionableEarnings: Dollars(70000m),
        basicExemption: Dollars(3500m),
        baseRate: new Rate(0.053m),
        firstEnhancementRate: new Rate(0.01m),
        additionalMaximumPensionableEarnings: Dollars(80000m),
        secondEnhancementRate: new Rate(0.04m),
        federalTaxTreatment: QppFederalTaxTreatment(),
        quebecTaxTreatment: QppQuebecTaxTreatment());

    // The base rate gives the federal credit, the first enhancement and the whole second enhancement are deducted.
    public static CppTaxTreatment QppFederalTaxTreatment() => new(new Rate(0.053m), new Rate(0.01m), new Rate(1m));

    // The first enhancement and the whole second enhancement are deducted from the Quebec income.
    public static QppQuebecTaxTreatment QppQuebecTaxTreatment() => new(new Rate(0.01m), new Rate(1m));

    // The whole premium gives the federal credit.
    public static QpipParameters Qpip() => new(Dollars(100000m), new Rate(0.005m), new Rate(1m));

    // Employment insurance at the rate of an employee in Quebec, with the same maximum as outside Quebec.
    public static EiParameters QuebecEi() => new(Dollars(65000m), new Rate(0.013m));

    public static QuebecPayrollParameters QuebecPayroll() => new(2026, Qpp(), Qpip(), QuebecEi());

    // Brackets of 10 % up to 50 000 $, 20 % up to 100 000 $, then 30 %.
    public static BracketSchedule Brackets() => new(
    [
        new TaxBracket(Dollars(50000m), new Rate(0.10m)),
        new TaxBracket(Dollars(100000m), new Rate(0.20m)),
        new TaxBracket(null, new Rate(0.30m)),
    ]);

    // 15 000 $ up to 150 000 $ of net income, 13 000 $ from 250 000 $, in a straight line between both.
    public static BasicPersonalAmount BasicPersonalAmount() => new(Dollars(15000m), Dollars(13000m), Dollars(150000m), Dollars(250000m));

    // The federal amount for a spouse: the basic personal amount of the tests, 15 000 $ up to 150 000 $ of net income of the claimant,
    // 13 000 $ from 250 000 $.
    public static FederalSpouseAmount FederalSpouseAmount() => new(BasicPersonalAmount());

    // The Ontario amount for a spouse: 12 000 $ less the net income of the spouse, 11 000 $ at most.
    public static OntarioSpouseAmount OntarioSpouseAmount() => new(Dollars(12000m), Dollars(11000m));

    public static CoupleParameters Couple() => new(2026, FederalSpouseAmount(), OntarioSpouseAmount());

    // The amounts for the children (task 2.14): the federal amount for an eligible dependant on the thresholds of the basic personal
    // amount, the Ontario one, and the part of the Ontario tax reduction for each dependent child.
    public static FederalEligibleDependantAmount FederalEligibleDependantAmount() => new(BasicPersonalAmount());

    public static OntarioEligibleDependantAmount OntarioEligibleDependantAmount() => new(Dollars(12000m), Dollars(11000m));

    public static OntarioDependantChildReduction OntarioDependantChildReduction() => new(Dollars(500m));

    public static DependantParameters Dependants() =>
        new(2026, FederalEligibleDependantAmount(), OntarioEligibleDependantAmount(), OntarioDependantChildReduction());

    // An abatement of 15 % for a resident of Quebec.
    public static FederalIncomeTaxParameters FederalIncomeTax() =>
        new(2026, Brackets(), new Rate(0.10m), BasicPersonalAmount(), Dollars(1500m), new Rate(0.15m));

    // Ontario brackets of 5 % up to 50 000 $, then 10 %.
    public static BracketSchedule OntarioBrackets() => new(
    [
        new TaxBracket(Dollars(50000m), new Rate(0.05m)),
        new TaxBracket(null, new Rate(0.10m)),
    ]);

    // 20 % of the tax above 5 000 $, plus 36 % of the tax above 7 000 $.
    public static OntarioSurtax Surtax() => new([new SurtaxTier(Dollars(5000m), new Rate(0.20m)), new SurtaxTier(Dollars(7000m), new Rate(0.36m))]);

    // Nothing up to 20 000 $, then 6 % up to 300 $, 300 $ plus 6 % above 36 000 $ up to 450 $, 450 $ plus 25 % above 48 000 $ up to 600 $.
    public static OntarioHealthPremium HealthPremium() => new(
    [
        new HealthPremiumTier(Dollars(20000m), Money.Zero, new Rate(0.06m), Dollars(300m)),
        new HealthPremiumTier(Dollars(36000m), Dollars(300m), new Rate(0.06m), Dollars(450m)),
        new HealthPremiumTier(Dollars(48000m), Dollars(450m), new Rate(0.25m), Dollars(600m)),
    ]);

    // 300 $ multiplied by 2: 600 $.
    public static OntarioTaxReduction TaxReduction() => new(Dollars(300m), 2m);

    // 800 $ at most, 5 % of the employment income, reduced by 5 % of the adjusted net income above 30 000 $.
    public static LowIncomeTaxCredit LowIncomeTaxCredit() => new(Dollars(800m), new Rate(0.05m), new Rate(0.05m), Dollars(30000m), Dollars(60000m));

    public static OntarioIncomeTaxParameters OntarioIncomeTax() =>
        new(2026, OntarioBrackets(), new Rate(0.05m), Dollars(12000m), Surtax(), HealthPremium(), TaxReduction(), LowIncomeTaxCredit());

    // Quebec brackets of 15 % up to 50 000 $, then 20 %.
    public static BracketSchedule QuebecBrackets() => new(
    [
        new TaxBracket(Dollars(50000m), new Rate(0.15m)),
        new TaxBracket(null, new Rate(0.20m)),
    ]);

    // 5 % of the work income, 1 000 $ at most.
    public static WorkerDeduction WorkerDeduction() => new(new Rate(0.05m), Dollars(1000m));

    // 2 000 $, reduced by 20 % of the family income above 40 000 $.
    public static LivingAloneAmount LivingAloneAmount() => new(Dollars(2000m), Dollars(40000m), new Rate(0.20m));

    public static QuebecIncomeTaxParameters QuebecIncomeTax() =>
        new(2026, QuebecBrackets(), new Rate(0.15m), Dollars(18000m), WorkerDeduction(), LivingAloneAmount());

    // The amounts that the T1 of a resident outside Quebec takes from the contributions of an employee outside Quebec (schedule 8).
    public static FederalContributionAmounts CppAmounts(decimal enhancedDeduction, decimal baseAmount, decimal eiPremium) => new(
        PensionPlan.Cpp,
        FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Cpp, "t1", "22215", Dollars(enhancedDeduction)),
        FederalContributionAmounts.BaseAmountStep(PensionPlan.Cpp, "t1", "30800", Dollars(baseAmount)),
        FederalContributionAmounts.EiPremiumStep("t1", "31200", Dollars(eiPremium)),
        null);

    // The amounts that the T1 of a resident of Quebec takes from the contributions of an employee in Quebec (schedule 8 of Quebec).
    public static FederalContributionAmounts QppAmounts(decimal enhancedDeduction, decimal baseAmount, decimal eiPremium, decimal qpipPremium) => new(
        PensionPlan.Qpp,
        FederalContributionAmounts.EnhancedDeductionStep(PensionPlan.Qpp, "t1-schedule-8", "partie 2b, ligne 47 (puis T1, 22215)", Dollars(enhancedDeduction)),
        FederalContributionAmounts.BaseAmountStep(PensionPlan.Qpp, "t1-schedule-8", "partie 2b, ligne 35 (puis T1, 30800)", Dollars(baseAmount)),
        FederalContributionAmounts.EiPremiumStep("t1", "31200", Dollars(eiPremium)),
        FederalContributionAmounts.QpipPremiumStep("t1", "31205", Dollars(qpipPremium)));

    // The amount that the TP-1 takes from the contributions of an employee in Quebec: the deduction of schedule U.
    public static QuebecContributionAmounts QppDeduction(decimal deduction) => new(
        PensionPlan.Qpp,
        QuebecContributionAmounts.PensionDeductionStep(PensionPlan.Qpp, "tp1-schedule-u", "partie B, ligne 23 (puis TP-1, 248)", Dollars(deduction)),
        null);

    // The amounts that the TP-1 takes from the contributions of a commuter: the deduction of the LE-35 and the QPIP of schedule R.
    public static QuebecContributionAmounts CppDeduction(decimal deduction, decimal outsideQuebecQpipPremium) => new(
        PensionPlan.Cpp,
        QuebecContributionAmounts.PensionDeductionStep(PensionPlan.Cpp, "le35", "partie 1.4, ligne 79 (puis TP-1, 248)", Dollars(deduction)),
        QuebecContributionAmounts.OutsideQuebecQpipPremiumStep("tp1-schedule-r", "partie B, ligne 44 (puis TP-1, 439)", Dollars(outsideQuebecQpipPremium)));

    // The payroll of a commuter of Gatineau: EI refunded at or under 2 000 $ of insurable earnings, no QPIP under 2 000 $ of income.
    public static QuebecCommuterPayrollParameters QuebecCommuterPayroll() =>
        new(2026, Cpp(), Ei(), QuebecEi(), Qpip(), QppQuebecTaxTreatment(), Dollars(2000m), Dollars(2000m));

    // The payroll of the reverse case: the T2204 subtracts 2 000 $ of insurable earnings.
    public static OntarioCommuterPayrollParameters OntarioCommuterPayroll() =>
        new(2026, Qpp(), QuebecEi(), Qpip(), Ei(), Dollars(2000m));

    // The federal brackets of the withholdings: those of Brackets() with their constants, 0 $, 5 000 $ and 15 000 $, the tax of the
    // brackets below at the rate of each one.
    public static WithholdingBrackets BracketsWithConstants() => new(Brackets(), [Money.Zero, Dollars(5000m), Dollars(15000m)]);

    // The Ontario brackets of the withholdings: those of OntarioBrackets() with 0 $ and 2 500 $.
    public static WithholdingBrackets OntarioBracketsWithConstants() => new(OntarioBrackets(), [Money.Zero, Dollars(2500m)]);

    // The Quebec brackets of the withholdings: those of QuebecBrackets() with 0 $ and 2 500 $.
    public static WithholdingBrackets QuebecBracketsWithConstants() => new(QuebecBrackets(), [Money.Zero, Dollars(2500m)]);

    // The 15th of March, June, September and December 2026.
    public static DateOnly[] DueDates() =>
        [new DateOnly(2026, 3, 15), new DateOnly(2026, 6, 15), new DateOnly(2026, 9, 15), new DateOnly(2026, 12, 15)];

    // Four instalments in 2026 above a net tax of 1 800 $.
    public static InstalmentSchedule Instalments(decimal threshold = 1800m) => new(Dollars(threshold), DueDates());

    // An employer in Ontario: the CPP and EI of the tests, the federal and the Ontario income taxes with their constants.
    public static OntarioEmployerWithholdingParameters OntarioEmployerWithholding() =>
        new(2026, Cpp(), Ei(), FederalIncomeTax(), BracketsWithConstants(), OntarioIncomeTax(), OntarioBracketsWithConstants());

    // An employer in Quebec: the QPP, EI at the rate in Quebec and the QPIP of the tests, the federal and the Quebec income taxes with
    // their constants.
    public static QuebecEmployerWithholdingParameters QuebecEmployerWithholding() =>
        new(2026, Qpp(), QuebecEi(), Qpip(), FederalIncomeTax(), BracketsWithConstants(), QuebecIncomeTax(), QuebecBracketsWithConstants());

    // The cash flow of the commuter of Gatineau: an employer in Ontario, 45 % of the tax withheld transferable to Quebec, instalments above
    // 1 800 $ on each side, the Quebec balance due on April 30, 2027.
    public static QuebecCommuterCashFlowParameters QuebecCommuterCashFlow() =>
        new(2026, OntarioEmployerWithholding(), new Rate(0.45m), Instalments(), Instalments(), new DateOnly(2027, 4, 30));

    // The cash flow of the reverse case: an employer in Quebec, federal instalments above 3 000 $.
    public static OntarioCommuterCashFlowParameters OntarioCommuterCashFlow() =>
        new(2026, QuebecEmployerWithholding(), Instalments(3000m));

    public static FederalPayrollParameters FederalPayroll() => new(2026, Cpp(), Ei());

    // The taxes and contributions of a year of the tests, every part above (task 3.5) and the sales taxes of SalesTaxSamples (task 3.9).
    public static TaxationParameters Parameters() => new(
        2026, FederalPayroll(), FederalIncomeTax(), OntarioIncomeTax(), QuebecPayroll(), QuebecIncomeTax(), QuebecCommuterPayroll(),
        OntarioCommuterPayroll(), QuebecCommuterCashFlow(), OntarioCommuterCashFlow(), Couple(), Dependants(), SalesTaxSamples.Parameters());

    public static ComputationStep Step(string lineId, decimal amount) =>
        new(lineId, $"Libellé de {lineId}", "t1", "ligne 1", Dollars(amount));
}
