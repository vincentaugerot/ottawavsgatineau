namespace OttawaVsGatineau.Features.Waitlist;

// The texts of consent of the waitlist, by version, in each language of the site: the text that a person agrees to by checking the
// box of the form, which GET /waitlist/consent serves to the site and whose version JoinWaitlist records with the sign-up (LPRPDE,
// Loi 25: an explicit consent, its text kept). A text once served never changes: a new text is a new version, added after the
// others, and the versions before it stay, so that every version stored keeps its text. The tests pin each text.
public static class WaitlistConsent
{
    // The version that the form of the site shows today.
    public const string CurrentVersion = "1";

    private static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> TextsOfVersion =
        new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal)
        {
            ["1"] = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [WaitlistNames.French] =
                    "J’accepte qu’Ottawa vs Gatineau garde mon courriel et ma langue pour m’annoncer la sortie du rapport détaillé, comme le décrit la politique de confidentialité. Je peux retirer mon consentement en tout temps.",
                [WaitlistNames.English] =
                    "I agree that Ottawa vs Gatineau keeps my email address and my language to tell me when the detailed report comes out, as the privacy policy describes. I can withdraw my consent at any time.",
            },
        };

    // Every version, in the order of their texts, the current one last.
    public static IReadOnlyList<string> AllVersions { get; } = [.. TextsOfVersion.Keys];

    public static bool IsVersion(string? version) => version is not null && TextsOfVersion.ContainsKey(version);

    // The text of a version in a language of the waitlist (WaitlistNames).
    public static string TextOf(string version, string language) =>
        TextsOfVersion.TryGetValue(version, out var texts) && texts.TryGetValue(language, out var text)
            ? text
            : throw new ArgumentException($"The waitlist has no text of consent of version {version} in {language}.", nameof(version));
}
