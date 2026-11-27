using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace OttawaVsGatineau.Shared.Http;

// The OpenAPI document of the API (docs/architecture.md, D7), from which the site generates its TypeScript types: every endpoint
// with its parameters and the responses that its TypedResults declare. Program.cs serves it with app.MapOpenApi(), at
// /openapi/v1.json. Two transformers make it say what the API reads and writes.
public static class ApiDocumentServiceCollectionExtensions
{
    public const string DocumentPath = "/openapi/v1.json";

    public static IServiceCollection AddApiDocument(this IServiceCollection services) =>
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "Ottawa vs Gatineau";
                return Task.CompletedTask;
            });
            options.AddOperationTransformer((operation, _, _) =>
            {
                NameQueryParametersInCamelCase(operation);
                return Task.CompletedTask;
            });
            options.AddSchemaTransformer((schema, context, _) =>
            {
                LeaveOutOfRequiredWhatJsonOmits(schema, context.JsonTypeInfo);
                return Task.CompletedTask;
            });
        });

    // [AsParameters] names each parameter of the query string after the property of its request, such as Year, while the API, its
    // validation errors and the URL of the site write it in camelCase, such as year: the binding reads either, the document gives
    // the name in camelCase.
    internal static void NameQueryParametersInCamelCase(OpenApiOperation operation)
    {
        foreach (var parameter in operation.Parameters?.OfType<OpenApiParameter>() ?? [])
        {
            if (parameter.In == ParameterLocation.Query && parameter.Name is { } name)
                parameter.Name = JsonNamingPolicy.CamelCase.ConvertName(name);
        }
    }

    // A property that the response leaves out when it is null, by [JsonIgnore(Condition = WhenWritingNull)], such as the dwelling of a
    // comparison without one, is optional in the document, never required.
    internal static void LeaveOutOfRequiredWhatJsonOmits(OpenApiSchema schema, System.Text.Json.Serialization.Metadata.JsonTypeInfo type)
    {
        if (schema.Required is not { Count: > 0 } required)
            return;

        foreach (var property in type.Properties)
        {
            var ignore = property.AttributeProvider?.GetCustomAttributes(typeof(JsonIgnoreAttribute), inherit: true)
                .OfType<JsonIgnoreAttribute>()
                .FirstOrDefault();
            if (ignore?.Condition is JsonIgnoreCondition.WhenWritingNull or JsonIgnoreCondition.WhenWritingDefault)
                required.Remove(property.Name);
        }
    }
}
