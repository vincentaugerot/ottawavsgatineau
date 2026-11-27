using OttawaVsGatineau.Features.Sources;
using static OttawaVsGatineau.Tests.Features.Sources.BeyondMoneySamples;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The points beyond money of data/beyond-money/ (task 3.15): the real files first, their format and their captures, then what only the
// tests check, each quote in its capture, which the application never embeds, on a file written by the test in a clone of its own. The
// refusals of the format are those of BeyondMoneyCatalog (BeyondMoneyCatalogTests).
public sealed class BeyondMoneyTests : IDisposable
{
    private static readonly ReferenceCatalog Catalog = ReferenceCatalog.LoadEmbedded();

    private readonly string _root = Directory.CreateTempSubdirectory("beyond-money-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private IReadOnlyList<string> ErrorsOf(string points, string path = File2026)
    {
        var file = Path.Combine(_root, path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        System.IO.File.WriteAllText(file, File(points));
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
    public void Accepts_a_point_whose_quotes_are_in_their_captures()
    {
        ErrorsOf($"{Point()}, {Point(id: "bridges", sides: $"\"bothSides\": {Side()}")}").ShouldBeEmpty();
    }

    [Fact]
    public void Refuses_a_quote_that_is_not_in_its_capture()
    {
        ErrorsOf(Point(sides: $"\"ottawa\": {Side()}, \"gatineau\": {Side(Citation(quote: "Pneus obligatoires toute l’année."))}"))
            .ShouldHaveSingleItem().ShouldBe(
                $"{File2026}: $.points[0].gatineau.citations[0].quote: \"Pneus obligatoires toute l’année.\" is not in data/captures/{Capture}/text.txt, even with whitespace normalized: copy the exact text of the capture.");
    }

    [Fact]
    public void Refuses_a_capture_that_does_not_exist()
    {
        ErrorsOf($"{Point()}, {Point(id: "bridges", sides: $"\"bothSides\": {Side(Citation(capture: "2026-11-27-quebec-aucune-capture"))}")}")
            .ShouldHaveSingleItem().ShouldStartWith($"{File2026}: $.points[1].bothSides.citations[0].capture: no capture '2026-11-27-quebec-aucune-capture'");
    }

    [Fact]
    public void Reports_the_errors_of_the_format_as_the_application_reads_it_and_those_of_each_file()
    {
        System.IO.File.WriteAllText(Path.Combine(Directory.CreateDirectory(Path.Combine(_root, BeyondMoney.Folder)).FullName, "2027.json"), File(Point(), year: 2027));

        ErrorsOf(Point(sides: $"\"gatineau\": {Side(Citation(quote: "Pneus obligatoires toute l’année."))}")).ShouldBe(
        [
            $"{File2026}: $.points[0]: a point has the rule of each side, ottawa and gatineau, or a rule alike on both sides, bothSides alone.",
        ]);

        System.IO.File.WriteAllText(Path.Combine(_root, BeyondMoney.Folder, "2027.json"), File(Point(sides: $"\"bothSides\": {Side(Citation(quote: "Toute l’année."))}"), year: 2027));
        ErrorsOf(Point(extra: ", \"amount\": 300")).ShouldBe(
        [
            $"{File2026}: $.points[0].amount: unknown field.",
            $"data/beyond-money/2027.json: $.points[0].bothSides.citations[0].quote: \"Toute l’année.\" is not in data/captures/{Capture}/text.txt, even with whitespace normalized: copy the exact text of the capture.",
        ]);
    }
}
