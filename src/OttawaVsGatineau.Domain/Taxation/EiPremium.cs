namespace OttawaVsGatineau.Domain.Taxation;

// The premium of an employee to employment insurance for one year, from EiParameters.PremiumOn: the insurable earnings, the premium,
// and their trace under the line identifiers of the reference cases (data/reference-cases/README.md), on line 31200 of the T1.
public sealed record EiPremium
{
    public const string InsurableEarningsLine = "ei.insurable-earnings";

    public const string PremiumLine = "ei.premium";

    public const string Form = "t1";

    public EiPremium(Money insurableEarnings, Money premium)
    {
        if (insurableEarnings is null || insurableEarnings < Money.Zero)
            throw new DomainException($"The insurable earnings of EI, {insurableEarnings}, are missing or negative.");
        if (premium is null || premium < Money.Zero)
            throw new DomainException($"The premium of EI, {premium}, is missing or negative.");
        if (premium > insurableEarnings)
            throw new DomainException($"The premium of EI, {premium}, is above its insurable earnings, {insurableEarnings}.");

        InsurableEarnings = insurableEarnings;
        Premium = premium;
    }

    // The insurable earnings, up to the maximum (box 24 of the T4).
    public Money InsurableEarnings { get; }

    // The premium of the employee (box 18 of the T4).
    public Money Premium { get; }

    public ComputationTrace Trace => TraceOn(Form, "31200 (case 24 du T4)", "31200 (case 18 du T4)");

    // The trace on another form that reconciles the premium, such as schedule 10 of the T1 or the T2204.
    public ComputationTrace TraceOn(string form, string insurableEarningsLine, string premiumLine) => new(
    [
        new(InsurableEarningsLine, "Rémunération assurable", form, insurableEarningsLine, InsurableEarnings),
        new(PremiumLine, "Cotisation de l'employé à l'assurance-emploi", form, premiumLine, Premium),
    ]);
}
