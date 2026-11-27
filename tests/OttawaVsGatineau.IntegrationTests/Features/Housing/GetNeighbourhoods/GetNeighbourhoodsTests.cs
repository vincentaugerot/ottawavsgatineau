using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Housing.GetNeighbourhoods;

namespace OttawaVsGatineau.IntegrationTests.Features.Housing.GetNeighbourhoods;

// GET /housing/neighbourhoods?year= on the reference data embedded in the application (task 3.6): the neighbourhoods of Ottawa then
// those of Gatineau, each with the numbers of bedrooms whose rent the SCHL publishes there, which GET /comparisons accepts, and each of
// those rents with its grade, its confidence and its source (task 4.8).
public sealed class GetNeighbourhoodsTests(PostgresDatabase database)
{
    private const string Route = HousingModule.Route + "/neighbourhoods";

    // A day before the last day of the 2026 rents, which the maintainer cross-checked on 2026-11-27: they show as official.
    private static readonly DateTimeOffset BeforeTheLastDay = new(2026, 11, 27, 17, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Lists_the_neighbourhoods_of_each_city_with_the_bedrooms_whose_rent_is_published()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route + "?year=2026", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var neighbourhoods = await response.Content.ReadFromJsonAsync<NeighbourhoodDto[]>(TestContext.Current.CancellationToken);
        neighbourhoods.ShouldNotBeNull();
        neighbourhoods.Length.ShouldBe(HousingNames.Named.Count);
        neighbourhoods.Select(neighbourhood => neighbourhood.City).Distinct().ShouldBe(["ottawa", "gatineau"]);
        neighbourhoods.Single(neighbourhood => neighbourhood.Code == "orleans-est")
            .ShouldBe(new NeighbourhoodDto("ottawa", "orleans-est", "Orléans Est/Ottawa (zones rurales Est)", ["one-bedroom", "two-bedrooms", "three-bedrooms-or-more"], []),
                new NeighbourhoodComparer());
        neighbourhoods.Single(neighbourhood => neighbourhood.Code == "le-plateau").City.ShouldBe("gatineau");
        neighbourhoods.Single(neighbourhood => neighbourhood.Code == "barrhaven").Bedrooms.ShouldBe(["three-bedrooms-or-more"]);
        neighbourhoods.ShouldAllBe(neighbourhood => neighbourhood.Bedrooms.Count > 0 && neighbourhood.Bedrooms.All(code => HousingNames.AllBedrooms.Contains(code)));
    }

    [Fact]
    public async Task Gives_each_published_rent_with_its_grade_its_confidence_and_its_source()
    {
        await using var app = new AppFactory(database);
        var instance = app.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton<TimeProvider>(new FakeTimeProvider(BeforeTheLastDay))));

        var response = await instance.CreateClient().GetAsync(Route + "?year=2026", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var neighbourhoods = await response.Content.ReadFromJsonAsync<NeighbourhoodDto[]>(TestContext.Current.CancellationToken);
        neighbourhoods.ShouldNotBeNull();
        neighbourhoods.ShouldAllBe(neighbourhood => neighbourhood.Rents.Select(rent => rent.Bedrooms).SequenceEqual(neighbourhood.Bedrooms));
        neighbourhoods.Sum(neighbourhood => neighbourhood.Rents.Count).ShouldBe(84 + 21);

        var downtown = neighbourhoods.Single(neighbourhood => (neighbourhood.City, neighbourhood.Code) == ("ottawa", "centre-ville"));
        downtown.Rents.Select(rent => (rent.Bedrooms, rent.MonthlyRent, rent.Grade))
            .ShouldBe([("studio", 1358m, "a"), ("one-bedroom", 1601m, "a"), ("two-bedrooms", 2021m, "a"), ("three-bedrooms-or-more", 2413m, "b")]);
        var large = downtown.Rents[3];
        large.Confidence.ShouldBe("official");
        (large.Source.Id, large.Source.Publisher, large.Source.Title, large.Source.Authority).ShouldBe((
            "schl-loyers-quartiers-ottawa",
            "Société canadienne d’hypothèques et de logement",
            "Ottawa – Loyer moyen, selon le nombre de chambres par quartier",
            "B"));
        large.Source.Url.ShouldStartWith("https://www03.cmhc-schl.gc.ca/hmip-pimh/fr/TableMapChart/");
        var citation = large.Source.Citations.ShouldHaveSingleItem();
        citation.Quote.ShouldBe("Centre-ville 1 358 a 1 601 a 2 021 a 2 413 b");
        citation.Location.ShouldEndWith("ligne « Centre-ville », colonne « 3 chambres + »");
        (citation.RecordedOn, citation.Interpretation, citation.Verification, citation.ValidUntil, citation.Confidence)
            .ShouldBe((new DateOnly(2026, 11, 26), 1, "counter-checked", new DateOnly(2026, 12, 31), "official"));

        var masson = neighbourhoods.Single(neighbourhood => (neighbourhood.City, neighbourhood.Code) == ("gatineau", "masson-angers"));
        var single = masson.Rents.ShouldHaveSingleItem();
        (single.Bedrooms, single.MonthlyRent, single.Grade, single.Source.Id).ShouldBe(("three-bedrooms-or-more", 1830m, "a", "schl-loyers-quartiers-gatineau"));
        neighbourhoods.Single(neighbourhood => (neighbourhood.City, neighbourhood.Code) == ("gatineau", "centre-ville")).Rents[2].Grade.ShouldBe("d");
    }

    [Fact]
    public async Task Rejects_a_request_without_its_year_with_a_validation_problem_before_its_handler()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe(["year"]);
    }

    [Fact]
    public async Task Rejects_a_year_that_the_reference_data_of_the_housing_do_not_cover()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route + "?year=2025", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors["year"].ShouldBe(["'year' must be a year of the reference data of the housing: 2026."]);
    }

    [Fact]
    public async Task Names_the_neighbourhood_across_the_river_of_each_pair_both_publishing_a_rent_of_the_same_bedrooms()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route + "?year=2026", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var neighbourhoods = await response.Content.ReadFromJsonAsync<NeighbourhoodDto[]>(TestContext.Current.CancellationToken);
        neighbourhoods.ShouldNotBeNull();
        var paired = neighbourhoods.Where(neighbourhood => neighbourhood.Across is not null).ToArray();
        paired.Length.ShouldBe(2 * HousingNames.AcrossPairs.Count);
        foreach (var (ottawa, gatineau) in HousingNames.AcrossPairs)
        {
            var west = neighbourhoods.Single(neighbourhood => (neighbourhood.City, neighbourhood.Code) == ("ottawa", ottawa));
            var east = neighbourhoods.Single(neighbourhood => (neighbourhood.City, neighbourhood.Code) == ("gatineau", gatineau));
            (west.Across, east.Across).ShouldBe((gatineau, ottawa));
            west.Bedrooms.Intersect(east.Bedrooms).ShouldNotBeEmpty();
        }

        var json = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        json.ShouldContain("\"code\":\"glebe\",\"name\":\"Glebe\",\"bedrooms\":");
        json.ShouldNotContain("\"across\":null");
    }

    // A record compares its lists by reference: two neighbourhoods are the same with the same values and the same bedrooms (their rents
    // are asserted on their own).
    private sealed class NeighbourhoodComparer : IEqualityComparer<NeighbourhoodDto>
    {
        public bool Equals(NeighbourhoodDto? x, NeighbourhoodDto? y) =>
            x is not null && y is not null && (x.City, x.Code, x.Name) == (y.City, y.Code, y.Name) && x.Bedrooms.SequenceEqual(y.Bedrooms);

        public int GetHashCode(NeighbourhoodDto obj) => HashCode.Combine(obj.City, obj.Code, obj.Name);
    }
}
