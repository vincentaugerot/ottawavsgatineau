namespace OttawaVsGatineau.Domain.Housing;

// The prices of rate D of Hydro-Québec for one period of effect (data/<year>/gatineau/electricity.json, $.periods[]): the system access
// charge per day, the price per kWh of the first block and that of the rest of the energy.
public sealed record HydroQuebecPeriod
{
    public HydroQuebecPeriod(EffectivePeriod period, decimal dailyAccessFee, decimal firstBlockPrice, decimal remainingPrice)
    {
        if (period is null)
            throw new DomainException("The prices of rate D need their period of effect.");
        if (dailyAccessFee < 0m || firstBlockPrice < 0m || remainingPrice < 0m)
            throw new DomainException(
                $"The prices of rate D, {dailyAccessFee} $ a day, {firstBlockPrice} $ and {remainingPrice} $ per kWh, are never negative.");

        Period = period;
        DailyAccessFee = dailyAccessFee;
        FirstBlockPrice = firstBlockPrice;
        RemainingPrice = remainingPrice;
    }

    public EffectivePeriod Period { get; }
    public decimal DailyAccessFee { get; }
    public decimal FirstBlockPrice { get; }
    public decimal RemainingPrice { get; }
}
