using OttawaVsGatineau.Domain.Housing;
using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Transportation;

// A reduction of the registration of a passenger car in Quebec (data/<year>/quebec/vehicle.json, $.registrationReduction.periods): its
// amount per car, on the renewals of the months of its period of effect. The renewals are spread over every month of a year and the
// household has no name to place its own: the comparison counts the reduction by the months of its period that fall in the calendar
// year (decision 3 of the maintainer of 2026-11-26, docs/research/auto.md), 4/12 in 2026.
public sealed record RegistrationReduction
{
    public RegistrationReduction(EffectivePeriod period, Money amount)
    {
        if (period is null)
            throw new DomainException("A reduction of the registration needs its period of effect.");
        if (amount is null || amount < Money.Zero)
            throw new DomainException($"The amount of a reduction of the registration, {amount}, is missing or negative.");

        Period = period;
        Amount = amount;
    }

    public EffectivePeriod Period { get; }
    public Money Amount { get; }

    // Its share in that year for one car, not rounded: its amount times the months of its period in the year over 12.
    public decimal PerCarIn(int year) => Amount.Amount * Period.MonthsIn(year) / 12m;
}
