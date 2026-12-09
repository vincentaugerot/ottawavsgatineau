using System.Text;
using System.Text.Json.Nodes;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;
using static OttawaVsGatineau.Tests.Features.Sources.BeyondMoneySamples;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The points beyond money that the application reads at startup (task 4.4): the thirteen points of 2026 embedded in the web project under
// a logical name of their own, outside the catalog and its edition, then each refusal of the format on a file written by the test, every
// error with its file and its JSON path, gathered in one ReferenceDataException.
public sealed class BeyondMoneyCatalogTests
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private static readonly string[] Ids2026 =
    [
        "school-language",
        "kindergarten-age",
        "childcare-scarcity",
        "health-insurance-waiting-period",
        "prescription-drug-insurance",
        "parental-leave",
        "rent-increases",
        "car-insurance-regime",
        "driving-licence",
        "winter-tires",
        "language-of-services",
        "bridges-and-commute",
        "children-transit",
    ];

    private static IReadOnlyList<string> ErrorsOf(params (string Path, string Content)[] files) =>
        Should.Throw<ReferenceDataException>(() => Load(files)).Errors;

    private static BeyondMoneyCatalog Load(params (string Path, string Content)[] files) =>
        BeyondMoneyCatalog.Load(files.Select(file => KeyValuePair.Create(file.Path, Encoding.UTF8.GetBytes(file.Content))), Catalog);

    private static IReadOnlyList<string> ErrorsOf(string points, int year = 2026) => ErrorsOf((File2026, File(points, year)));

    [Fact]
    public void Loads_the_thirteen_points_of_2026_embedded_in_the_order_of_their_file()
    {
        var points = BeyondMoneyCatalog.LoadEmbedded(Catalog);

        points.Years.ShouldBe([2026]);
        points.Of(2026).Select(point => point.Id).ShouldBe(Ids2026);
        points.Of(2026).Single(point => point.Id == "bridges-and-commute").BothSides.ShouldNotBeNull();
        points.Of(2026).Where(point => point.Id != "bridges-and-commute")
            .ShouldAllBe(point => point.Ottawa != null && point.Gatineau != null && point.BothSides == null);
    }

    [Fact]
    public void Builds_each_citation_on_the_source_of_the_registry_of_the_catalog()
    {
        var citations = BeyondMoneyCatalog.LoadEmbedded(Catalog).Of(2026)
            .SelectMany(point => new[] { point.Ottawa, point.Gatineau, point.BothSides })
            .OfType<BeyondMoneyRule>()
            .SelectMany(rule => rule.Citations)
            .ToList();

        citations.Count.ShouldBe(67);
        citations.ShouldAllBe(citation => ReferenceEquals(citation.Source, Catalog.Source(citation.Source.Id)));
        // The statuses change as the maintainer counter-checks the points: each one is read as the file writes it.
        citations.Select(citation => citation.Verification.Status).Order()
            .ShouldBe(StatusesWrittenIn(Path.Combine(Repository.Data, "beyond-money", "2026.json")).Order());
    }

    private static IEnumerable<VerificationStatus> StatusesWrittenIn(string file)
    {
        var codes = new Dictionary<string, VerificationStatus>
        {
            ["captured"] = VerificationStatus.Captured,
            ["counter-checked"] = VerificationStatus.CounterChecked,
            ["reviewed"] = VerificationStatus.Reviewed,
            ["disputed"] = VerificationStatus.Disputed,
        };

        return JsonNode.Parse(System.IO.File.ReadAllText(file))!["points"]!.AsArray()
            .SelectMany(point => new[] { point!["ottawa"], point["gatineau"], point["bothSides"] })
            .OfType<JsonNode>()
            .SelectMany(rule => rule["citations"]!.AsArray())
            .Select(citation => codes[citation!["verification"]!["status"]!.GetValue<string>()]);
    }

    [Fact]
    public void Embeds_the_files_of_the_repository_byte_for_byte_under_a_logical_name_outside_the_catalog()
    {
        var assembly = typeof(BeyondMoneyCatalog).Assembly;
        var names = assembly.GetManifestResourceNames().Select(name => name.Replace('\\', '/')).ToList();

        names.ShouldContain("beyond-money/2026.json");
        names.ShouldNotContain(name => name.StartsWith(BeyondMoneyCatalog.Folder, StringComparison.Ordinal));
        var embedded = BeyondMoneyCatalog.EmbeddedFiles(assembly);
        var onDisk = BeyondMoney.FilesOf(Repository.Root);
        embedded.Keys.ShouldBe(onDisk.Keys, ignoreOrder: true);
        embedded.ShouldAllBe(file => file.Value.SequenceEqual(onDisk[file.Key]));
        ReferenceCatalog.EmbeddedFiles(assembly).Keys.ShouldNotContain(file => file.StartsWith(BeyondMoneyCatalog.Folder, StringComparison.Ordinal));
    }

    [Fact]
    public void Leaves_the_edition_of_the_catalog_unchanged()
    {
        Catalog.Edition.ShouldBe(new ReferenceEdition(Catalog.Years, ReferenceEdition.FingerprintOf(Repository.EmbeddedDataFiles())));
    }

    [Fact]
    public void Names_the_file_of_a_year_without_points()
    {
        Should.Throw<KeyNotFoundException>(() => BeyondMoneyCatalog.LoadEmbedded(Catalog).Of(2027))
            .Message.ShouldBe("data/beyond-money/2027.json: no such file of points beyond money (years present: 2026).");
        Load().Years.ShouldBeEmpty();
    }

    [Fact]
    public void Accepts_a_point_with_the_rule_of_each_side_and_one_alike_on_both_sides()
    {
        var points = Load((File2026, File($"{Point()}, {Point(id: "bridges", sides: $"\"bothSides\": {Side()}")}"))).Of(2026);

        points.Select(point => point.Id).ShouldBe(["winter-tires", "bridges"]);
        points[0].Ottawa!.Text.ShouldBe("Pneus d’hiver obligatoires du 1er décembre au 15 mars.");
        points[0].Gatineau!.Citations.ShouldHaveSingleItem().Quote.ShouldBe(Quote);
        points[1].BothSides!.Citations.ShouldHaveSingleItem().Capture.ShouldBe(Capture);
        points[1].Newcomer.ShouldBe("Le foyer pose des pneus d’hiver à Gatineau.");
    }

    [Fact]
    public void Gathers_the_errors_of_every_file()
    {
        ErrorsOf((File2026, File(Point(extra: ", \"amount\": 300"))), ("data/beyond-money/2027.json", File(Point(id: "winterTires"), year: 2027)))
            .ShouldBe(
            [
                $"{File2026}: $.points[0].amount: unknown field.",
                "data/beyond-money/2027.json: $.points[0]: The id 'winterTires' of a point beyond money is not words in lowercase letters and digits separated by a hyphen.",
            ]);
    }

    [Fact]
    public void Refuses_a_source_that_is_not_in_the_registry()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(source: "source-inconnue"))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldBe(
                $"{File2026}: $.points[0].ottawa.citations[0].source: unknown source 'source-inconnue': declare it in data/sources.json.");
    }

    [Fact]
    public void Refuses_a_second_reading_of_an_agent_that_does_not_name_itself()
    {
        var verification = """{ "status": "counter-checked", "by": "agent", "on": "2026-11-27" }""";

        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(verification: verification))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldStartWith($"{File2026}: $.points[0].ottawa.citations[0].verification: An agent that sets the verification status CounterChecked names itself");
    }

    [Fact]
    public void Refuses_an_unknown_status_and_an_unknown_verifier()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(verification: """{ "status": "checked", "by": "robot", "on": "2026-11-27" }"""))}, \"gatineau\": {Side()}"))
            .ShouldBe(
            [
                $"{File2026}: $.points[0].ottawa.citations[0].verification.status: 'checked' is none of captured, counter-checked, reviewed, disputed.",
                $"{File2026}: $.points[0].ottawa.citations[0].verification.by: 'robot' is none of agent, maintainer.",
            ]);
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
    public void Refuses_a_date_out_of_its_format()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(Citation(extra: ", \"validUntil\": \"31/12/2026\""))}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldBe($"{File2026}: $.points[0].ottawa.citations[0].validUntil: a date written yyyy-mm-dd is expected.");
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
            $"{File2026}: $.points[0]: The id 'winterTires' of a point beyond money is not words in lowercase letters and digits separated by a hyphen.");
    }

    [Fact]
    public void Refuses_an_em_dash_in_a_text()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(rule: "Aucune obligation \u2014 un rabais possible.")}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldBe(
                $"{File2026}: $.points[0].ottawa.rule: no em dash anywhere: write a comma, a colon, parentheses or a full stop instead.");
    }

    [Fact]
    public void Refuses_a_blank_text()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side(rule: " ")}, \"gatineau\": {Side()}"))
            .ShouldHaveSingleItem().ShouldBe($"{File2026}: $.points[0].ottawa.rule: a text that is not blank is expected.");
    }

    [Fact]
    public void Refuses_invalid_JSON_and_a_file_that_is_not_an_object()
    {
        ErrorsOf((File2026, "{ \"year\": 2026,")).ShouldHaveSingleItem().ShouldStartWith($"{File2026}: invalid JSON: ");
        ErrorsOf((File2026, "[]")).ShouldHaveSingleItem().ShouldBe($"{File2026}: $: an object is expected, not Array.");
    }

    [Fact]
    public void Refuses_a_file_without_point()
    {
        ErrorsOf((File2026, """{ "year": 2026, "points": [] }""")).ShouldHaveSingleItem().ShouldBe($"{File2026}: $.points: a list of at least one element is expected.");
    }

    [Fact]
    public void Refuses_a_year_other_than_that_of_the_file_and_a_file_out_of_the_tree()
    {
        ErrorsOf(Point(), year: 2027).ShouldHaveSingleItem().ShouldBe($"{File2026}: $.year: the year of the file, 2026, as a number.");
        ErrorsOf(("data/beyond-money/ecole.json", File(Point()))).ShouldHaveSingleItem().ShouldBe(
            "data/beyond-money/ecole.json: a file of data/beyond-money/ is data/beyond-money/<year>.json, its tax year in four digits.");
    }
}
