using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using OttawaVsGatineau.Features.Comparison;

namespace OttawaVsGatineau.IntegrationTests.Shared.Http;

// The responses of the API compressed for a client that accepts it (task 5.14): Brotli first, gzip otherwise, the same bytes once
// decompressed, and nothing changed for a client that asks for no compression, as the tests of the responses of 2026 do.
public sealed class ResponseCompressionTests(PostgresDatabase database)
{
    private const string Archetypes = ComparisonModule.Route + "/archetypes?year=2026";

    [Theory]
    [InlineData("br", "br")]
    [InlineData("gzip", "gzip")]
    [InlineData("gzip, deflate, br", "br")]
    public async Task Compresses_a_response_for_a_client_that_accepts_it(string acceptEncoding, string expected)
    {
        await using var app = new AppFactory(database);
        var client = app.CreateClient();
        var plain = await (await client.GetAsync(Archetypes, TestContext.Current.CancellationToken)).Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken);

        var request = new HttpRequestMessage(HttpMethod.Get, Archetypes);
        request.Headers.TryAddWithoutValidation("Accept-Encoding", acceptEncoding);
        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentEncoding.ShouldBe([expected]);
        response.Headers.Vary.ShouldContain("Accept-Encoding");
        var compressed = await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken);
        compressed.Length.ShouldBeLessThan(plain.Length);
        Decompress(compressed, expected).ShouldBe(plain);
    }

    [Fact]
    public async Task Compresses_the_problem_details_of_a_400()
    {
        await using var app = new AppFactory(database);
        var client = app.CreateClient();

        var request = new HttpRequestMessage(HttpMethod.Get, ComparisonModule.Route + "?year=2026&income=abc");
        request.Headers.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        response.Content.Headers.ContentEncoding.ShouldBe(["gzip"]);
    }

    [Fact]
    public async Task Leaves_a_response_as_it_is_for_a_client_that_accepts_no_compression()
    {
        await using var app = new AppFactory(database);
        var client = app.CreateClient();

        var response = await client.GetAsync(Archetypes, TestContext.Current.CancellationToken);

        response.Content.Headers.ContentEncoding.ShouldBeEmpty();
        (await response.Content.ReadFromJsonAsync<object>(TestContext.Current.CancellationToken)).ShouldNotBeNull();
    }

    private static byte[] Decompress(byte[] bytes, string encoding)
    {
        using var input = new MemoryStream(bytes);
        using Stream decompressing = encoding == "br"
            ? new BrotliStream(input, CompressionMode.Decompress)
            : new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        decompressing.CopyTo(output);
        return output.ToArray();
    }
}
