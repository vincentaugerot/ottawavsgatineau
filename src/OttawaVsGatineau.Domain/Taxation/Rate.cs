using System.Globalization;

namespace OttawaVsGatineau.Domain.Taxation;

// A rate as a fraction between 0 and 1 inclusive, such as 0.0495 for 4.95 %, the convention of the files of data/ (data/README.md).
public sealed record Rate
{
    public Rate(decimal fraction)
    {
        if (fraction is < 0m or > 1m)
            throw new DomainException($"The rate {fraction.ToString(CultureInfo.InvariantCulture)} is not a fraction between 0 and 1.");

        Fraction = fraction;
    }

    public decimal Fraction { get; }

    // This rate of an amount, rounded to the cent with the rule of the Canada Revenue Agency: 26 500,00 $ at 0.0495 is 1 311,75 $.
    public Money Of(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        return Money.RoundedToCentHalfUp(amount.Amount * Fraction);
    }
}
