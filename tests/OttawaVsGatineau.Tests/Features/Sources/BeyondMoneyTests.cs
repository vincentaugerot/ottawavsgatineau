using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The points beyond money of data/beyond-money/ (task 3.15): the real files first, then each refusal of the check on a file written
// by the test in a clone of its own, whose citations quote a real capture of the repository.
public sealed class BeyondMoneyTests : IDisposable
{
    private const string File2026 = "data/beyond-money/2026.json";

    private const string Capture = "2026-11-27-quebec-pneus-hiver";

    private const string Quote = "Votre véhicule doit être chaussé pour l’hiver dès le 1er décembre et jusqu’au 15 mars.";

    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private readonly string _root = Directory.CreateTempSubdirectory("beyond-money-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static string Citation(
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

    private static string Side(string? citation = null, string rule = "Pneus d’hiver obligatoires du 1er décembre au 15 mars.") =>
        $$"""{ "rule": "{{rule}}", "citations": [ {{citation ?? Citation()}} ] }""";

    private static string Point(string id = "winter-tires", string? sides = null, string extra = "") =>
        $$"""
        { "id": "{{id}}", "title": "Les pneus d’hiver", "recordedOn": "2026-11-27",
          {{sides ?? $"\"ottawa\": {Side()}, \"gatineau\": {Side()}"}},
          "newcomer": "Le foyer pose des pneus d’hiver à Gatineau."{{extra}} }
        """;

    private IReadOnlyList<string> ErrorsOf(string points, int year = 2026, string? path = null)
    {
        var file = Path.Combine(_root, path ?? File2026);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, $$"""{ "year": {{year}}, "points": [ {{points}} ] }""");
        return BeyondMoney.ErrorsOf(_root, Catalog, Repository.Captures);
    }

    [Fact]
    public void Every_point_beyond_money_has_the_shape_of_the_README_and_its_quotes_in_their_captures()
    {
        BeyondMoney.Files(Repository.Root).ShouldContain(File2026);
        BeyondMoney.ErrorsOf(Repository.Root, Catalog, Repository.Captures).ShouldBeEmpty();
    }

    [Fact]
    public void The_catalog_never_reads_the_points_beyond_money()
    {
        Catalog.Files.ShouldNotContain(file => file.StartsWith(BeyondMoney.Folder, StringComparison.Ordinal));
    }

    [Fact]
    public void Accepts_a_point_with_the_rule_of_each_side_and_one_alike_on_both_sides()
    {
        ErrorsOf($"{Point()}, {Point(id: "bridges", sides: $"\"bothSides\": {Side()}")}").ShouldBeEmpty();
    }

    [Fact]
    public void Refuses_a_quote_that_is_not_in_its_capture()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(quote: "Pneus obligatoires toute l’année."))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldBe(
                $"{File2026}: $.points[0].ottawa.citations[0].quote: \"Pneus obligatoires toute l’année.\" is not in data/captures/{Capture}/text.txt, even with whitespace normalized: copy the exact text of the capture.");
    }

    [Fact]
    public void Refuses_a_capture_that_does_not_exist()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(capture: "2026-11-27-quebec-aucune-capture"))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldStartWith($"{File2026}: $.points[0].ottawa.citations[0].capture: no capture '2026-11-27-quebec-aucune-capture'");
    }

    [Fact]
    public void Refuses_a_source_that_is_not_in_the_registry()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(source: "source-inconnue"))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldBe(
                $"{File2026}: $.points[0].ottawa.citations[0].source: unknown source 'source-inconnue': declare it in data/sources.json.");
    }

    [Fact]
    public void Refuses_a_status_of_the_maintainer_set_by_an_agent()
    {
        var verification = """{ "status": "counter-checked", "by": "agent", "on": "2026-11-27" }""";

        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(verification: verification))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldStartWith($"{File2026}: $.points[0].ottawa.citations[0].verification: Only the maintainer");
    }

    [Theory]
    [InlineData("0")]
    [InlineData("4")]
    [InlineData("\"1\"")]
    public void Refuses_an_interpretation_level_other_than_1_2_or_3(string level)
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(level: level))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldStartWith($"{File2026}: $.points[0].ottawa.citations[0].interpretation.level: 1 (read as is)");
    }

    [Fact]
    public void Refuses_a_citation_valid_until_a_day_before_it_was_recorded()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(extra: ", \"validUntil\": \"2026-11-01\""))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldStartWith($"{File2026}: $.points[0].ottawa.citations[0]: A citation of the source 'quebec-pneus-hiver' cannot stop holding");
    }

    [Fact]
    public void Refuses_a_point_with_one_side_only()
    {
        ErrorsOf(Point(sides: $"\"gatineau\": {Side()}")).ShouldHaveSingleItem().ShouldBe(
            $"{File2026}: $.points[0]: a point has the rule of each side, ottawa and gatineau, or a rule alike on both sides, bothSides alone.");
    }

    [Fact]
    public void Refuses_a_point_with_both_sides_and_a_side_of_its_own()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side()}, \"bothSides\": {Side()}")).ShouldHaveSingleItem().ShouldBe(
            $"{File2026}: $.points[0]: a point has the rule of each side, ottawa and gatineau, or a rule alike on both sides, bothSides alone.");
    }

    [Fact]
    public void Refuses_a_side_without_citation()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {{ \"rule\": \"Aucune obligation.\", \"citations\": [] }}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldBe($"{File2026}: $.points[0].ottawa.citations: a list of at least one element is expected.");
    }

    [Fact]
    public void Refuses_an_unknown_field_and_a_missing_one()
    {
        ErrorsOf(Point(extra: ", \"amount\": 300")).ShouldHaveSingleItem().ShouldBe($"{File2026}: $.points[0].amount: unknown field.");
        ErrorsOf("""{ "id": "winter-tires", "title": "Les pneus d’hiver", "recordedOn": "2026-11-27", "bothSides": { "rule": "Règle.", "citations": [ ] } }""")
            .ShouldContain($"{File2026}: $.points[0].newcomer: missing.");
    }

    [Fact]
    public void Refuses_an_id_written_twice_or_out_of_kebab_case()
    {
        ErrorsOf($"{Point()}, {Point()}").ShouldHaveSingleItem().ShouldBe(
            $"{File2026}: $.points[1].id: 'winter-tires' is already the id of another point of the file.");
        ErrorsOf(Point(id: "winterTires")).ShouldHaveSingleItem().ShouldBe(
            $"{File2026}: $.points[0].id: 'winterTires' is not words in lowercase letters and digits separated by a hyphen.");
    }

    [Fact]
    public void Refuses_an_em_dash_in_a_text()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(rule: "Aucune obligation — un rabais possible.")}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldBe(
                $"{File2026}: $.points[0].ottawa.rule: no em dash anywhere: write a comma, a colon, parentheses or a full stop instead.");
    }

    [Fact]
    public void Refuses_a_year_other_than_that_of_the_file_and_a_file_out_of_the_tree()
    {
        ErrorsOf(Point(), year: 2027).ShouldHaveSingleItem().ShouldBe($"{File2026}: $.year: the year of the file, 2026, as a number.");

        File.Delete(Path.Combine(_root, File2026));
        ErrorsOf(Point(), path: "data/beyond-money/ecole.json").ShouldHaveSingleItem().ShouldBe(
            "data/beyond-money/ecole.json: a file of data/beyond-money/ is data/beyond-money/<year>.json, its tax year in four digits.");
    }
}
