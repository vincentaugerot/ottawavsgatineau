using System.Text.RegularExpressions;

namespace OttawaVsGatineau.Domain.Sources;

// A document that citations quote, an entry of the registry data/sources.json, with its authority set once and justified
// (docs/architecture.md, D3).
public sealed partial record Source
{
    public Source(
        string id,
        string publisher,
        string title,
        Uri url,
        SourceAuthority authority,
        string authorityJustification,
        string language)
    {
        if (id is null || !IdFormat().IsMatch(id))
            throw new DomainException($"The source id '{id}' is not lowercase letters and digits separated by single hyphens.");
        if (string.IsNullOrWhiteSpace(publisher))
            throw new DomainException($"The source '{id}' needs a publisher.");
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException($"The source '{id}' needs a title.");
        if (url is null || !url.IsAbsoluteUri || url.Scheme != Uri.UriSchemeHttps)
            throw new DomainException($"The URL of the source '{id}' is not an absolute https URL.");
        if (!Enum.IsDefined(authority))
            throw new DomainException($"The authority {(int)authority} of the source '{id}' is not A, B, C or D.");
        if (string.IsNullOrWhiteSpace(authorityJustification))
            throw new DomainException($"The authority of the source '{id}' needs a justification.");
        if (language is null || !LanguageFormat().IsMatch(language))
            throw new DomainException($"The language '{language}' of the source '{id}' is not a two-letter lowercase code, such as fr or en.");

        Id = id;
        Publisher = publisher;
        Title = title;
        Url = url;
        Authority = authority;
        AuthorityJustification = authorityJustification;
        Language = language;
    }

    public string Id { get; }

    public string Publisher { get; }

    public string Title { get; }

    public Uri Url { get; }

    public SourceAuthority Authority { get; }

    public string AuthorityJustification { get; }

    // The ISO 639-1 code of the language of the document, such as fr or en.
    public string Language { get; }

    // Whether the source sets or measures the value as a public body (A or B), rather than a private source or our estimate.
    public bool IsPublicAuthority => Authority is SourceAuthority.A or SourceAuthority.B;

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex IdFormat();

    [GeneratedRegex("^[a-z]{2}$")]
    private static partial Regex LanguageFormat();
}
