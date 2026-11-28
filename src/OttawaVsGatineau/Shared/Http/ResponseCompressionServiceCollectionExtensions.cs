using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;

namespace OttawaVsGatineau.Shared.Http;

// The responses of the API compressed with Brotli or gzip for a client that accepts them (task 5.14, asked by 4.6a): a comparison
// with its traces and its citations weighs a few hundred kilobytes, which the simulator fetches at each change of the household. A
// client that sends no Accept-Encoding, such as the tests, receives them as they are.
public static class ResponseCompressionServiceCollectionExtensions
{
    // The types that the API writes: its JSON, its problem details and the text of its health check.
    internal static readonly string[] CompressedTypes = ["application/json", "application/problem+json", "text/plain"];

    public static IServiceCollection AddResponseCompressionOfTheApi(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            // Railway ends TLS at its edge, so the request reaches the API over HTTP: the option changes nothing there, and keeps the
            // compression for a client that calls the API over HTTPS directly. No response holds a secret nor a cookie that an attacker
            // could guess byte by byte from the size of a compressed response (BREACH).
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
            options.MimeTypes = CompressedTypes;
        });
        // The fastest level: a response is computed at each request and never cached, so the time of the compression counts more
        // than its last percent.
        services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Fastest);
        services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Fastest);
        return services;
    }
}
