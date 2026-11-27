using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Sources.GetSources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;

namespace OttawaVsGatineau.IntegrationTests.Features.Sources.GetSources;

// GET /sources on a catalog of the tests, which the application serves instead of the embedded data: three sources, one of which no
// citation names, and citations of each interpretation level and each status, two of them current prices around today.
public sealed class GetSourcesTests(PostgresDatabase database)
{
    private const string Route = SourcesModule.Route;

    // The day of the tests, TestInstants.Start, in Ottawa: 2100-01-04 at 04:00.
    private static readonly DateOnly Today = new(2100, 1, 4);

    private const string Federal2026 = "data/2026/federal/income-tax.json";
    private const string Rent2026 = "data/2026/ottawa/rent.json";
    private const string Federal2027 = "data/2027/federal/income-tax.json";

    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.Load(new Dictionary<string, byte[]>
    {
        ["data/sources.json"] = Encoding.UTF8.GetBytes("""
            {
              "sources": [
                {
                  "id": "schl-loyers-2026",
                  "publisher": "Société canadienne d’hypothèques et de logement",
                  "title": "Rapport sur le marché locatif",
                  "url": "https://www.cmhc-schl.gc.ca/fr/professionnels/marche-du-logement-donnees-et-recherche",
                  "authority": "B",
                  "authorityJustification": "La SCHL mesure les loyers sans les fixer.",
                  "language": "fr"
                },
                {
                  "id": "rentals-loyers-ottawa",
                  "publisher": "Rentals.ca",
                  "title": "Rapport national sur les loyers",
                  "url": "https://rentals.ca/national-rent-report",
                  "authority": "C",
                  "authorityJustification": "Source privée reconnue des loyers affichés.",
                  "language": "en"
                },
                {
                  "id": "cra-taux-imposition-2026",
                  "publisher": "Agence du revenu du Canada",
                  "title": "Taux d’imposition et tranches de revenu pour l’année en cours (2026)",
                  "url": "https://www.canada.ca/fr/agence-revenu/services/impot/particuliers/taux-imposition-tranches-revenu/annee-en-cours.html",
                  "authority": "A",
                  "authorityJustification": "L’ARC publie les taux fédéraux, établis par le gouvernement du Canada.",
                  "language": "fr"
                }
              ]
            }
            """),
        [Federal2026] = Encoding.UTF8.GetBytes($$"""
            {
              "year": 2026,
              "jurisdiction": "federal",
              "subject": "income-tax",
              "brackets": [
                { "upTo": {{Cited(58523m, "cra", 1, "captured")}}, "rate": {{Cited(0.14m, "cra", 1, "counter-checked")}} },
                { "rate": {{Cited(0.33m, "cra", 3, "counter-checked")}} }
              ],
              "quebecAbatement": {{Cited(0.165m, "cra", 3, "reviewed")}},
              "basicPersonalAmount": {{Cited(16452m, "cra", 2, "disputed", note: "Montant absent du tableau de la page.")}}
            }
            """),
        [Rent2026] = Encoding.UTF8.GetBytes($$"""
            {
              "year": 2026,
              "jurisdiction": "ottawa",
              "subject": "rent",
              "oneBedroom": {{Cited(1950m, "rentals", 2, "counter-checked", validUntil: "2100-01-04")}},
              "twoBedrooms": {{Cited(2450m, "rentals", 2, "counter-checked", validUntil: "2100-01-03")}}
            }
            """),
        [Federal2027] = Encoding.UTF8.GetBytes($$"""
            {
              "year": 2027,
              "jurisdiction": "federal",
              "subject": "income-tax",
              "brackets": [ { "rate": {{Cited(0.14m, "cra", 1, "captured")}} } ]
            }
            """),
    });

    [Fact]
    public async Task Lists_every_source_of_the_registry_with_its_citations_the_interpretations_3_first()
    {
        await using var app = new AppFactory(database);

        var sources = await Get(app, "");

        sources.Select(source => source.Id).ShouldBe(["cra-taux-imposition-2026", "rentals-loyers-ottawa", "schl-loyers-2026"]);
        var cra = sources[0];
        cra.Publisher.ShouldBe("Agence du revenu du Canada");
        cra.Title.ShouldBe("Taux d’imposition et tranches de revenu pour l’année en cours (2026)");
        cra.Url.ShouldBe("https://www.canada.ca/fr/agence-revenu/services/impot/particuliers/taux-imposition-tranches-revenu/annee-en-cours.html");
        cra.Authority.ShouldBe("A");
        cra.AuthorityJustification.ShouldBe("L’ARC publie les taux fédéraux, établis par le gouvernement du Canada.");
        cra.Language.ShouldBe("fr");
        cra.Citations.Select(citation => (citation.File, citation.Path, citation.Interpretation.Level)).ShouldBe(
        [
            (Federal2026, "$.brackets[1].rate", 3),
            (Federal2026, "$.quebecAbatement", 3),
            (Federal2026, "$.basicPersonalAmount", 2),
            (Federal2026, "$.brackets[0].upTo", 1),
            (Federal2026, "$.brackets[0].rate", 1),
            (Federal2027, "$.brackets[0].rate", 1),
        ]);
        cra.Citations[2].ShouldBe(new CitationDto(
            Federal2026,
            2026,
            "$.basicPersonalAmount",
            16452m,
            "16 452 $",
            "Tableau des montants, ligne « Montant personnel de base »",
            "2026-11-24-cra-taux-federaux",
            new DateOnly(2026, 11, 24),
            new InterpretationDto(2, "Valeur d’essai de niveau 2."),
            new VerificationDto("disputed", "maintainer", new DateOnly(2026, 11, 30), "Montant absent du tableau de la page."),
            null,
            "to-confirm"));
        sources[1].Authority.ShouldBe("C");
        sources[1].Citations.Select(citation => (citation.File, citation.Path, citation.ValidUntil)).ShouldBe(
        [
            (Rent2026, "$.oneBedroom", new DateOnly(2100, 1, 4)),
            (Rent2026, "$.twoBedrooms", new DateOnly(2100, 1, 3)),
        ]);
        sources[2].Authority.ShouldBe("B");
        sources[2].Citations.ShouldBeEmpty();
    }

    [Fact]
    public async Task Keeps_the_citations_of_a_status_and_leaves_out_the_sources_without_one()
    {
        await using var app = new AppFactory(database);

        var sources = await Get(app, "?status=captured");

        var cra = sources.ShouldHaveSingleItem();
        cra.Id.ShouldBe("cra-taux-imposition-2026");
        cra.Citations.Select(citation => (citation.File, citation.Path, citation.Verification.Status)).ShouldBe(
        [
            (Federal2026, "$.brackets[0].upTo", "captured"),
            (Federal2027, "$.brackets[0].rate", "captured"),
        ]);
        (await Get(app, "?status=disputed")).ShouldHaveSingleItem().Citations.ShouldHaveSingleItem().Path.ShouldBe("$.basicPersonalAmount");
    }

    [Fact]
    public async Task Keeps_the_citations_of_a_year_and_combines_both_filters()
    {
        await using var app = new AppFactory(database);

        var year2027 = await Get(app, "?year=2027");
        var counterChecked2026 = await Get(app, "?year=2026&status=counter-checked");
        var year2030 = await Get(app, "?year=2030");

        var cra = year2027.ShouldHaveSingleItem();
        cra.Citations.Select(citation => (citation.Year, citation.Path)).ShouldBe([(2027, "$.brackets[0].rate")]);
        counterChecked2026.Select(source => source.Id).ShouldBe(["cra-taux-imposition-2026", "rentals-loyers-ottawa"]);
        counterChecked2026[0].Citations.Select(citation => citation.Path).ShouldBe(["$.brackets[1].rate", "$.brackets[0].rate"]);
        counterChecked2026[1].Citations.Select(citation => citation.Path).ShouldBe(["$.oneBedroom", "$.twoBedrooms"]);
        year2030.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("?status=verified", "status")]
    [InlineData("?status=", "status")]
    [InlineData("?year=1999", "year")]
    [InlineData("?year=2026&status=Captured", "status")]
    public async Task Rejects_an_invalid_filter_with_a_validation_problem_before_its_handler(string queryString, string field)
    {
        await using var app = new AppFactory(database);

        var response = await App(app, TestInstants.Start).CreateClient().GetAsync(Route + queryString, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe([field]);
    }

    [Fact]
    public async Task Gives_each_citation_the_level_that_the_rule_of_the_domain_shows_today()
    {
        await using var app = new AppFactory(database);

        var sources = await Get(app, "");

        var levels = sources.SelectMany(source => source.Citations).ToDictionary(citation => (citation.File, citation.Path), citation => citation.Confidence);
        levels.ShouldBe(new Dictionary<(string, string), string>
        {
            // Captured by an agent, not yet cross-checked.
            [(Federal2026, "$.brackets[0].upTo")] = "to-confirm",
            // Cross-checked, read as is, from a source of authority A.
            [(Federal2026, "$.brackets[0].rate")] = "official",
            // An interpretation 3, cross-checked but not reviewed.
            [(Federal2026, "$.brackets[1].rate")] = "to-confirm",
            // An interpretation 3 that the maintainer reviewed.
            [(Federal2026, "$.quebecAbatement")] = "official",
            // Disputed by the maintainer.
            [(Federal2026, "$.basicPersonalAmount")] = "to-confirm",
            // A current price of a source of authority C, whose last day is today.
            [(Rent2026, "$.oneBedroom")] = "estimate",
            // A current price whose last day was yesterday.
            [(Rent2026, "$.twoBedrooms")] = "to-confirm",
            [(Federal2027, "$.brackets[0].rate")] = "to-confirm",
        }, ignoreOrder: true);
        foreach (var ((file, path), level) in levels)
        {
            var document = Catalog.Documents.Single(document => document.File == file);
            level.ShouldBe(NameOf(document.Value(path).ConfidenceOn(Today)), $"{file}: {path}");
        }
    }

    [Fact]
    public async Task Dates_the_level_by_the_day_in_Ottawa()
    {
        await using var app = new AppFactory(database);

        // 03:00 UTC on 2100-01-04 is still 22:00 on 2100-01-03 in Ottawa: the rent whose last day is 2100-01-03 still holds.
        var sources = await Get(app, "?year=2026&status=counter-checked", TestInstants.Start.AddHours(-6));

        sources.Single(source => source.Id == "rentals-loyers-ottawa").Citations.Select(citation => citation.Confidence).ShouldBe(["estimate", "estimate"]);
    }

    [Fact]
    public async Task Lists_the_sources_of_the_embedded_reference_data()
    {
        await using var app = new AppFactory(database);

        var response = await app.CreateClient().GetAsync(Route, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var sources = await response.Content.ReadFromJsonAsync<SourceDto[]>(TestContext.Current.CancellationToken);
        sources.ShouldNotBeNull();
        var catalog = app.Services.GetRequiredService<ReferenceCatalog>();
        sources.Select(source => source.Id).ShouldBe(catalog.Sources.Select(source => source.Id), ignoreOrder: true);
        sources.Sum(source => source.Citations.Count).ShouldBe(catalog.Documents.Sum(document => document.Values.Count));
    }

    // The parameters of Taxation and of Childcare, the household budgets and the points beyond money of the real data. AddTaxationModule,
    // AddChildcareModule, AddComparisonModule and AddSourcesModule build theirs from the catalog of the provider when the application
    // starts, and the catalog of the tests, which holds only the brackets of the federal income tax and three sources, is no valid input
    // for them: the instance keeps those of the real data.
    private static readonly ReferenceCatalog Embedded = ReferenceCatalog.LoadEmbedded();

    private static readonly TaxationReference Taxation = TaxationReference.From(Embedded);

    private static readonly ChildcareReference Childcare = ChildcareReference.From(Embedded);

    private static readonly BeyondMoneyCatalog BeyondMoney = BeyondMoneyCatalog.LoadEmbedded(Embedded);

    private static readonly ComparisonReference Comparisons = ComparisonReference.From(Taxation, Childcare, BenefitsReference.From(Embedded), HousingReference.From(Embedded), TransportationReference.From(Embedded), Embedded.Edition);

    // The application on the catalog of the tests, its clock at that instant.
    private static WebApplicationFactory<Program> App(AppFactory app, DateTimeOffset now) =>
        app.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(Catalog);
            services.AddSingleton(Taxation);
            services.AddSingleton(Childcare);
            services.AddSingleton(Comparisons);
            services.AddSingleton(BeyondMoney);
            services.AddSingleton<TimeProvider>(new FakeTimeProvider(now));
        }));

    private static async Task<SourceDto[]> Get(AppFactory app, string queryString, DateTimeOffset? now = null)
    {
        var response = await App(app, now ?? TestInstants.Start).CreateClient().GetAsync(Route + queryString, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var sources = await response.Content.ReadFromJsonAsync<SourceDto[]>(TestContext.Current.CancellationToken);
        sources.ShouldNotBeNull();
        return sources;
    }

    private static string NameOf(ConfidenceLevel level) =>
        level switch
        {
            ConfidenceLevel.Official => "official",
            ConfidenceLevel.Estimate => "estimate",
            _ => "to-confirm",
        };

    // A cited value of the source "cra" or "rentals", of that interpretation level and verification status.
    private static string Cited(decimal value, string source, int level, string status, string? note = null, string? validUntil = null)
    {
        var (id, capture) = source == "cra"
            ? ("cra-taux-imposition-2026", "2026-11-24-cra-taux-federaux")
            : ("rentals-loyers-ottawa", "2026-11-24-rentals-loyers-ottawa");
        var (quote, location) = value == 16452m
            ? ("16 452 $", "Tableau des montants, ligne « Montant personnel de base »")
            : (value.ToString(CultureInfo.InvariantCulture), "Tableau d’essai");
        var by = status == "captured" ? "agent" : "maintainer";
        var on = status == "captured" ? "2026-11-24" : "2026-11-30";
        var noteField = note is null ? "" : $$""", "note": "{{note}}" """;
        var validUntilField = validUntil is null ? "" : $$""", "validUntil": "{{validUntil}}" """;
        return $$"""
            {
              "value": {{value.ToString(CultureInfo.InvariantCulture)}},
              "citation": {
                "source": "{{id}}",
                "quote": "{{quote}}",
                "location": "{{location}}",
                "capture": "{{capture}}",
                "recordedOn": "2026-11-24",
                "interpretation": { "level": {{level}}, "justification": "Valeur d’essai de niveau {{level}}." },
                "verification": { "status": "{{status}}", "by": "{{by}}", "on": "{{on}}"{{noteField}} }{{validUntilField}}
              }
            }
            """;
    }
}
