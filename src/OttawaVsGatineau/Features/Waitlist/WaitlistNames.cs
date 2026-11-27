using OttawaVsGatineau.Domain.Waitlist;

namespace OttawaVsGatineau.Features.Waitlist;

// The codes of the languages that the API reads and writes for the waitlist, the same as those of the site (fr, en), and that the
// table stores: never the name nor the number of a member of WaitlistLanguage.
public static class WaitlistNames
{
    public const string French = "fr";

    public const string English = "en";

    private static readonly IReadOnlyDictionary<WaitlistLanguage, string> CodeOfLanguage = new Dictionary<WaitlistLanguage, string>
    {
        [WaitlistLanguage.French] = French,
        [WaitlistLanguage.English] = English,
    };

    private static readonly IReadOnlyDictionary<string, WaitlistLanguage> LanguageOfCode =
        CodeOfLanguage.ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.Ordinal);

    // In the order of the site: French first.
    public static IReadOnlyList<string> AllLanguages { get; } = [French, English];

    public static bool IsLanguage(string? code) => code is not null && LanguageOfCode.ContainsKey(code);

    public static WaitlistLanguage LanguageOf(string code) =>
        LanguageOfCode.TryGetValue(code, out var language)
            ? language
            : throw new ArgumentException($"The language {code} is not one of {string.Join(", ", AllLanguages)}.", nameof(code));

    public static string CodeOf(WaitlistLanguage language) =>
        CodeOfLanguage.TryGetValue(language, out var code)
            ? code
            : throw new ArgumentOutOfRangeException(nameof(language), language, "A language of the waitlist without its code.");
}
