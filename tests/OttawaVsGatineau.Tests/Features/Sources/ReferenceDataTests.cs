using System.Text;
using System.Text.RegularExpressions;
using OttawaVsGatineau.Domain.Sources;
using OttawaVsGatineau.Features.Sources;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The real reference data of data/, as the web project embeds them, and the examples of data/README.md. These tests guard every
// task that writes data: a citation whose capture is missing or whose quote is not in its capture fails the check.
public sealed partial class ReferenceDataTests
{
    [Fact]
    public void Embeds_every_reference_file_of_data_and_nothing_else()
    {
        var onDisk = Repository.EmbeddedDataFiles();

        var catalog = ReferenceCatalog.LoadEmbedded();

        catalog.Files.ShouldBe(onDisk.Keys.Order(StringComparer.Ordinal));
        catalog.Files.ShouldContain(ReferenceCatalog.SourcesFile);
        catalog.Edition.Fingerprint.ShouldBe(ReferenceEdition.FingerprintOf(onDisk));
    }

    [Fact]
    public void Every_citation_of_the_reference_data_is_quoted_in_its_capture()
    {
        var catalog = ReferenceCatalog.LoadEmbedded();

        CapturedCitations.ErrorsOf(catalog, Repository.Captures).ShouldBeEmpty();
    }

    [Fact]
    public void Every_period_of_effect_of_the_reference_data_is_well_formed()
    {
        var catalog = ReferenceCatalog.LoadEmbedded();

        EffectivePeriods.ErrorsOf(catalog).ShouldBeEmpty();
        catalog.Document(2026, Jurisdiction.Quebec, "benefits").Count("$.familyAllowance.periods").ShouldBeGreaterThan(0);
    }

    [Fact]
    public void The_examples_of_the_README_of_data_are_valid_and_quoted_in_their_capture()
    {
        var readme = File.ReadAllText(Path.Combine(Repository.Data, "README.md"));
        var examples = Example().Matches(readme).ToDictionary(
            match => match.Groups["path"].Value,
            match => Encoding.UTF8.GetBytes(match.Groups["json"].Value));

        examples.Keys.ShouldBe(["data/sources.json", "data/2026/federal/income-tax.json"]);
        var catalog = ReferenceCatalog.Load(examples);
        var document = catalog.Document(2026, Jurisdiction.Federal, "income-tax");
        document.Count("$.brackets").ShouldBe(2);
        document.FindValue("$.brackets[1].upTo").ShouldBeNull();
        CapturedCitations.ErrorsOf(catalog, Repository.Captures).ShouldBeEmpty();
    }

    [Fact]
    public void Every_source_of_the_example_registry_of_the_README_is_in_the_registry_of_data()
    {
        var readme = File.ReadAllText(Path.Combine(Repository.Data, "README.md"));
        var registry = Example().Matches(readme).Single(match => match.Groups["path"].Value == ReferenceCatalog.SourcesFile).Groups["json"].Value;

        // The README shows the registry abridged to its first sources: each one must be in data/sources.json, word for word,
        // at the same position, while the registry grows with every task that writes data.
        var example = ReferenceCatalog.Load(new Dictionary<string, byte[]> { [ReferenceCatalog.SourcesFile] = Encoding.UTF8.GetBytes(registry) }).Sources;
        example.ShouldNotBeEmpty();
        ReferenceCatalog.LoadEmbedded().Sources.Take(example.Count).ShouldBe(example);
    }

    [GeneratedRegex("<!-- example: (?<path>\\S+) -->\\r?\\n```json\\r?\\n(?<json>.*?)\\r?\\n```", RegexOptions.Singleline)]
    private static partial Regex Example();
}
