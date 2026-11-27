namespace OttawaVsGatineau.Tests.Features.Sources;

// Files of points beyond money written by the tests, valid unless a test changes one field: their citations quote a real capture of the
// repository and name a real source of the registry.
internal static class BeyondMoneySamples
{
    public const string File2026 = "data/beyond-money/2026.json";

    public const string Capture = "2026-11-27-quebec-pneus-hiver";

    public const string Quote = "Votre véhicule doit être chaussé pour l’hiver dès le 1er décembre et jusqu’au 15 mars.";

    public static string Citation(
        string source = "quebec-pneus-hiver",
        string quote = Quote,
        string capture = Capture,
        string verification = """{ "status": "captured", "by": "agent", "on": "2026-11-27" }""",
        string level = "1",
        string extra = "") =>
        $$"""
        { "source": "{{source}}", "quote": "{{quote}}", "location": "Introduction de la page", "capture": "{{capture}}",
          "recordedOn": "2026-11-27", "interpretation": { "level": {{level}}, "justification": "Période lue telle quelle." },
          "verification": {{verification}}{{extra}} }
        """;

    public static string Side(string? citation = null, string rule = "Pneus d’hiver obligatoires du 1er décembre au 15 mars.") =>
        $$"""{ "rule": "{{rule}}", "citations": [ {{citation ?? Citation()}} ] }""";

    public static string Point(string id = "winter-tires", string? sides = null, string extra = "") =>
        $$"""
        { "id": "{{id}}", "title": "Les pneus d’hiver", "recordedOn": "2026-11-27",
          {{sides ?? $"\"ottawa\": {Side()}, \"gatineau\": {Side()}"}},
          "newcomer": "Le foyer pose des pneus d’hiver à Gatineau."{{extra}} }
        """;

    public static string File(string points, int year = 2026) => $$"""{ "year": {{year}}, "points": [ {{points}} ] }""";
}
