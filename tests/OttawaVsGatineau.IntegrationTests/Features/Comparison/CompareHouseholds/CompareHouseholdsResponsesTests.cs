using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.IntegrationTests.Features.Sources;

namespace OttawaVsGatineau.IntegrationTests.Features.Comparison.CompareHouseholds;

// The responses of GET /comparisons kept byte for byte (task 5.2, ApiResponses): the household of each of the 62 reference cases of
// 2026, the 6 of an owner with its house at the price of each side (task 5.20), with the workplace of each adult, then without (and without its public transit, which needs the workplace), the eight household
// archetypes by their query, and a series of 400, one per field, the parameter that does not read as its type included.
public sealed class CompareHouseholdsResponsesTests(PostgresDatabase database)
{
    private const string Year = "2026";

    [Fact]
    public Task Keeps_every_response_of_2026() =>
        ApiResponses.VerifyAsync(database, typeof(CompareHouseholdsResponsesTests), services => [.. Cases(), .. Archetypes(services), .. Refusals()]);

    private static IEnumerable<ApiRequest> Cases()
    {
        var folder = Path.Combine(RepositoryData.Root().FullName, "data", "reference-cases", Year);
        foreach (var file in Directory.EnumerateFiles(folder, "*.json").Order(StringComparer.Ordinal))
        {
            using var json = JsonDocument.Parse(File.ReadAllBytes(file));
            var @case = json.RootElement;
            var id = @case.GetProperty("id").GetString()!;
            var side = @case.GetProperty("side").GetString()!;
            var household = @case.GetProperty("household");
            yield return ApiRequest.Get($"case-{id}", $"/comparisons?{QueryOf(id, household, side, withWorkplace: true)}");
            yield return ApiRequest.Get($"case-{id}-without-workplace", $"/comparisons?{QueryOf(id, household, side, withWorkplace: false)}");
        }
    }

    // The eight household archetypes of 2026 by the query that the site sends for each (ComparisonNames.QueryOf), the household that
    // the page of each archetype shows.
    private static IEnumerable<ApiRequest> Archetypes(IServiceProvider services) =>
        services.GetRequiredService<HouseholdArchetypes>().Of(int.Parse(Year, CultureInfo.InvariantCulture))
            .Select(archetype => ApiRequest.Get($"archetype-{archetype.Code}", $"/comparisons?{ComparisonNames.QueryOf(archetype.Household)}"));

    private static IEnumerable<ApiRequest> Refusals() =>
        new (string Name, string Query)[]
        {
            ("400-year-missing", "income=55000"),
            ("400-year-not-covered", "year=1999&income=55000"),
            ("400-income-negative", "year=2026&income=-1"),
            ("400-income-unreadable", "year=2026&income=abc"),
            ("400-workplace-unknown", "year=2026&income=55000&workplace=montreal"),
            ("400-second-workplace-without-second-income", "year=2026&income=55000&secondWorkplace=ottawa"),
            ("400-child-age", "year=2026&income=55000&child=18"),
            ("400-child-days", "year=2026&income=55000&child=3,6"),
            ("400-bedrooms-unknown", "year=2026&income=55000&bedrooms=castle"),
            ("400-neighbourhood-without-bedrooms", "year=2026&income=55000&ottawaNeighbourhood=orleans-est"),
            ("400-neighbourhood-unknown", "year=2026&income=55000&bedrooms=one-bedroom&gatineauNeighbourhood=nowhere"),
            ("400-heating-without-bedrooms", "year=2026&income=55000&heatingIncluded=true"),
            ("400-car-kilometres", "year=2026&income=55000&car=0"),
            ("400-three-cars", "year=2026&income=55000&car=1000&car=1000&car=1000"),
            ("400-transit-without-workplace", "year=2026&income=55000&transitTeleworkDays=2"),
            ("400-transit-days", "year=2026&income=55000&workplace=ottawa&transitTeleworkDays=6"),
            ("400-home-price", "year=2026&income=55000&ottawaHomePrice=49999&gatineauHomePrice=500000"),
            ("400-home-price-of-one-side", "year=2026&income=55000&ottawaHomePrice=500000"),
            ("400-home-with-bedrooms", "year=2026&income=55000&bedrooms=one-bedroom&ottawaHomePrice=500000&gatineauHomePrice=500000"),
            ("400-first-home-without-price", "year=2026&income=55000&firstHome=true"),
        }.Select(refusal => ApiRequest.Get(refusal.Name, $"/comparisons?{refusal.Query}"));

    // The query string of the household of a case (data/reference-cases/README.md), in the order of ComparisonNames.QueryOf: its
    // adults, their children, its dwelling on the side of the case, its cars, the public transit of each adult, which needs the
    // workplace of that adult, and its house, at its price on the side of the case and at that of the case of the same household across
    // the river on the other.
    private static string QueryOf(string id, JsonElement household, string side, bool withWorkplace)
    {
        var parameters = new List<string> { $"year={Year}" };
        var adults = household.GetProperty("adults").EnumerateArray().ToList();
        string[] income = ["income", "secondIncome"];
        string[] workplace = ["workplace", "secondWorkplace"];
        string[] transit = ["transitTeleworkDays", "secondTransitTeleworkDays"];
        for (var index = 0; index < adults.Count; index++)
        {
            parameters.Add($"{income[index]}={Number(adults[index].GetProperty("employmentIncome"))}");
            if (withWorkplace && adults[index].TryGetProperty("workplace", out var place))
                parameters.Add($"{workplace[index]}={place.GetString()}");
        }

        foreach (var child in household.GetProperty("children").EnumerateArray())
        {
            var value = Number(child.GetProperty("age"));
            if (child.TryGetProperty("childcare", out var care))
            {
                value += $",{Number(care.GetProperty("daysPerWeek"))}";
                if (care.TryGetProperty("dailyRate", out var rate))
                    value += $",{Number(rate)}";
            }

            parameters.Add($"child={value}");
        }

        if (household.TryGetProperty("dwelling", out var dwelling))
        {
            parameters.Add($"bedrooms={dwelling.GetProperty("bedrooms").GetString()}");
            if (dwelling.TryGetProperty("neighbourhood", out var neighbourhood))
                parameters.Add($"{side}Neighbourhood={neighbourhood.GetString()}");
            parameters.Add($"heatingIncluded={(dwelling.GetProperty("heatingIncluded").GetBoolean() ? "true" : "false")}");
        }

        if (household.TryGetProperty("cars", out var cars))
            parameters.AddRange(cars.EnumerateArray().Select(car => $"car={Number(car.GetProperty("annualKilometres"))}"));

        for (var index = 0; index < adults.Count; index++)
        {
            if (withWorkplace && adults[index].TryGetProperty("transit", out var commute))
                parameters.Add($"{transit[index]}={Number(commute.GetProperty("teleworkDaysPerWeek"))}");
        }

        if (household.TryGetProperty("home", out var home))
        {
            var otherSide = side == "ottawa" ? "gatineau" : "ottawa";
            var pair = Path.Combine(RepositoryData.Root().FullName, "data", "reference-cases", Year, $"{otherSide}-{id[(side.Length + 1)..]}.json");
            using var other = JsonDocument.Parse(File.ReadAllBytes(pair));
            var prices = new Dictionary<string, string>
            {
                [side] = Number(home.GetProperty("price")),
                [otherSide] = Number(other.RootElement.GetProperty("household").GetProperty("home").GetProperty("price")),
            };
            parameters.Add($"ottawaHomePrice={prices["ottawa"]}");
            parameters.Add($"gatineauHomePrice={prices["gatineau"]}");
            parameters.Add($"firstHome={(home.GetProperty("firstHome").GetBoolean() ? "true" : "false")}");
        }

        return string.Join('&', parameters);
    }

    // A number as the site writes it in a query string: without a scale of its own, 85000.0 written 85000.
    private static string Number(JsonElement value) => value.GetDecimal().ToString("0.##", CultureInfo.InvariantCulture);
}
