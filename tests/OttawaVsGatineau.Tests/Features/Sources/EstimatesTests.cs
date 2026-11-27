using OttawaVsGatineau.Features.Sources;
using static OttawaVsGatineau.Tests.Features.Sources.ReferenceFiles;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The check of the estimates that ReferenceDataTests runs on the real data, here on a registry and a vehicle file written by the test.
public sealed class EstimatesTests
{
    private const string Vehicle = "data/2026/quebec/vehicle.json";

    private const string EstimateId = "estimation-assurance-auto-gatineau";

    private static string Registry(string url) =>
        $$"""
        {
          "sources": [
            {
              "id": "{{EstimateId}}",
              "publisher": "Ottawa vs Gatineau",
              "title": "Méthode : l’assurance automobile, estimation de la prime à Gatineau",
              "url": "{{url}}",
              "authority": "D",
              "authorityJustification": "Notre estimation.",
              "language": "fr"
            }
          ]
        }
        """;

    private static ReferenceCatalog Catalog(string url = Estimates.MethodsUrl + "assurance-auto.md", string level = "3") =>
        ReferenceCatalog.Load(Files(
            $$"""
            { "year": 2026, "jurisdiction": "quebec", "subject": "vehicle",
              "insurancePremium": {{Cited(1067m, Citation(
                  source: EstimateId, quote: "La prime moyenne s’élève à 1067 $ en 2025.", capture: "2026-11-26-gaa-cout-voitures-tourisme",
                  recordedOn: "2026-11-26", level: level))}} }
            """,
            Registry(url),
            Vehicle));

    [Fact]
    public void Accepts_an_estimate_whose_method_exists_and_whose_citations_are_interpreted()
    {
        Estimates.ErrorsOf(Catalog(), Repository.Root).ShouldBeEmpty();
    }

    [Theory]
    [InlineData("https://example.org/assurance-auto.md")]
    [InlineData("https://github.com/vincentaugerot/ottawavsgatineau/blob/main/docs/research/auto.md")]
    [InlineData("https://github.com/vincentaugerot/ottawavsgatineau/blob/main/docs/methods/assurance-auto.html")]
    public void Refuses_an_estimate_whose_address_is_not_a_method(string url)
    {
        Estimates.ErrorsOf(Catalog(url), Repository.Root).ShouldBe(
            [$"data/sources.json: {EstimateId}: url {url}: an estimate has for address its method, {Estimates.MethodsUrl}<method>.md (data/README.md)."]);
    }

    [Fact]
    public void Refuses_an_estimate_whose_method_does_not_exist()
    {
        var url = Estimates.MethodsUrl + "assurance-moto.md";

        Estimates.ErrorsOf(Catalog(url), Repository.Root).ShouldBe(
            [$"data/sources.json: {EstimateId}: url {url}: its method docs/methods/assurance-moto.md does not exist."]);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("2")]
    public void Refuses_an_estimate_cited_below_an_interpreted_rule(string level)
    {
        Estimates.ErrorsOf(Catalog(level: level), Repository.Root).ShouldBe(
            [$"{Vehicle}: $.insurancePremium.citation.interpretation.level: {level}: an estimate of {EstimateId} applies the rule of its method, level 3 (data/README.md)."]);
    }
}
