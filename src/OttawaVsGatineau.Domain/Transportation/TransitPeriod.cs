using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// The adult fares of a transit network over one period of effect (data/<year>/<city>/transit.json, $.periods, task 3.12): the monthly
// pass and the single fare paid by card (Presto at OC Transpo, the electronic purse at the STO).
public sealed record TransitPeriod
{
    public TransitPeriod(EffectivePeriod period, Money adultMonthlyPass, Money adultSingleFare)
    {
        if (period is null)
            throw new DomainException("The fares of a transit network need their period of effect.");
        if (adultMonthlyPass is null || adultMonthlyPass <= Money.Zero)
            throw new DomainException($"The monthly pass of an adult, {adultMonthlyPass}, is missing or not above zero.");
        if (adultSingleFare is null || adultSingleFare <= Money.Zero)
            throw new DomainException($"The single fare of an adult, {adultSingleFare}, is missing or not above zero.");

        Period = period;
        AdultMonthlyPass = adultMonthlyPass;
        AdultSingleFare = adultSingleFare;
    }

    public EffectivePeriod Period { get; }
    public Money AdultMonthlyPass { get; }
    public Money AdultSingleFare { get; }
}
