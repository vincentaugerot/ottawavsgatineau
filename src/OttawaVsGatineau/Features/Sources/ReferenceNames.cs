using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Features.Sources;

// The codes by which the API writes the grid of confidence (docs/architecture.md, D3), the same in the responses of every module:
// the authority of a source as data/sources.json writes it (A to D), the status of the verification of a citation as data/README.md
// writes it (captured, counter-checked, reviewed, disputed; task 4.6a), and the level a value or a line shows (official, estimate,
// to-confirm).
public static class ReferenceNames
{
    public const string Official = "official";

    public const string Estimate = "estimate";

    public const string ToConfirm = "to-confirm";

    public static string NameOf(SourceAuthority authority) => ReferenceDataReader.NameOf(authority);

    public static string NameOf(VerificationStatus status) => ReferenceDataReader.NameOf(status);

    public static string NameOf(ConfidenceLevel level) =>
        level switch
        {
            ConfidenceLevel.Official => Official,
            ConfidenceLevel.Estimate => Estimate,
            ConfidenceLevel.ToConfirm => ToConfirm,
            _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Not a confidence level."),
        };
}
