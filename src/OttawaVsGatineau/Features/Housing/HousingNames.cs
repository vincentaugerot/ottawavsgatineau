using System.Text;
using OttawaVsGatineau.Domain.Housing;

namespace OttawaVsGatineau.Features.Housing;

// The codes by which the API reads and writes the housing of a household (task 3.6), as data/reference-cases/README.md writes the
// dwelling of a case: the number of bedrooms (studio, one-bedroom, two-bedrooms, three-bedrooms-or-more), the city of a neighbourhood
// (ottawa, gatineau), and the code of a neighbourhood, the kebab-case of its key in data/<year>/<city>/rent.json (orleans-est for
// orleansEst), with the name that the site shows. Each value keeps one code in the whole API: GET /housing/neighbourhoods and GET
// /comparisons both read and write these.
public static class HousingNames
{
    public const string Studio = "studio";

    public const string OneBedroom = "one-bedroom";

    public const string TwoBedrooms = "two-bedrooms";

    public const string ThreeBedroomsOrMore = "three-bedrooms-or-more";

    // Every code of a number of bedrooms, in the order of the enumeration.
    public static readonly IReadOnlyList<string> AllBedrooms = [Studio, OneBedroom, TwoBedrooms, ThreeBedroomsOrMore];

    public const string Ottawa = "ottawa";

    public const string Gatineau = "gatineau";

    // Every code of a city, in the order of the enumeration.
    public static readonly IReadOnlyList<string> Cities = [Ottawa, Gatineau];

    // The name that the site shows of each neighbourhood, by its city and its code (decision of tasks 3.2 and 3.6): the name of its row
    // in the tables of the SCHL, as the quote of each of its rents begins, but for the typo of the SCHL in Orléans (Es)t, written Orléans
    // Est. A test checks that each neighbourhood of the rent files has its name here, and that each name gives back its key.
    private static readonly IReadOnlyDictionary<(City City, string Code), string> DisplayNames = new Dictionary<(City, string), string>
    {
        [(City.Ottawa, "alta-vista")] = "Alta Vista",
        [(City.Ottawa, "barrhaven")] = "Barrhaven/Nepean (zones rurales)",
        [(City.Ottawa, "basse-ville")] = "Basse-ville",
        [(City.Ottawa, "bayshore")] = "Bayshore/Crystal Beach/West College",
        [(City.Ottawa, "beacon-hill")] = "Beacon Hill/Cyrville",
        [(City.Ottawa, "britannia")] = "Britannia/Lincoln Heights",
        [(City.Ottawa, "carlington")] = "Carlington",
        [(City.Ottawa, "centre-ville")] = "Centre-ville",
        [(City.Ottawa, "centre-ville-ouest")] = "Centre-ville Ouest/Fisher Park",
        [(City.Ottawa, "cote-de-sable")] = "Côte-de-Sable",
        [(City.Ottawa, "glebe")] = "Glebe",
        [(City.Ottawa, "gloucester")] = "Gloucester/Orléans (Ouest)",
        [(City.Ottawa, "hampton-park")] = "Hampton Park",
        [(City.Ottawa, "hunt-club")] = "Hunt Club/South Keys",
        [(City.Ottawa, "iris")] = "Iris/Queensway Terrace/Whitehaven",
        [(City.Ottawa, "kanata")] = "Kanata/Stittsville",
        [(City.Ottawa, "knoxdale")] = "Knoxdale/Merivale/East College",
        [(City.Ottawa, "new-edinburgh")] = "New Edinburgh/Manor Park/Rockcliffe Park",
        [(City.Ottawa, "orleans-est")] = "Orléans Est/Ottawa (zones rurales Est)",
        [(City.Ottawa, "overbrook")] = "Overbrook/Castle Heights",
        [(City.Ottawa, "quartier-chinois")] = "Quartier chinois/Hintonburg",
        [(City.Ottawa, "vanier")] = "Vanier",
        [(City.Ottawa, "vieil-ottawa-sud")] = "Vieil Ottawa-Sud",
        [(City.Ottawa, "westboro-nord")] = "Westboro Nord/Pré Tunney",
        [(City.Ottawa, "westboro-sud")] = "Westboro Sud",
        [(City.Gatineau, "centre-ville")] = "Centre-ville",
        [(City.Gatineau, "du-moulin")] = "Du Moulin",
        [(City.Gatineau, "lac-deschenes")] = "Lac-Deschênes",
        [(City.Gatineau, "lac-des-fees")] = "Lac-des-Fées/Mont-Bleu/Hautes-Plaines",
        [(City.Gatineau, "le-plateau")] = "Le Plateau",
        [(City.Gatineau, "les-golfs")] = "Les Golfs",
        [(City.Gatineau, "masson-angers")] = "Masson-Angers",
        [(City.Gatineau, "riviere-blanche")] = "Rivière-Blanche",
        [(City.Gatineau, "riviere-gatineau")] = "Rivière-Gatineau/Les Rapides",
    };

    // The neighbourhoods that face each other across the river (task 4.8), each pair the code of a neighbourhood of Ottawa and that of a
    // neighbourhood of Gatineau: an editorial choice of the maintainer ("Avant de créer les tâches" of phase 4 in
    // docs/product/roadmap.md), never a cited value, as the names above. Each pair was checked on the map of the neighbourhoods of the
    // SCHL (docs/research/quartiers-voisins.md): two neighbourhoods whose limits meet on the river, the border of the provinces. A
    // neighbourhood belongs to one pair at most, and a test checks that both publish a rent for one number of bedrooms at least. The
    // maintainer chose these four on 2026-11-27, the two in the middle in place of two pairs of the roadmap that do not face each other.
    public static readonly IReadOnlyList<(string Ottawa, string Gatineau)> AcrossPairs =
    [
        ("centre-ville", "centre-ville"),
        ("westboro-nord", "lac-des-fees"),
        ("new-edinburgh", "riviere-gatineau"),
        ("orleans-est", "masson-angers"),
    ];

    // The code of the neighbourhood across the river from the neighbourhood of that code in that city, in its pair; null without one.
    public static string? AcrossOf(City city, string code) =>
        city switch
        {
            City.Ottawa => AcrossPairs.Where(pair => pair.Ottawa == code).Select(pair => pair.Gatineau).FirstOrDefault(),
            City.Gatineau => AcrossPairs.Where(pair => pair.Gatineau == code).Select(pair => pair.Ottawa).FirstOrDefault(),
            _ => null,
        };

    // Every neighbourhood that has a name, by its city and its code.
    public static IReadOnlyCollection<(City City, string Code)> Named => [.. DisplayNames.Keys];

    // The name that the site shows of the neighbourhood of that code in that city; null when it has none.
    public static string? DisplayNameOf(City city, string code) => DisplayNames.GetValueOrDefault((city, code));

    public static string NameOf(Bedrooms bedrooms) =>
        bedrooms switch
        {
            Bedrooms.Studio => Studio,
            Bedrooms.OneBedroom => OneBedroom,
            Bedrooms.TwoBedrooms => TwoBedrooms,
            Bedrooms.ThreeBedroomsOrMore => ThreeBedroomsOrMore,
            _ => throw new ArgumentOutOfRangeException(nameof(bedrooms), bedrooms, "Not a number of bedrooms."),
        };

    public static string NameOf(City city) =>
        city switch
        {
            City.Ottawa => Ottawa,
            City.Gatineau => Gatineau,
            _ => throw new ArgumentOutOfRangeException(nameof(city), city, "Not a city."),
        };

    // The number of bedrooms of that code, exactly as written (lowercase); null for any other text.
    public static Bedrooms? BedroomsOf(string? code) =>
        code switch
        {
            Studio => Bedrooms.Studio,
            OneBedroom => Bedrooms.OneBedroom,
            TwoBedrooms => Bedrooms.TwoBedrooms,
            ThreeBedroomsOrMore => Bedrooms.ThreeBedroomsOrMore,
            _ => null,
        };

    // The city of that code, exactly as written (lowercase); null for any other text.
    public static City? CityOf(string? code) =>
        code switch
        {
            Ottawa => City.Ottawa,
            Gatineau => City.Gatineau,
            _ => null,
        };

    // The code of a neighbourhood of the API from its key in data/ (data/README.md, "Loyers et quartiers"): its camelCase words in
    // lowercase, joined by hyphens, such as orleans-est for orleansEst.
    public static string CodeOf(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var code = new StringBuilder(key.Length + 4);
        foreach (var character in key)
        {
            if (char.IsUpper(character))
                code.Append('-').Append(char.ToLowerInvariant(character));
            else
                code.Append(character);
        }

        return code.ToString();
    }
}
