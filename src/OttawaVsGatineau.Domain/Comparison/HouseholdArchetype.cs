using System.Text.RegularExpressions;

namespace OttawaVsGatineau.Domain.Comparison;

// A household archetype of a year (docs/product/spec.md, section 5; task 4.2): a household that the maintainer chose to show, compared
// on both sides of the river by one request of GET /comparisons, its code, such as personne-seule, the household of the year, and the
// identifier of the reference case that checks each side of it (data/reference-cases/<year>/<case>.json, docs/architecture.md, D5), its
// Ottawa case first. Its name and its description are texts of the site, not values of the domain: the contract of the module holds
// them by its code (ComparisonNames).
public sealed partial record HouseholdArchetype
{
    public HouseholdArchetype(string code, Household household, string ottawaCase, string gatineauCase)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Code cannot be blank.");
        if (string.IsNullOrWhiteSpace(ottawaCase))
            throw new DomainException("OttawaCase cannot be blank.");
        if (string.IsNullOrWhiteSpace(gatineauCase))
            throw new DomainException("GatineauCase cannot be blank.");
        if (household is null)
            throw new DomainException($"The household archetype '{code}' needs its household.");
        if (!IsCode(code))
            throw new DomainException($"The code '{code}' of a household archetype is not words of lowercase letters and digits joined by single hyphens, such as personne-seule.");
        if (!IsCode(ottawaCase) || !ottawaCase.StartsWith(OttawaCasePrefix, StringComparison.Ordinal))
            throw new DomainException($"The Ottawa case '{ottawaCase}' of the household archetype '{code}' is not the identifier of a case of Ottawa, such as {OttawaCasePrefix}single-55000.");
        if (!IsCode(gatineauCase) || !gatineauCase.StartsWith(GatineauCasePrefix, StringComparison.Ordinal))
            throw new DomainException($"The Gatineau case '{gatineauCase}' of the household archetype '{code}' is not the identifier of a case of Gatineau, such as {GatineauCasePrefix}single-55000.");

        Code = code;
        Household = household;
        OttawaCase = ottawaCase;
        GatineauCase = gatineauCase;
    }

    // The identifier of a reference case names its side first (data/reference-cases/README.md).
    public const string OttawaCasePrefix = "ottawa-";

    public const string GatineauCasePrefix = "gatineau-";

    public string Code { get; }
    public Household Household { get; }
    public string OttawaCase { get; }
    public string GatineauCase { get; }

    // The tax year of the archetype, that of its household.
    public int Year => Household.Year;

    // Words of lowercase letters and digits joined by single hyphens, such as personne-seule or ottawa-transport-single-55000.
    private static bool IsCode(string text) => CodePattern().IsMatch(text);

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex CodePattern();
}
