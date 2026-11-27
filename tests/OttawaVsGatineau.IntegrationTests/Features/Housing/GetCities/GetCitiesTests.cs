using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Housing.GetCities;

namespace OttawaVsGatineau.IntegrationTests.Features.Housing.GetCities;

// GET /housing/cities?year= on the reference data embedded in the application (task 4.8): Ottawa then Gatineau, each with its average
// rent for every number of bedrooms, the rent that GET /comparisons reads for a dwelling without neighbourhood, with its grade, its
// confidence and its source.
public sealed class GetCitiesTests(PostgresDatabase database)
{
    private const string Route = HousingModule.Route + "/cities";

    // A day before the last day of the 2026 rents, which the maintainer cross-checked on 2026-11-27: they show as official.
    private static readonly DateTimeOffset BeforeTheLastDay = new(2026, 11, 27, 17, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Lists_the_average_rents_of_each_city_with_their_grade_confidence_and_source()
    {
        await using var app = new AppFactory(database);
        var instance = app.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddSingleton<TimeProvider>(new FakeTimeProvider(BeforeTheLastDay))));

        var response = await instance.CreateClient().GetAsync(Route + "?year=2026", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var cities = await response.Content.ReadFromJsonAsync<CityDto[]>(TestContext.Current.CancellationToken);
        cities.ShouldNotBeNull();
        cities.Select(city => city.City).ShouldBe(["ottawa", "gatineau"]);
        cities.ShouldAllBe(city => city.Rents.Select(rent => rent.Bedrooms).SequenceEqual(HousingNames.AllBedrooms));
        cities[0].Rents.Select(rent => (rent.MonthlyRent, rent.Grade)).ShouldBe([(1332m, "a"), (1597m, "a"), (1918m, "a"), (2078m, "a")]);
        cities[1].Rents.Select(rent => (rent.MonthlyRent, rent.Grade)).ShouldBe([(1046m, "c"), (1360m, "a"), (1450m, "a"), (1506m, "b")]);

        var studio = cities[0].Rents[0];
        studio.Confidence.ShouldBe("official");
        (studio.Source.Id, studio.Source.Publisher, studio.Source.Authority)
            .ShouldBe(("schl-loyers-subdivisions-ottawa", "Société canadienne d’hypothèques et de logement", "B"));
        var citation = studio.Source.Citations.ShouldHaveSingleItem();
        citation.Quote.ShouldBe("Ottawa (CV) 1 332 a");
        citation.Location.ShouldEndWith("ligne « Ottawa (CV) », colonne « Studio »");
        (citation.RecordedOn, citation.Interpretation, citation.Verification, citation.ValidUntil, citation.Confidence)
            .ShouldBe((new DateOnly(2026, 11, 26), 1, "counter-checked", new DateOnly(2026, 12, 31), "official"));
        cities[1].Rents.ShouldAllBe(rent => rent.Source.Id == "schl-loyers-subdivisions-gatineau");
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
}
