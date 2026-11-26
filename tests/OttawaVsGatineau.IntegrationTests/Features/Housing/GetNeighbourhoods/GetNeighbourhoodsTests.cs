using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Housing.GetNeighbourhoods;

namespace OttawaVsGatineau.IntegrationTests.Features.Housing.GetNeighbourhoods;

// GET /housing/neighbourhoods?year= on the reference data embedded in the application (task 3.6): the neighbourhoods of Ottawa then
// those of Gatineau, each with the numbers of bedrooms whose rent the SCHL publishes there, which GET /comparisons accepts.
public sealed class GetNeighbourhoodsTests(PostgresDatabase database)
{
    private const string Route = HousingModule.Route + "/neighbourhoods";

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
            .ShouldBe(new NeighbourhoodDto("ottawa", "orleans-est", "Orléans Est/Ottawa (zones rurales Est)", ["one-bedroom", "two-bedrooms", "three-bedrooms-or-more"]),
                new NeighbourhoodComparer());
        neighbourhoods.Single(neighbourhood => neighbourhood.Code == "le-plateau").City.ShouldBe("gatineau");
        neighbourhoods.Single(neighbourhood => neighbourhood.Code == "barrhaven").Bedrooms.ShouldBe(["three-bedrooms-or-more"]);
        neighbourhoods.ShouldAllBe(neighbourhood => neighbourhood.Bedrooms.Count > 0 && neighbourhood.Bedrooms.All(code => HousingNames.AllBedrooms.Contains(code)));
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

    // A record compares its list of bedrooms by reference: two neighbourhoods are the same with the same values and the same bedrooms.
    private sealed class NeighbourhoodComparer : IEqualityComparer<NeighbourhoodDto>
    {
        public bool Equals(NeighbourhoodDto? x, NeighbourhoodDto? y) =>
            x is not null && y is not null && (x.City, x.Code, x.Name) == (y.City, y.Code, y.Name) && x.Bedrooms.SequenceEqual(y.Bedrooms);

        public int GetHashCode(NeighbourhoodDto obj) => HashCode.Combine(obj.City, obj.Code, obj.Name);
    }
}
