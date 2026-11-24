using System.Globalization;
using System.Text;

namespace OttawaVsGatineau.Tests.Features.Sources;

// Reference files of the tests of the catalog, in the format of data/README.md: a valid registry and a valid document, which each
// test breaks one field at a time.
internal static class ReferenceFiles
{
    public const string Document = "data/2026/federal/income-tax.json";

    public const string SourceId = "cra-taux-imposition-2026";

    public const string Registry = """
        {
          "sources": [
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
        """;

    // A citation of the registry's source, whose fields a test replaces or adds to.
    public static string Citation(
        string source = SourceId,
        string quote = "0 $ 58 523 $ 14 %",
        string capture = "2026-11-24-cra-taux-federaux",
        string recordedOn = "2026-11-24",
        string level = "1",
        string status = "captured",
        string by = "agent",
        string extra = "") =>
        $$"""
        {
          "source": "{{source}}",
          "quote": "{{quote}}",
          "location": "Tableau « Taux fédéral : 2026 », première ligne",
          "capture": "{{capture}}",
          "recordedOn": "{{recordedOn}}",
          "interpretation": { "level": {{level}}, "justification": "Lu tel quel dans le tableau." },
          "verification": { "status": "{{status}}", "by": "{{by}}", "on": "2026-11-24" }{{extra}}
        }
        """;

    public static string Cited(decimal value, string? citation = null) =>
        $$"""{ "value": {{value.ToString(CultureInfo.InvariantCulture)}}, "citation": {{citation ?? Citation()}} }""";

    // The federal brackets of 2026 in two brackets, the second one without a ceiling.
    public static string IncomeTax(string? firstRate = null, string extra = "") =>
        $$"""
        {
          "year": 2026,
          "jurisdiction": "federal",
          "subject": "income-tax",
          "brackets": [
            { "upTo": {{Cited(58523m)}}, "rate": {{firstRate ?? Cited(0.14m)}} },
            { "rate": {{Cited(0.33m, Citation(quote: "258 482,01 $ illimité 33 %"))}} }
          ]{{extra}}
        }
        """;

    public static Dictionary<string, byte[]> Files(string? document = null, string registry = Registry, string path = Document)
    {
        var files = new Dictionary<string, byte[]> { ["data/sources.json"] = Encoding.UTF8.GetBytes(registry) };
        files[path] = Encoding.UTF8.GetBytes(document ?? IncomeTax());
        return files;
    }

    public static Dictionary<string, byte[]> With(this Dictionary<string, byte[]> files, string path, string content)
    {
        files[path] = Encoding.UTF8.GetBytes(content);
        return files;
    }
}
