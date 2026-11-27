using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;

namespace OttawaVsGatineau.Shared.Http;

// The origins whose pages may call the API from a browser: the site, served from another origin than the API, such as the
// development server of web/ and, later, the domains of phase 5. Read from the section Cors of the configuration, such as
// "Cors": { "AllowedOrigins": [ "http://localhost:4321" ] }, or Cors__AllowedOrigins__0 in the environment. None by default: a
// browser page of any origin is then refused, while a request without an Origin header, such as the build of the site, is not
// concerned. An origin that is not a scheme, a host and a port alone, such as one with a path or a trailing slash, which no browser
// ever sends, stops the start of the application instead of refusing the site silently.
public sealed class CrossOriginOptions
{
    public const string Section = "Cors";

    public string[] AllowedOrigins { get; set; } = [];

    // An origin as a browser sends it in its Origin header: http or https, a host, a port if any, nothing else.
    internal static bool IsOrigin(string origin) =>
        Uri.TryCreate(origin, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
        && string.Equals(origin, uri.GetLeftPart(UriPartial.Authority), StringComparison.OrdinalIgnoreCase);
}

public static class CrossOriginServiceCollectionExtensions
{
    // The methods that the API serves: every endpoint is a GET. A method added to an endpoint, such as the POST of the waitlist, is
    // added here, with the headers it reads.
    internal static readonly string[] AllowedMethods = [HttpMethods.Get];

    // The headers a page may send beyond those that a browser always allows (CORS-safelisted, such as Accept): none, a GET has no body.
    internal static readonly string[] AllowedHeaders = [];

    // The default policy of the application, applied to every request by app.UseCors() in Program.cs: the allowed origins of the
    // configuration, read when the policy is first needed, so that a test sets them with builder.UseSetting.
    public static IServiceCollection AddCrossOriginPolicy(this IServiceCollection services)
    {
        services.AddOptions<CrossOriginOptions>()
            .BindConfiguration(CrossOriginOptions.Section)
            .Validate(
                options => options.AllowedOrigins.All(CrossOriginOptions.IsOrigin),
                "Cors:AllowedOrigins must hold origins only, a scheme http or https, a host and a port if any, such as http://localhost:4321, without a path nor a trailing slash.")
            .ValidateOnStart();
        services.AddCors();
        services.AddOptions<CorsOptions>().Configure<IOptions<CrossOriginOptions>>((cors, origins) =>
            cors.AddDefaultPolicy(policy => policy
                .WithOrigins(origins.Value.AllowedOrigins)
                .WithMethods(AllowedMethods)
                .WithHeaders(AllowedHeaders)));
        return services;
    }
}
