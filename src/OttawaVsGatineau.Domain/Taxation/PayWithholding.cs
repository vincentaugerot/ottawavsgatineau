namespace OttawaVsGatineau.Domain.Taxation;

// The domain service that computes the income tax withheld on the pays of one year (task 2.5), for an employer in Ontario (T4127,
// option 1, federal general formula and factor T2 of Ontario) and for an employer in Quebec (T4127, option 1, for the employees in
// Quebec, and TP-1015.F, part 2.1.1). The employment income is paid in equal pays; each pay withholds its contributions, which stop at
// their maximums, then annualizes itself and withholds its share of the tax of the year: the withholding of the year is the sum of those
// of its pays (data/reference-cases/README.md, rounding rules: each factor and each withholding of a pay rounded to the cent). It reads
// the formulas of the payroll and of the income tax from their parameters, never copied: the maximums of the contributions come from the
// calculation of the contributions on the maximum earnings. No additional withholding (factor L zero, no TD1 nor TP-1015.3 other than
// the basic personal amount, decision of the maintainer). Pure: it reads no clock and no store.
public static class PayWithholding
{
    // The federal and the Ontario income tax that an employer in Ontario withholds on the pays of the year.
    public static PayrollWithholdings ByOntarioEmployer(OntarioEmployerWithholdingParameters parameters, Money employmentIncome, int payPeriods)
    {
        Check(parameters, employmentIncome, payPeriods);

        var ontario = parameters.OntarioIncomeTax;
        var federalTax = Money.Zero;
        var ontarioTax = Money.Zero;
        foreach (var pay in Pays(Pension.Of(parameters.Cpp), parameters.Ei, null, employmentIncome, payPeriods))
        {
            federalTax += PerPay(FederalBasicTax(parameters.FederalIncomeTax, parameters.FederalBrackets, pay), payPeriods);

            // Step 4: T4 = V × A − KP − K1P − K2P, K1P the credit of the Ontario basic personal amount, K2P that of the contributions.
            var rate = ontario.NonRefundableCreditRate;
            var basicTax = (parameters.OntarioBrackets.TaxOn(pay.AnnualTaxableIncome)
                - rate.Of(ontario.BasicPersonalAmount)
                - Credits(rate, pay.CreditedContributions)).AtLeastZero();

            // Step 5: T2 = T4 + V1 + V2 − S, the surtax V1, the health premium V2 on A and the tax reduction S.
            var surtax = ontario.Surtax.On(basicTax);
            var healthPremium = ontario.HealthPremium.On(pay.AnnualTaxableIncome);
            var reduction = ontario.TaxReduction.For(basicTax + surtax);
            ontarioTax += PerPay((basicTax + surtax + healthPremium - reduction).AtLeastZero(), payPeriods);
        }

        return new PayrollWithholdings(Province.Ontario, employmentIncome, payPeriods, federalTax, ontarioTax);
    }

    // The federal income tax, after the Quebec abatement, and the Quebec income tax that an employer in Quebec withholds on the pays of
    // the year.
    public static PayrollWithholdings ByQuebecEmployer(QuebecEmployerWithholdingParameters parameters, Money employmentIncome, int payPeriods)
    {
        Check(parameters, employmentIncome, payPeriods);

        var federal = parameters.FederalIncomeTax;
        var quebec = parameters.QuebecIncomeTax;
        var federalTax = Money.Zero;
        var quebecTax = Money.Zero;
        foreach (var pay in Pays(Pension.Of(parameters.Qpp), parameters.Ei, parameters.Qpip, employmentIncome, payPeriods))
        {
            // Step 3 for the employees in Quebec: T1 = T3 − the Quebec abatement of T3.
            var basicTax = FederalBasicTax(federal, parameters.FederalBrackets, pay);
            federalTax += PerPay(basicTax - federal.QuebecAbatementRate.Of(basicTax), payPeriods);

            // TP-1015.F, part 2.1.1: I = P × (G − H − CSA), H the deduction for workers of the pay, its rate of the pay up to its maximum
            // divided by the pays, CSA the additional contributions to the QPP of the pay; Y = T × I − K − the credit of the basic
            // personal amount E.
            var workerDeduction = Money.Min(
                quebec.WorkerDeduction.Rate.Of(pay.Income),
                Money.RoundedToCentHalfUp(quebec.WorkerDeduction.Maximum.Amount / payPeriods));
            var annualIncome = new Money(payPeriods * (pay.Income - workerDeduction - pay.EnhancedContributions).Amount).AtLeastZero();
            var tax = (parameters.QuebecBrackets.TaxOn(annualIncome) - quebec.NonRefundableCreditRate.Of(quebec.BasicPersonalAmount)).AtLeastZero();
            quebecTax += PerPay(tax, payPeriods);
        }

        return new PayrollWithholdings(Province.Quebec, employmentIncome, payPeriods, federalTax, quebecTax);
    }

    // Step 2: T3 = R × A − K − K1 − K2 − K4 (K3 zero), K1 the credit of the federal basic personal amount for A, K2 that of the
    // contributions of the pay annualized, K4 that of the Canada employment amount, at most A.
    private static Money FederalBasicTax(FederalIncomeTaxParameters federal, WithholdingBrackets brackets, Pay pay)
    {
        var income = pay.AnnualTaxableIncome;
        var rate = federal.NonRefundableCreditRate;
        return (brackets.TaxOn(income)
            - rate.Of(federal.BasicPersonalAmount.For(income))
            - Credits(rate, pay.CreditedContributions)
            - rate.Of(Money.Min(income, federal.CanadaEmploymentAmount))).AtLeastZero();
    }

    // The credit of each contribution of the pay annualized, each rounded to the cent.
    private static Money Credits(Rate rate, IReadOnlyList<decimal> contributions) =>
        contributions.Aggregate(Money.Zero, (credits, contribution) => credits + Money.RoundedToCentHalfUp(rate.Fraction * contribution));

    // The withholding of one pay: the tax of the year divided by the pays, rounded to the cent (step 6).
    private static Money PerPay(Money annualTax, int payPeriods) => Money.RoundedToCentHalfUp(annualTax.Amount / payPeriods);

    // Each pay of the year with its contributions withheld: the contribution C to the pension plan at its base rate plus the rate of its
    // first enhancement on the pay less the exemption of a pay, C2 at the rate of the second enhancement on the earnings of the year above
    // the maximum pensionable earnings, EI and the QPIP at their rates on the insurable earnings left, each one stopping at the maximum of
    // the year less what the previous pays withheld (T4127, chapters 4 to 6).
    private static IEnumerable<Pay> Pays(Pension pension, EiParameters ei, QpipParameters? qpip, Money employmentIncome, int payPeriods)
    {
        var income = Money.RoundedToCentHalfUp(employmentIncome.Amount / payPeriods);

        // The basic exemption of a pay: the exemption of the year divided by the pays, truncated to the cent (T4127, table of the
        // exemptions by frequency of pay, such as 350,00 $ for 10 pays and 291,66 $ for 12).
        var exemption = new Money(decimal.Floor(pension.BasicExemption.Amount * 100m / payPeriods) / 100m);
        var contributionRate = pension.BaseRate.Fraction + pension.FirstEnhancementRate.Fraction;
        var eiMaximum = ei.PremiumOn(ei.MaximumInsurableEarnings).Premium;
        var qpipMaximum = qpip?.PremiumOn(qpip.MaximumInsurableEarnings).Premium;

        Money paid = Money.Zero, contributions = Money.Zero, secondContributions = Money.Zero;
        Money insured = Money.Zero, premiums = Money.Zero, qpipInsured = Money.Zero, qpipPremiums = Money.Zero;
        for (var number = 0; number < payPeriods; number++)
        {
            var contribution = Money.Min(
                pension.MaximumContribution - contributions,
                Money.RoundedToCentHalfUp(contributionRate * (income - exemption).Amount)).AtLeastZero();
            var aboveMaximum = paid + income - Money.Max(paid, pension.MaximumPensionableEarnings);
            var secondContribution = Money.Min(
                pension.MaximumSecondContribution - secondContributions,
                pension.SecondEnhancementRate.Of(aboveMaximum)).AtLeastZero();
            var insurable = Money.Min(income, (ei.MaximumInsurableEarnings - insured).AtLeastZero());
            var premium = Money.Min(eiMaximum - premiums, ei.EmployeeRate.Of(insurable)).AtLeastZero();

            // F5: the enhanced contributions of the pay, deducted from its income (step 1), C × rate of the first enhancement ÷ the rate
            // of C, plus C2.
            var enhanced = Money.RoundedToCentHalfUp(contribution.Amount * (pension.FirstEnhancementRate.Fraction / contributionRate)) + secondContribution;

            // K2: the base contribution of the pay annualized, C × base rate ÷ the rate of C × P, and the premiums annualized, P × the
            // premium, each at most its maximum of the year, and that maximum itself once the year has reached it (T4127, page 11).
            List<decimal> credited =
            [
                contributions + contribution >= pension.MaximumContribution
                    ? pension.MaximumBase.Amount
                    : Math.Min(payPeriods * contribution.Amount * (pension.BaseRate.Fraction / contributionRate), pension.MaximumBase.Amount),
                Annualized(premium, premiums, eiMaximum, payPeriods),
            ];

            var qpipPremium = Money.Zero;
            if (qpip is not null && qpipMaximum is not null)
            {
                var qpipInsurable = Money.Min(income, (qpip.MaximumInsurableEarnings - qpipInsured).AtLeastZero());
                qpipPremium = Money.Min(qpipMaximum - qpipPremiums, qpip.EmployeeRate.Of(qpipInsurable)).AtLeastZero();
                credited.Add(Annualized(qpipPremium, qpipPremiums, qpipMaximum, payPeriods));
                qpipInsured += qpipInsurable;
            }

            yield return new Pay(income, enhanced, new Money(payPeriods * (income - enhanced).Amount).AtLeastZero(), credited);

            paid += income;
            contributions += contribution;
            secondContributions += secondContribution;
            insured += insurable;
            premiums += premium;
            qpipPremiums += qpipPremium;
        }
    }

    private static decimal Annualized(Money premium, Money previous, Money maximum, int payPeriods) =>
        previous + premium >= maximum ? maximum.Amount : Math.Min(payPeriods * premium.Amount, maximum.Amount);

    private static void Check(object parameters, Money employmentIncome, int payPeriods)
    {
        if (parameters is null)
            throw new DomainException("The withholdings need the parameters of the employer.");
        if (employmentIncome is null || employmentIncome < Money.Zero)
            throw new DomainException($"The employment income of the withholdings, {employmentIncome}, is missing or negative.");
        if (payPeriods < 1)
            throw new DomainException($"The withholdings need one pay at least, not {payPeriods}.");
    }

    // One pay: its income I, its enhanced contributions F5 (CSA for Revenu Québec), its annual taxable income A = P × (I − F5), and the
    // contributions annualized that K2 credits.
    private sealed record Pay(Money Income, Money EnhancedContributions, Money AnnualTaxableIncome, IReadOnlyList<decimal> CreditedContributions);

    // What the withholdings read of a pension plan, the CPP or the QPP: its exemption, its maximum earnings, its rates, and the maximums
    // of its contributions of the year, computed by the plan on the additional maximum pensionable earnings.
    private sealed record Pension(
        Money BasicExemption,
        Money MaximumPensionableEarnings,
        Rate BaseRate,
        Rate FirstEnhancementRate,
        Rate SecondEnhancementRate,
        Money MaximumBase,
        Money MaximumContribution,
        Money MaximumSecondContribution)
    {
        public static Pension Of(CppParameters cpp)
        {
            var maximum = cpp.ContributionsOn(cpp.AdditionalMaximumPensionableEarnings);
            return new(cpp.BasicExemption, cpp.MaximumPensionableEarnings, cpp.BaseRate, cpp.FirstEnhancementRate, cpp.SecondEnhancementRate,
                maximum.Base, maximum.Base + maximum.FirstEnhancement, maximum.SecondEnhancement);
        }

        public static Pension Of(QppParameters qpp)
        {
            var maximum = qpp.ContributionsOn(qpp.AdditionalMaximumPensionableEarnings);
            return new(qpp.BasicExemption, qpp.MaximumPensionableEarnings, qpp.BaseRate, qpp.FirstEnhancementRate, qpp.SecondEnhancementRate,
                maximum.Base, maximum.Base + maximum.FirstEnhancement, maximum.SecondEnhancement);
        }
    }
}
