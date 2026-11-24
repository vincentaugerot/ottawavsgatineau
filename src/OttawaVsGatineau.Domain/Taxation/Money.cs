using System.Globalization;

namespace OttawaVsGatineau.Domain.Taxation;

// An amount in Canadian dollars, in dollars and cents: never more than two decimals. It may be negative, such as the gap between two
// sides of a comparison; the calculations that must never go below zero say so with AtLeastZero. An exact amount with more decimals,
// such as a product, becomes a Money through a named rounding rule only, never through the constructor.
public sealed record Money : IComparable<Money>
{
    public static readonly Money Zero = new(0m);

    public Money(decimal amount)
    {
        if (decimal.Round(amount, 2) != amount)
            throw new DomainException($"The amount {amount.ToString(CultureInfo.InvariantCulture)} $ has more than two decimals: round it with a named rule.");

        Amount = amount;
    }

    public decimal Amount { get; }

    // The rounding rule of the Canada Revenue Agency for every amount of its forms (T4127, page 9; data/reference-cases/README.md): the
    // exact amount rounded to the cent, the second decimal rounded up when the third is five or more. A negative amount is rounded
    // symmetrically, its half away from zero. Revenu Québec writes no rule, and the reference cases apply this one too.
    public static Money RoundedToCentHalfUp(decimal exact) => new(decimal.Round(exact, 2, MidpointRounding.AwayFromZero));

    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);

    public static Money operator -(Money left, Money right) => new(left.Amount - right.Amount);

    public static bool operator <(Money left, Money right) => left.CompareTo(right) < 0;

    public static bool operator >(Money left, Money right) => left.CompareTo(right) > 0;

    public static bool operator <=(Money left, Money right) => left.CompareTo(right) <= 0;

    public static bool operator >=(Money left, Money right) => left.CompareTo(right) >= 0;

    // The lesser of two amounts, as a form writes "the lesser of line 1 and line 2".
    public static Money Min(Money left, Money right) => left <= right ? left : right;

    public static Money Max(Money left, Money right) => left >= right ? left : right;

    // This amount, or zero when it is negative, as a form writes "if negative, enter 0".
    public Money AtLeastZero() => Max(this, Zero);

    public int CompareTo(Money? other) =>
        other is null ? 1 : Amount.CompareTo(other.Amount);

    // The amount with its two decimals in the Canadian French format of the worksheets, such as "1 311,75 $".
    public override string ToString() =>
        Amount.ToString("#,##0.00", Format) + " $";

    private static readonly NumberFormatInfo Format = new() { NumberGroupSeparator = " ", NumberDecimalSeparator = ",", NegativeSign = "-" };
}
