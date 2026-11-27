using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.Tests.Shared.Http;

public sealed class CrossOriginServiceCollectionExtensionsTests
{
    [Theory]
    [InlineData("http://localhost:4321", true)]
    [InlineData("https://ottawavsgatineau.com", true)]
    [InlineData("https://ottawavsgatineau.com/", false)]
    [InlineData("https://ottawavsgatineau.com/fr", false)]
    [InlineData("ftp://ottawavsgatineau.com", false)]
    [InlineData("ottawavsgatineau.com", false)]
    [InlineData("*", false)]
    public void Accepts_as_an_allowed_origin_only_what_a_browser_sends_in_its_Origin_header(string origin, bool accepted) =>
        CrossOriginOptions.IsOrigin(origin).ShouldBe(accepted);
}
