using System.Globalization;
using OttawaVsGatineau.Domain.Comparison;
using OttawaVsGatineau.Domain.Taxation;
using OttawaVsGatineau.Features.Housing;

namespace OttawaVsGatineau.Features.Comparison;

// The codes by which the API reads and writes the household of a comparison: the workplace of the adult, the city of the establishment
// of its employer, as data/reference-cases/README.md writes it in the household of a case (ottawa, gatineau), and the direction of a
// line, whether the household pays it or receives it (paid, received; task 2.15); the code of each household archetype, with the name
// and the description that the site shows (task 4.2); and the query string of GET /comparisons that compares a household (QueryOf).
public static class ComparisonNames
{
    public const string Paid = "paid";

    public const string Received = "received";

    // Every code of a direction, in the order of the enumeration.
    public static readonly IReadOnlyList<string> Directions = [Paid, Received];

    public const string Ottawa = "ottawa";

    public const string Gatineau = "gatineau";

    // Every code of a workplace, in the order of the enumeration.
    public static readonly IReadOnlyList<string> Workplaces = [Ottawa, Gatineau];

    public static string NameOf(Workplace workplace) =>
        workplace switch
        {
            Workplace.Ottawa => Ottawa,
            Workplace.Gatineau => Gatineau,
            _ => throw new ArgumentOutOfRangeException(nameof(workplace), workplace, "Not a workplace."),
        };

    public static string NameOf(LineDirection direction) =>
        direction switch
        {
            LineDirection.Paid => Paid,
            LineDirection.Received => Received,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Not a direction of a line."),
        };

    // The workplace of that code, exactly as written (lowercase); null for any other text.
    public static Workplace? WorkplaceOf(string? code) =>
        code switch
        {
            Ottawa => Workplace.Ottawa,
            Gatineau => Workplace.Gatineau,
            _ => null,
        };

    // The codes of the household archetypes (task 4.2; decision of the maintainer of 2026-11-27, docs/product/roadmap.md, phase 4).
    public const string SinglePerson = "personne-seule";

    public const string CoupleWithoutChildren = "couple-sans-enfant";

    // The couples with one child and with three children (task 5.28; decision of the maintainer of 2026-12-04), on each side of the
    // family with childcare: the same two incomes, one, two or three children.
    public const string CoupleWithOneChild = "couple-un-enfant";

    public const string FamilyWithChildcare = "famille-garderie";

    public const string CoupleWithThreeChildren = "couple-trois-enfants";

    public const string Commuter = "navetteur";

    public const string ReverseCommuter = "cas-inverse";

    // The household of the maintainer as an owner (task 5.21; decision of the maintainer of 2026-11-30, docs/design/maquette/README.md).
    public const string OwnerFamily = "famille-proprietaire";

    // Every code of a household archetype, in the order that GET /comparisons/archetypes lists them.
    public static readonly IReadOnlyList<string> Archetypes = 
    [
        SinglePerson, CoupleWithoutChildren, CoupleWithOneChild, FamilyWithChildcare, CoupleWithThreeChildren, Commuter, ReverseCommuter, OwnerFamily,
    ];

    // The name that the site shows of each household archetype, and its description, by its code: texts, not cited values, as the names
    // of the neighbourhoods in HousingNames. A description says who the household is, never a figure: the income, the ages, the days and
    // the kilometres of the household are those of its request, which the response of GET /comparisons echoes, so that no figure is
    // written twice. A test checks that each archetype has its name and its description here, and that each code here is an archetype.
    private static readonly IReadOnlyDictionary<string, (string Name, string Description)> ArchetypeTexts = new Dictionary<string, (string, string)>
    {
        [SinglePerson] = (
            "Personne seule",
            "Une personne seule, sans enfant, salariée du côté de la rivière où elle habite, locataire d'un appartement d'une chambre au loyer moyen de sa ville, chauffage compris, sans auto ni transport en commun."),
        [CoupleWithoutChildren] = (
            "Couple sans enfant",
            "Un couple de deux salariés, sans enfant, chacun employé du côté de la rivière où le couple habite, locataire d'un appartement de deux chambres au loyer moyen de sa ville, chauffage non compris, avec une auto."),
        [CoupleWithOneChild] = (
            "Couple avec un enfant",
            "Un couple de deux salariés et leur jeune enfant, gardé à temps plein en place subventionnée, chacun des parents employé du côté de la rivière où la famille habite, locataire d'un appartement de deux chambres au loyer moyen de sa ville, chauffage non compris, avec une auto."),
        [FamilyWithChildcare] = (
            "Famille avec deux enfants en garderie",
            "Un couple de deux salariés et leurs deux jeunes enfants, gardés à temps plein en place subventionnée, chacun des parents employé du côté de la rivière où la famille habite, locataire d'un appartement de trois chambres ou plus au loyer moyen de sa ville, chauffage non compris, avec deux autos."),
        [CoupleWithThreeChildren] = (
            "Couple avec trois enfants",
            "Un couple de deux salariés et leurs trois enfants, le plus jeune gardé à temps plein en place subventionnée, les deux autres à l'école, chacun des parents employé du côté de la rivière où la famille habite, locataire d'un appartement de trois chambres ou plus au loyer moyen de sa ville, chauffage non compris, avec deux autos."),
        [Commuter] = (
            "Navetteur vers Ottawa",
            "Une personne seule, sans enfant, dont l'employeur est à Ottawa et qui se rend au bureau en transport en commun, en télétravail les autres jours, locataire d'un appartement d'une chambre au loyer moyen de sa ville, chauffage compris, sans auto : à Gatineau, elle traverse la rivière pour travailler."),
        [ReverseCommuter] = (
            "Navetteur vers Gatineau",
            "Une personne seule, sans enfant, dont l'employeur est à Gatineau et qui se rend au bureau en transport en commun, en télétravail les autres jours, locataire d'un appartement d'une chambre au loyer moyen de sa ville, chauffage compris, sans auto : à Ottawa, elle traverse la rivière pour travailler."),
        [OwnerFamily] = (
            "Famille propriétaire",
            "Un couple dont un seul adulte est salarié, employé du côté de la rivière où la famille habite, et leur enfant d'âge scolaire, propriétaires d'une maison unifamiliale existante achetée dans l'année, au prix qu'elle coûte de chaque côté, qui n'est pas leur premier logement, avec une auto."),
    };

    // The name that the site shows of the household archetype of that code; null for any other code.
    public static string? ArchetypeNameOf(string code) => ArchetypeTexts.TryGetValue(code, out var texts) ? texts.Name : null;

    // The description that the site shows of the household archetype of that code; null for any other code.
    public static string? ArchetypeDescriptionOf(string code) => ArchetypeTexts.TryGetValue(code, out var texts) ? texts.Description : null;

    // The query string of GET /comparisons that compares that household, without its leading '?', each parameter that the household has
    // in the order of CompareHouseholdsQuery: year, income, workplace, secondIncome, secondWorkplace, one child per child (its age, then
    // for a child in care its days per week, then for a place that is not subsidized its daily rate, separated by commas), bedrooms,
    // ottawaNeighbourhood, gatineauNeighbourhood, heatingIncluded, one car per car, transitTeleworkDays and secondTransitTeleworkDays, then
// for a house (task 5.20) ottawaHomePrice, gatineauHomePrice and firstHome. A
    // parameter that the household does not have is left out, and every value is a code or a number that needs no escaping, such as
    // year=2026&income=55000&bedrooms=one-bedroom&heatingIncluded=true. The site shares it as the URL of the simulator, and the validator
    // and the handler of GET /comparisons read it back into the same household (tested). A household with an annual rent of its own has
    // no query string: GET /comparisons never reads one (task 2.10), and the rent comes from the neighbourhood of a dwelling.
    public static string QueryOf(Household household)
    {
        ArgumentNullException.ThrowIfNull(household);
        if (household.AnnualRent is not null)
            throw new ArgumentException($"GET /comparisons reads no annual rent of a household ({household.AnnualRent}): give it a dwelling instead.", nameof(household));

        var parameters = new List<(string Key, string Value)> { ("year", household.Year.ToString(CultureInfo.InvariantCulture)) };
        var first = household.Adults[0];
        parameters.Add(("income", AmountOf(first.EmploymentIncome)));
        if (first.Workplace is { } workplace)
            parameters.Add(("workplace", NameOf(workplace)));
        if (household.IsCouple)
        {
            var second = household.Adults[1];
            parameters.Add(("secondIncome", AmountOf(second.EmploymentIncome)));
            if (second.Workplace is { } secondWorkplace)
                parameters.Add(("secondWorkplace", NameOf(secondWorkplace)));
        }

        foreach (var child in household.Children)
        {
            var token = child.Age.ToString(CultureInfo.InvariantCulture);
            if (child.Childcare is { } childcare)
            {
                token += "," + childcare.DaysPerWeek.ToString(CultureInfo.InvariantCulture);
                if (childcare.DailyRate is { } rate)
                    token += "," + AmountOf(rate);
            }

            parameters.Add(("child", token));
        }

        if (household.Dwelling is { } dwelling)
        {
            parameters.Add(("bedrooms", HousingNames.NameOf(dwelling.Bedrooms)));
            if (dwelling.OttawaNeighbourhood is { } ottawa)
                parameters.Add(("ottawaNeighbourhood", ottawa));
            if (dwelling.GatineauNeighbourhood is { } gatineau)
                parameters.Add(("gatineauNeighbourhood", gatineau));
            parameters.Add(("heatingIncluded", dwelling.HeatingIncluded ? "true" : "false"));
        }

        parameters.AddRange(household.Cars.Select(car => ("car", car.AnnualKilometres.ToString(CultureInfo.InvariantCulture))));
        if (first.Transit is { } transit)
            parameters.Add(("transitTeleworkDays", transit.TeleworkDaysPerWeek.ToString(CultureInfo.InvariantCulture)));
        if (household.IsCouple && household.Adults[1].Transit is { } secondTransit)
            parameters.Add(("secondTransitTeleworkDays", secondTransit.TeleworkDaysPerWeek.ToString(CultureInfo.InvariantCulture)));
        if (household.Home is { } home)
        {
            parameters.Add(("ottawaHomePrice", AmountOf(home.OttawaPrice)));
            parameters.Add(("gatineauHomePrice", AmountOf(home.GatineauPrice)));
            parameters.Add(("firstHome", home.FirstHome ? "true" : "false"));
        }

        return string.Join("&", parameters.Select(parameter => $"{parameter.Key}={parameter.Value}"));
    }

    // An amount in dollars and cents (Money has no fraction of a cent) as the query string writes it: without trailing zeros of its cents,
    // 55000 or 54.5.
    private static string AmountOf(Money amount) => amount.Amount.ToString("0.##", CultureInfo.InvariantCulture);
}
