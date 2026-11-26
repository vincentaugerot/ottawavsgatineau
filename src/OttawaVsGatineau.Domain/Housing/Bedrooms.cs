namespace OttawaVsGatineau.Domain.Housing;

// The number of bedrooms of a rented dwelling, the four columns of the tables of rents of the SCHL (data/README.md, "Loyers et
// quartiers"): a studio, one bedroom, two bedrooms, three bedrooms or more.
public enum Bedrooms
{
    Studio = 1,
    OneBedroom = 2,
    TwoBedrooms = 3,
    ThreeBedroomsOrMore = 4,
}
