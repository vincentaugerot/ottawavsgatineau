using OttawaVsGatineau.Domain.Taxation;

namespace OttawaVsGatineau.Domain.Housing;

// The average monthly rents of a neighbourhood or of a city by number of bedrooms (data/<year>/<city>/rent.json; decision of the
// maintainer of 2026-11-26, task 3.1): those of the Rental Market Survey of the SCHL, null for a cell that the SCHL suppresses (**),
// which the simulator never estimates.
public sealed record MonthlyRents
{
    public MonthlyRents(Money? studio, Money? oneBedroom, Money? twoBedrooms, Money? threeBedroomsOrMore)
    {
        foreach (var (rent, bedrooms) in new[] { (studio, "a studio"), (oneBedroom, "one bedroom"), (twoBedrooms, "two bedrooms"), (threeBedroomsOrMore, "three bedrooms or more") })
        {
            if (rent is not null && rent <= Money.Zero)
                throw new DomainException($"The monthly rent of {bedrooms}, {rent}, is not above zero.");
        }

        Studio = studio;
        OneBedroom = oneBedroom;
        TwoBedrooms = twoBedrooms;
        ThreeBedroomsOrMore = threeBedroomsOrMore;
    }

    public Money? Studio { get; }
    public Money? OneBedroom { get; }
    public Money? TwoBedrooms { get; }
    public Money? ThreeBedroomsOrMore { get; }

    // The monthly rent of that number of bedrooms; null when the source publishes none.
    public Money? For(Bedrooms bedrooms) =>
        bedrooms switch
        {
            Bedrooms.Studio => Studio,
            Bedrooms.OneBedroom => OneBedroom,
            Bedrooms.TwoBedrooms => TwoBedrooms,
            Bedrooms.ThreeBedroomsOrMore => ThreeBedroomsOrMore,
            _ => throw new DomainException($"The number of bedrooms {(int)bedrooms} is not one of the columns of the rents."),
        };

    // The numbers of bedrooms whose rent is published, in their order.
    public IReadOnlyList<Bedrooms> Published => [.. Enum.GetValues<Bedrooms>().Where(bedrooms => For(bedrooms) is not null)];
}
