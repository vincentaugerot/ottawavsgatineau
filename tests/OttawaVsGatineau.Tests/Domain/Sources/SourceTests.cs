using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Domain.Sources;

namespace OttawaVsGatineau.Tests.Domain.Sources;

public sealed class SourceTests
{
    private static readonly Uri Url = SourcesSamples.Url;

    [Fact]
    public void Holds_the_values_it_is_built_with_and_equals_another_built_with_the_same()
    {
        var source = new Source("cra-indexation-2026", "Agence du revenu du Canada", "Indexation 2026", Url, SourceAuthority.A, "The CRA sets the amounts.", "fr");

        source.Id.ShouldBe("cra-indexation-2026");
        source.Publisher.ShouldBe("Agence du revenu du Canada");
        source.Title.ShouldBe("Indexation 2026");
        source.Url.ShouldBe(Url);
        source.Authority.ShouldBe(SourceAuthority.A);
        source.AuthorityJustification.ShouldBe("The CRA sets the amounts.");
        source.Language.ShouldBe("fr");
        source.ShouldBe(new Source("cra-indexation-2026", "Agence du revenu du Canada", "Indexation 2026", new Uri(Url.ToString()), SourceAuthority.A, "The CRA sets the amounts.", "fr"));
        source.ShouldNotBe(SourcesSamples.Source(SourceAuthority.B, "cra-indexation-2026"));
    }

    [Theory]
    [InlineData("cra")]
    [InlineData("cra-2026")]
    [InlineData("cra-indexation-2026")]
    public void Accepts_an_id_of_lowercase_words_separated_by_hyphens(string id)
    {
        SourcesSamples.Source(id: id).Id.ShouldBe(id);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("CRA-indexation")]
    [InlineData("cra_indexation")]
    [InlineData("cra indexation")]
    [InlineData("-cra")]
    [InlineData("cra-")]
    [InlineData("cra--indexation")]
    [InlineData("indexation-é")]
    public void Refuses_an_id_other_than_lowercase_words_separated_by_hyphens(string? id)
    {
        Should.Throw<DomainException>(() => SourcesSamples.Source(id: id!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Refuses_an_empty_publisher(string? publisher)
    {
        Should.Throw<DomainException>(() => new Source("cra", publisher!, "Title", Url, SourceAuthority.A, "Justified.", "fr"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Refuses_an_empty_title(string? title)
    {
        Should.Throw<DomainException>(() => new Source("cra", "CRA", title!, Url, SourceAuthority.A, "Justified.", "fr"));
    }

    [Theory]
    [InlineData("http://www.canada.ca/fr.html")]
    [InlineData("ftp://www.canada.ca/fr.html")]
    [InlineData("/fr/agence-revenu.html")]
    public void Refuses_a_url_other_than_an_absolute_https_url(string url)
    {
        Should.Throw<DomainException>(() => new Source("cra", "CRA", "Title", new Uri(url, UriKind.RelativeOrAbsolute), SourceAuthority.A, "Justified.", "fr"));
    }

    [Fact]
    public void Refuses_a_missing_url()
    {
        Should.Throw<DomainException>(() => new Source("cra", "CRA", "Title", null!, SourceAuthority.A, "Justified.", "fr"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void Refuses_an_authority_other_than_A_B_C_or_D(int authority)
    {
        Should.Throw<DomainException>(() => new Source("cra", "CRA", "Title", Url, (SourceAuthority)authority, "Justified.", "fr"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Refuses_an_empty_justification_of_its_authority(string? justification)
    {
        Should.Throw<DomainException>(() => new Source("cra", "CRA", "Title", Url, SourceAuthority.A, justification!, "fr"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("FR")]
    [InlineData("fra")]
    [InlineData("fr-CA")]
    public void Refuses_a_language_other_than_a_two_letter_lowercase_code(string? language)
    {
        Should.Throw<DomainException>(() => new Source("cra", "CRA", "Title", Url, SourceAuthority.A, "Justified.", language!));
    }

    [Theory]
    [InlineData(SourceAuthority.A, true)]
    [InlineData(SourceAuthority.B, true)]
    [InlineData(SourceAuthority.C, false)]
    [InlineData(SourceAuthority.D, false)]
    public void Is_a_public_authority_for_A_and_B_only(SourceAuthority authority, bool isPublic)
    {
        SourcesSamples.Source(authority).IsPublicAuthority.ShouldBe(isPublic);
    }
}
