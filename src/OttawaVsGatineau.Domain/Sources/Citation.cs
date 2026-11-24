using System.Globalization;
using System.Text.RegularExpressions;

namespace OttawaVsGatineau.Domain.Sources;

// Where a value comes from: its source, the exact text quoted and its location, the capture that proves it (D4), the day it
// was recorded, how it was read and where its verification stands, and for a current price the last day it holds
// (docs/architecture.md, D3). The level the site shows follows from it, through ConfidenceOn.
public sealed partial record Citation
{
    public Citation(
        Source source,
        string quote,
        string location,
        string capture,
        DateOnly recordedOn,
        Interpretation interpretation,
        Verification verification,
        DateOnly? validUntil = null)
    {
        if (source is null)
            throw new DomainException("A citation needs its source.");
        if (string.IsNullOrWhiteSpace(quote))
            throw new DomainException($"A citation of the source '{source.Id}' needs the exact text it quotes.");
        if (string.IsNullOrWhiteSpace(location))
            throw new DomainException($"A citation of the source '{source.Id}' needs the location of its quote.");
        if (!IsCaptureId(capture))
            throw new DomainException(
                $"The capture '{capture}' of a citation of the source '{source.Id}' is not <yyyy-mm-dd>-<publisher>-<subject> in lowercase letters, digits and hyphens.");
        if (interpretation is null)
            throw new DomainException($"A citation of the source '{source.Id}' needs its interpretation.");
        if (verification is null)
            throw new DomainException($"A citation of the source '{source.Id}' needs its verification.");
        if (validUntil < recordedOn)
            throw new DomainException(
                $"A citation of the source '{source.Id}' cannot stop holding on {validUntil:yyyy-MM-dd}, before it was recorded on {recordedOn:yyyy-MM-dd}.");

        Source = source;
        Quote = quote;
        Location = location;
        Capture = capture;
        RecordedOn = recordedOn;
        Interpretation = interpretation;
        Verification = verification;
        ValidUntil = validUntil;
    }

    public Source Source { get; }

    public string Quote { get; }

    public string Location { get; }

    // The id of the capture in data/captures/, written by tools/capture.
    public string Capture { get; }

    public DateOnly RecordedOn { get; }

    public Interpretation Interpretation { get; }

    public Verification Verification { get; }

    // The last day a current price holds, such as a listed rent; null for a value of a tax year, which never ages.
    public DateOnly? ValidUntil { get; }

    // The level the site shows on the given day (D3): to confirm unless the maintainer cross-checked or reviewed the citation,
    // an interpretation 3 unless the maintainer reviewed it, and a current price past its last day; otherwise official for a source of
    // authority A or B, an estimate for C or D.
    public ConfidenceLevel ConfidenceOn(DateOnly today)
    {
        if (!Verification.IsConfirmedByMaintainer)
            return ConfidenceLevel.ToConfirm;
        if (Interpretation.Level == InterpretationLevel.Interpreted && Verification.Status != VerificationStatus.Reviewed)
            return ConfidenceLevel.ToConfirm;
        if (ValidUntil < today)
            return ConfidenceLevel.ToConfirm;

        return Source.IsPublicAuthority ? ConfidenceLevel.Official : ConfidenceLevel.Estimate;
    }

    private static bool IsCaptureId(string? capture)
    {
        if (capture is null)
            return false;

        var match = CaptureFormat().Match(capture);
        return match.Success
            && DateOnly.TryParseExact(match.Groups["date"].Value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    // The format that tools/capture accepts (tools/capture/src/capture-id.ts): a date, then at least two words.
    [GeneratedRegex("^(?<date>[0-9]{4}-[0-9]{2}-[0-9]{2})-[a-z0-9]+(-[a-z0-9]+)+$")]
    private static partial Regex CaptureFormat();
}
