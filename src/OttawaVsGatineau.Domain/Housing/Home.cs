using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The house that a household owns (docs/product/spec.md, section 3; data/reference-cases/README.md, home; decision of the maintainer of
// 2026-11-30, task 5.17): the price of the house it aims at on each side, an existing single family house bought in the year, without GST
// nor HST, in whole dollars, and whether it is its first home. The house uses the energy of the average house of its province, heated with
// natural gas in Ottawa and with electricity in Gatineau; its mortgage and its insurance are not counted.
public sealed record Home
{
    // The bounds of the price of a house that GET /comparisons accepts (task 5.20).
    public static readonly Money MinimumPrice = new(50_000m);
    public static readonly Money MaximumPrice = new(10_000_000m);

    public Home(Money ottawaPrice, Money gatineauPrice, bool firstHome)
    {
        foreach (var (price, side) in new[] { (ottawaPrice, "Ottawa"), (gatineauPrice, "Gatineau") })
        {
            if (price is null)
                throw new DomainException($"A house needs its price in {side}.");
            if (price < MinimumPrice || price > MaximumPrice || decimal.Truncate(price.Amount) != price.Amount)
                throw new DomainException($"The price of a house in {side}, {price}, is not whole dollars from {MinimumPrice} to {MaximumPrice}.");
        }

        OttawaPrice = ottawaPrice;
        GatineauPrice = gatineauPrice;
        FirstHome = firstHome;
    }

    public Money OttawaPrice { get; }
    public Money GatineauPrice { get; }
    public bool FirstHome { get; }
}
