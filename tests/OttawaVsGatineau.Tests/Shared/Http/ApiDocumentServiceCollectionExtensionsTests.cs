using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.OpenApi;
using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.Tests.Shared.Http;

public sealed class ApiDocumentServiceCollectionExtensionsTests
{
    [Fact]
    public void Names_each_query_parameter_in_camel_case_and_leaves_the_others_as_they_are()
    {
        var operation = new OpenApiOperation
        {
            Parameters =
            [
                new OpenApiParameter { Name = "SecondTransitTeleworkDays", In = ParameterLocation.Query },
                new OpenApiParameter { Name = "Year", In = ParameterLocation.Query },
                new OpenApiParameter { Name = "Id", In = ParameterLocation.Path }
            ]
        };

        ApiDocumentServiceCollectionExtensions.NameQueryParametersInCamelCase(operation);

        operation.Parameters.Select(parameter => parameter.Name).ShouldBe(["secondTransitTeleworkDays", "year", "Id"]);
    }

    [Fact]
    public void Leaves_out_of_the_required_properties_those_that_JSON_omits_when_they_are_null()
    {
        var schema = new OpenApiSchema { Required = new HashSet<string> { "year", "dwelling", "cars" } };

        ApiDocumentServiceCollectionExtensions.LeaveOutOfRequiredWhatJsonOmits(schema, JsonSerializerOptions.Web.GetTypeInfo(typeof(Sample)));

        schema.Required.ShouldBe(["year"], ignoreOrder: true);
    }

    private sealed record Sample(
        int Year,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Dwelling,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] int[]? Cars);
}
