namespace OttawaVsGatineau.Domain.Transportation;

// How an adult who works goes to its office by public transit (docs/product/spec.md, section 3; data/reference-cases/README.md,
// transit): its telework days per week, 0 to 5, which change neither its taxes nor its contributions (complement of D5) but only its
// trips. The rule proposed by task 3.12 (docs/research/transport-en-commun.md, section 4): its days at the office, 5 less its telework
// days, each a round trip, 52 weeks a year, without holidays.
public sealed record TransitCommute
{
    public const int WorkingDaysPerWeek = 5;

    public const int WeeksPerYear = 52;

    public TransitCommute(int teleworkDaysPerWeek)
    {
        if (teleworkDaysPerWeek is < 0 or > WorkingDaysPerWeek)
            throw new DomainException($"The telework days of an adult, {teleworkDaysPerWeek} a week, are not between 0 and {WorkingDaysPerWeek}.");

        TeleworkDaysPerWeek = teleworkDaysPerWeek;
    }

    public int TeleworkDaysPerWeek { get; }

    // Its days at the office in a week.
    public int OfficeDaysPerWeek => WorkingDaysPerWeek - TeleworkDaysPerWeek;

    // The fares of its year, one round trip each day at the office: 2 times its days times 52.
    public int TripsPerYear => 2 * OfficeDaysPerWeek * WeeksPerYear;
}
