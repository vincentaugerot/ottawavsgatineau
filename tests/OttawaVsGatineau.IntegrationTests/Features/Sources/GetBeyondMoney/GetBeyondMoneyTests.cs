using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Sources.GetBeyondMoney;

namespace OttawaVsGatineau.IntegrationTests.Features.Sources.GetBeyondMoney;

// GET /sources/beyond-money?year= (task 4.4): the thirteen points of 2026 of the repository, each with the rule of each side or of both,
// and each citation with its source, its quote, its location, its capture and its level of the day in Ottawa; then, on points of the
// tests whose citations the maintainer checked, the level that the domain computes for each authority, interpretation and day.
public sealed class GetBeyondMoneyTests(PostgresDatabase database)
{
    private const string Route = SourcesModule.Route + "/beyond-money";

    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly BeyondMoneyCatalog Points = BeyondMoneyCatalog.LoadEmbedded(Catalog);

    [Fact]
    public async Task Serves_the_thirteen_points_of_2026_in_their_order_with_the_level_of_each_citation()
    {
        await using var app = new AppFactory(database);

        var points = await Get(app.CreateClient(), "?year=2026");

        var expected = Points.Of(2026);
        points.Select(point => point.Id).ShouldBe(expected.Select(point => point.Id));
        points.Length.ShouldBe(13);
        for (var index = 0; index < expected.Count; index++)
        {
            var point = points[index];
            point.Title.ShouldBe(expected[index].Title);
            point.RecordedOn.ShouldBe(expected[index].RecordedOn);
            point.Newcomer.ShouldBe(expected[index].Newcomer);
            ShouldMatch(point.Ottawa, expected[index].Ottawa);
            ShouldMatch(point.Gatineau, expected[index].Gatineau);
            ShouldMatch(point.BothSides, expected[index].BothSides);
        }

        // Each citation shows the verification of the file and the level that the domain computes on the day in Ottawa (D3), as the
        // maintainer counter-checks the points.
        var citations = points.SelectMany(point => new[] { point.Ottawa, point.Gatineau, point.BothSides }).OfType<BeyondMoneyRuleDto>().SelectMany(rule => rule.Citations).ToList();
        citations.Count.ShouldBe(65);
    }

    [Fact]
    public async Task Writes_a_point_with_the_fields_of_the_file_and_leaves_out_the_sides_it_has_not()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route + "?year=2026", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var points = json.RootElement.EnumerateArray().ToList();
        var bridges = points.Single(point => point.GetProperty("id").GetString() == "bridges-and-commute");
        bridges.EnumerateObject().Select(property => property.Name).ShouldBe(["id", "title", "recordedOn", "bothSides", "newcomer"]);
        var winterTires = points.Single(point => point.GetProperty("id").GetString() == "winter-tires");
        winterTires.EnumerateObject().Select(property => property.Name).ShouldBe(["id", "title", "recordedOn", "ottawa", "gatineau", "newcomer"]);
        winterTires.GetProperty("recordedOn").GetString().ShouldBe("2026-11-27");

        var citation = winterTires.GetProperty("gatineau").GetProperty("citations")[0];
        citation.EnumerateObject().Select(property => property.Name)
            .ShouldBe(["source", "quote", "location", "capture", "recordedOn", "interpretation", "verification", "confidence"]);
        citation.GetProperty("source").EnumerateObject().Select(property => property.Name).ShouldBe(["id", "publisher", "title", "url", "authority"]);
        citation.GetProperty("source").Deserialize<BeyondMoneySourceDto>(JsonSerializerOptions.Web).ShouldBe(new BeyondMoneySourceDto(
            "quebec-pneus-hiver",
            "Gouvernement du Québec",
            "Obligations liées aux pneus d’hiver",
            "https://www.quebec.ca/transports/circulation-securite-routiere/periode-hivernale/pneus-hiver",
            "A"));
        citation.GetProperty("verification").EnumerateObject().Select(property => property.Name).ShouldBe(["status", "by", "on"]);
        citation.GetProperty("verification").GetProperty("status").GetString().ShouldBe("counter-checked");
        citation.GetProperty("verification").GetProperty("by").GetString().ShouldBe("maintainer");
        citation.GetProperty("confidence").GetString().ShouldBe(ReferenceNames.Official);
    }

    // The levels that the domain computes (Citation.ConfidenceOn) on the day of the clock in Ottawa: official for a source A checked
    // by the maintainer, an estimate for a source D, to confirm for an interpretation 3 that he did not review, and for a figure past its
    // last day. The day of the tests, TestInstants.Start, is 2100-01-04 in Ottawa.
    [Fact]
    public async Task Computes_the_level_of_each_citation_on_the_day_in_Ottawa()
    {
        await using var app = new AppFactory(database);
        var checkedBy = """{ "status": "counter-checked", "by": "maintainer", "on": "2026-11-28" }""";
        var points = TestPoints(
            $$"""
            { "id": "winter-tires", "title": "Les pneus d’hiver", "recordedOn": "2026-11-27",
              "ottawa": { "rule": "Aucune obligation.", "citations": [ {{Citation("estimation-assurance-auto-ottawa", checkedBy)}} ] },
              "gatineau": { "rule": "Pneus d’hiver obligatoires.", "citations": [
                {{Citation("quebec-pneus-hiver", checkedBy, extra: ", \"validUntil\": \"2100-01-04\"")}},
                {{Citation("quebec-pneus-hiver", checkedBy, level: 3)}},
                {{Citation("quebec-pneus-hiver", """{ "status": "reviewed", "by": "maintainer", "on": "2026-11-28", "note": "Revue." }""", level: 3)}} ] },
              "newcomer": "Le foyer pose des pneus d’hiver à Gatineau." }
            """);

        var today = await Get(App(app, points, TestInstants.Start).CreateClient(), "?year=2026");
        var tomorrow = await Get(App(app, points, TestInstants.Start.AddDays(1)).CreateClient(), "?year=2026");

        var point = today.ShouldHaveSingleItem();
        point.Ottawa.ShouldNotBeNull().Citations.ShouldHaveSingleItem().Confidence.ShouldBe(ReferenceNames.Estimate);
        point.Ottawa.Citations[0].Source.Authority.ShouldBe("D");
        point.Gatineau.ShouldNotBeNull().Citations.Select(citation => citation.Confidence)
            .ShouldBe([ReferenceNames.Official, ReferenceNames.ToConfirm, ReferenceNames.Official]);
        point.Gatineau.Citations[0].ValidUntil.ShouldBe(new DateOnly(2100, 1, 4));
        point.Gatineau.Citations[2].Verification.ShouldBe(new BeyondMoneyVerificationDto("reviewed", "maintainer", new DateOnly(2026, 11, 28), "Revue."));
        point.Gatineau.Citations[2].Interpretation.Level.ShouldBe(3);
        point.BothSides.ShouldBeNull();
        tomorrow.ShouldHaveSingleItem().Gatineau.ShouldNotBeNull().Citations.Select(citation => citation.Confidence)
            .ShouldBe([ReferenceNames.ToConfirm, ReferenceNames.ToConfirm, ReferenceNames.Official]);
    }

    [Fact]
    public async Task Rejects_a_request_without_its_filters_with_a_validation_problem_before_its_handler()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe(["year"]);
    }

    [Theory]
    [InlineData(2025)]
    [InlineData(2027)]
    public async Task Rejects_a_year_without_a_file_of_points_naming_those_that_have_one(int year)
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync($"{Route}?year={year}", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull().Errors.ShouldHaveSingleItem().Key.ShouldBe("year");
        problem.Errors["year"].ShouldBe(["'year' must be a year of the points beyond money: 2026."]);
    }

    private static void ShouldMatch(BeyondMoneyRuleDto? actual, BeyondMoneyRule? expected)
    {
        if (expected is null)
        {
            actual.ShouldBeNull();
            return;
        }

        actual.ShouldNotBeNull().Rule.ShouldBe(expected.Text);
        actual.Citations.Count.ShouldBe(expected.Citations.Count);
        for (var index = 0; index < expected.Citations.Count; index++)
        {
            var citation = actual.Citations[index];
            var source = expected.Citations[index].Source;
            citation.Source.ShouldBe(new BeyondMoneySourceDto(source.Id, source.Publisher, source.Title, source.Url.OriginalString, ReferenceNames.NameOf(source.Authority)));
            citation.Quote.ShouldBe(expected.Citations[index].Quote);
            citation.Location.ShouldBe(expected.Citations[index].Location);
            citation.Capture.ShouldBe(expected.Citations[index].Capture);
            citation.RecordedOn.ShouldBe(expected.Citations[index].RecordedOn);
            citation.Interpretation.ShouldBe(new BeyondMoneyInterpretationDto(
                (int)expected.Citations[index].Interpretation.Level, expected.Citations[index].Interpretation.Justification));
            var verification = expected.Citations[index].Verification;
            citation.Verification.ShouldBe(new BeyondMoneyVerificationDto(
                ReferenceNames.NameOf(verification.Status), verification.By == Verifier.Agent ? "agent" : "maintainer", verification.On, verification.Note));
            citation.Confidence.ShouldBe(ReferenceNames.NameOf(expected.Citations[index].ConfidenceOn(ConfidenceDay.Of(TimeProvider.System))));
            citation.ValidUntil.ShouldBe(expected.Citations[index].ValidUntil);
        }
    }

    private static string Citation(string source, string verification, int level = 1, string extra = "") =>
        $$"""
        { "source": "{{source}}", "quote": "Votre véhicule doit être chaussé pour l’hiver.", "location": "Introduction de la page",
          "capture": "2026-11-27-quebec-pneus-hiver", "recordedOn": "2026-11-27",
          "interpretation": { "level": {{level}}, "justification": "Lue telle quelle." }, "verification": {{verification}}{{extra}} }
        """;

    private static BeyondMoneyCatalog TestPoints(string points) =>
        BeyondMoneyCatalog.Load(
            [KeyValuePair.Create("data/beyond-money/2026.json", Encoding.UTF8.GetBytes($$"""{ "year": 2026, "points": [ {{points}} ] }"""))],
            Catalog);

    // The application on the points of the tests, its clock at that instant.
    private static WebApplicationFactory<Program> App(AppFactory app, BeyondMoneyCatalog points, DateTimeOffset now) =>
        app.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(points);
            services.AddSingleton<TimeProvider>(new FakeTimeProvider(now));
        }));

    private static async Task<BeyondMoneyPointDto[]> Get(HttpClient client, string queryString)
    {
        var response = await client.GetAsync(Route + queryString, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var points = await response.Content.ReadFromJsonAsync<BeyondMoneyPointDto[]>(TestContext.Current.CancellationToken);
        points.ShouldNotBeNull();
        return points;
    }
}
