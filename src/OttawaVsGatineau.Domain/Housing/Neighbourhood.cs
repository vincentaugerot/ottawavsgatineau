using System.Text.RegularExpressions;

namespace OttawaVsGatineau.Domain.Housing;

// A neighbourhood of a city (decision of the maintainer of 2026-11-26, task 3.1): one of the neighbourhoods of the portal of the SCHL
// inside the city that publishes at least one rent, its city, its code, the kebab-case of its key in data/<year>/<city>/rent.json
// (orleans-est for orleansEst, data/README.md, "Loyers et quartiers"), which the API reads and writes, and the name that the site shows.
public sealed partial record Neighbourhood
{
    public Neighbourhood(City city, string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Code cannot be blank.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name cannot be blank.");
        if (!Enum.IsDefined(city))
            throw new DomainException($"The city {(int)city} of the neighbourhood {code} is neither Ottawa nor Gatineau.");
        if (!CodeFormat().IsMatch(code))
            throw new DomainException($"The code '{code}' of a neighbourhood is not words of lowercase letters and digits joined by single hyphens, such as orleans-est.");
        if (name != name.Trim())
            throw new DomainException($"The name of the neighbourhood {code} starts or ends with a space.");

        City = city;
        Code = code;
        Name = name;
    }

    public City City { get; }
    public string Code { get; }
    public string Name { get; }

    // Whether a text is written as the code of a neighbourhood, words of lowercase letters and digits joined by single hyphens.
    public static bool IsCode(string? text) => text is not null && CodeFormat().IsMatch(text);

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex CodeFormat();
}
