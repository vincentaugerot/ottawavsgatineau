namespace OttawaVsGatineau.Domain.Taxation;

// The premium of an employee to the Quebec parental insurance plan for one year, from QpipParameters.PremiumOn: the insurable earnings,
// the premium, and their trace under the line identifiers of the reference cases (data/reference-cases/README.md), on line 31205 of
// the T1, then the amount of the federal credit that it gives with its share.
public sealed record QpipPremium
{
    public const string InsurableEarningsLine = "qpip.insurable-earnings";

    public const string PremiumLine = "qpip.premium";

    public const string Form = "t1";

    public QpipPremium(Money insurableEarnings, Money premium, Rate federalCreditShare)
    {
        if (insurableEarnings is null || insurableEarnings < Money.Zero)
            throw new DomainException($"The insurable earnings of the QPIP, {insurableEarnings}, are missing or negative.");
        if (premium is null || premium < Money.Zero)
            throw new DomainException($"The premium of the QPIP, {premium}, is missing or negative.");
        if (premium > insurableEarnings)
            throw new DomainException($"The premium of the QPIP, {premium}, is above its insurable earnings, {insurableEarnings}.");

        InsurableEarnings = insurableEarnings;
        Premium = premium;
        FederalCreditShare = federalCreditShare
            ?? throw new DomainException("The premium of the QPIP needs the share that the federal income tax credits.");
    }

    // The insurable earnings, up to the maximum (box 56 of the T4, box I of the relevé 1).
    public Money InsurableEarnings { get; }

    // The premium of the employee (box 55 of the T4, box H of the relevé 1).
    public Money Premium { get; }

    public Rate FederalCreditShare { get; }

    // The premium that gives the federal non-refundable credit (T1, line 31205).
    public Money FederalCreditAmount => FederalCreditShare.Of(Premium);

    public ComputationTrace Trace => TraceOn(Form, "31205 (case 56 du T4)", "31205 (case 55 du T4)");

    // The trace on another form that reconciles the premium, such as the T2204 of a resident outside Quebec.
    public ComputationTrace TraceOn(string form, string insurableEarningsLine, string premiumLine) => new(
    [
        new(InsurableEarningsLine, "Gains assurables du RQAP", form, insurableEarningsLine, InsurableEarnings),
        new(PremiumLine, "Cotisation de l'employé au RQAP", form, premiumLine, Premium),
    ]);
}
