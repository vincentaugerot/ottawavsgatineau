using System.Security.Cryptography;
using System.Text;
using OttawaVsGatineau.Features.Sources;
using static OttawaVsGatineau.Tests.Features.Sources.ReferenceFiles;

namespace OttawaVsGatineau.Tests.Features.Sources;

// The check that ReferenceDataTests runs on the real data, here on captures written by the test in a folder of its own.
public sealed class CapturedCitationsTests : IDisposable
{
    private const string CaptureId = "2026-11-24-cra-taux-federaux";

    // The rows of the table of the federal rates as tools/capture writes them: tabs between the cells, non-breaking spaces.
    private const string CapturedText = "Taux fédéral : 2026\n0 $\t58 523 $\t14 %\n258 482,01 $\tillimité\t33 %\n";

    private readonly string _captures = Directory.CreateTempSubdirectory("captured-citations-").FullName;

    public void Dispose() => Directory.Delete(_captures, recursive: true);

    private void Capture(string id, string text, string? recordedText = null, string? recordedId = null)
    {
        var folder = Directory.CreateDirectory(Path.Combine(_captures, id)).FullName;
        File.WriteAllText(Path.Combine(folder, "text.txt"), text, new UTF8Encoding(false));
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(recordedText ?? text)));
        File.WriteAllText(Path.Combine(folder, "meta.json"), $$"""{ "id": "{{recordedId ?? id}}", "textSha256": "{{hash}}" }""");
    }

    [Fact]
    public void Accepts_citations_whose_quote_is_in_their_capture()
    {
        Capture(CaptureId, CapturedText);

        CapturedCitations.ErrorsOf(ReferenceCatalog.Load(Files()), _captures).ShouldBeEmpty();
    }

    [Fact]
    public void Reports_each_citation_whose_quote_is_not_in_its_capture()
    {
        Capture(CaptureId, CapturedText);
        var catalog = ReferenceCatalog.Load(Files(IncomeTax(firstRate: Cited(0.15m, Citation(quote: "0 $ 58 523 $ 15 %"))))); 

        CapturedCitations.ErrorsOf(catalog, _captures).ShouldBe(
        [
            "data/2026/federal/income-tax.json: $.brackets[0].rate.citation.quote: \"0 $ 58 523 $ 15 %\" is not in "
            + "data/captures/2026-11-24-cra-taux-federaux/text.txt, even with whitespace normalized: copy the exact text of the capture.",
        ]);
    }

    [Fact]
    public void Reports_each_citation_whose_capture_is_missing()
    {
        CapturedCitations.ErrorsOf(ReferenceCatalog.Load(Files()), _captures).ShouldBe(
            new[] { "$.brackets[0].upTo", "$.brackets[0].rate", "$.brackets[1].rate" }
                .Select(path => $"data/2026/federal/income-tax.json: {path}.citation.capture: no capture '2026-11-24-cra-taux-federaux' in "
                    + "data/captures/ (text.txt and meta.json): capture the source with tools/capture under this id."));
    }

    [Fact]
    public void Reports_a_capture_whose_text_was_edited_after_it_was_taken()
    {
        Capture(CaptureId, CapturedText.Replace("14", "15"), recordedText: CapturedText);

        CapturedCitations.ErrorsOf(ReferenceCatalog.Load(Files()), _captures)[0].ShouldBe(
            "data/2026/federal/income-tax.json: $.brackets[0].upTo.citation.capture: the text.txt of data/captures/2026-11-24-cra-taux-federaux/ "
            + "no longer matches the textSha256 of its meta.json: a capture is never edited, capture the source again under a new id.");
    }

    [Fact]
    public void Reports_a_capture_whose_folder_was_renamed()
    {
        Capture(CaptureId, CapturedText, recordedId: "2026-11-23-cra-taux-federaux");

        CapturedCitations.ErrorsOf(ReferenceCatalog.Load(Files()), _captures)[0].ShouldBe(
            "data/2026/federal/income-tax.json: $.brackets[0].upTo.citation.capture: the meta.json of data/captures/2026-11-24-cra-taux-federaux/ "
            + "names the capture '2026-11-23-cra-taux-federaux': a capture is never moved nor renamed.");
    }
}
