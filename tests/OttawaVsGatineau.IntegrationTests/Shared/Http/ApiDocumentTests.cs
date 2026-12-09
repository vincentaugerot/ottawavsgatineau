using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Comparison.CompareHouseholds;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.IntegrationTests.Shared.Http;

// The OpenAPI document that the API serves (D7, task 4.3), from which the site generates its TypeScript types: each endpoint with its
// parameters, named as the query string names them, and the responses that its TypedResults declare.
public sealed class ApiDocumentTests(PostgresDatabase database)
{
    [Fact]
    public async Task Describes_GET_comparisons_with_every_parameter_of_its_query_string_and_its_response()
    {
        var document = await DocumentAsync();

        var operation = Operation(document, ComparisonModule.Route);
        ParameterNames(operation).ShouldBe(
            [
                "year", "income", "workplace", "secondIncome", "secondWorkplace", "child", "bedrooms", "ottawaNeighbourhood",
                "gatineauNeighbourhood", "heatingIncluded", "car", "transitTeleworkDays", "secondTransitTeleworkDays", "ottawaHomePrice",
                "gatineauHomePrice", "firstHome"
            ]);
        // Each parameter of the query, none forgotten when one is added.
        ParameterNames(operation).ShouldBe(typeof(CompareHouseholdsQuery).GetConstructors().Single().GetParameters()
            .Select(parameter => JsonNamingPolicy.CamelCase.ConvertName(parameter.Name!)));
        ParameterSchema(operation, "year")["type"]!.GetValue<string>().ShouldBe("integer");
        ParameterSchema(operation, "income")["type"]!.GetValue<string>().ShouldBe("number");
        ParameterSchema(operation, "child")["type"]!.GetValue<string>().ShouldBe("array");
        ParameterSchema(operation, "car")["type"]!.GetValue<string>().ShouldBe("array");
        ParameterSchema(operation, "heatingIncluded")["type"]!.GetValue<string>().ShouldBe("boolean");
        ParameterSchema(operation, "ottawaHomePrice")["type"]!.GetValue<string>().ShouldBe("integer");
        ParameterSchema(operation, "gatineauHomePrice")["type"]!.GetValue<string>().ShouldBe("integer");
        ParameterSchema(operation, "firstHome")["type"]!.GetValue<string>().ShouldBe("boolean");
        ResponseSchema(operation).ShouldBe("#/components/schemas/ComparisonDto");
        operation["tags"]!.AsArray().Select(tag => tag!.GetValue<string>()).ShouldBe(["Comparison"]);
    }

    [Fact]
    public async Task Types_the_numbers_as_numbers_and_leaves_optional_what_a_response_omits()
    {
        var document = await DocumentAsync();

        var comparison = Schema(document, "ComparisonDto");
        comparison["properties"]!["year"]!["type"]!.GetValue<string>().ShouldBe("integer");
        comparison["properties"]!["grossIncome"]!["type"]!.GetValue<string>().ShouldBe("number");
        var required = comparison["required"]!.AsArray().Select(name => name!.GetValue<string>()).ToList();
        required.ShouldContain("lines");
        required.ShouldContain("edition");
        // Left out of the response without a dwelling, without a house or its purchase, without a car, and without the public transit
        // of an adult.
        required.ShouldNotContain("dwelling");
        required.ShouldNotContain("home");
        required.ShouldNotContain("purchase");
        required.ShouldNotContain("cars");
        Schema(document, "AdultDto")["required"]!.AsArray().Select(name => name!.GetValue<string>()).ShouldNotContain("transit");
    }

    // GET /sources/beyond-money (task 4.4): a point leaves out the sides it has not, a citation its last day without one, a
    // verification its note without one.
    [Fact]
    public async Task Leaves_optional_the_sides_of_a_point_beyond_money_and_what_a_citation_omits()
    {
        var document = await DocumentAsync();

        var point = Operation(document, SourcesModule.Route + "/beyond-money");
        ParameterNames(point).ShouldBe(["year"]);
        ResponseSchema(point).ShouldBe("#/components/schemas/BeyondMoneyPointDto");
        Required(document, "BeyondMoneyPointDto").ShouldBe(["id", "title", "recordedOn", "newcomer"]);
        Required(document, "BeyondMoneyCitationDto").ShouldBe(["source", "quote", "location", "capture", "recordedOn", "interpretation", "verification", "confidence"]);
        Required(document, "BeyondMoneyVerificationDto").ShouldBe(["status", "by", "on"]);
    }

    private static List<string> Required(JsonNode document, string schema) =>
        [.. Schema(document, schema)["required"]!.AsArray().Select(name => name!.GetValue<string>())];

    [Fact]
    public async Task Describes_GET_sources_GET_housing_neighbourhoods_and_GET_comparisons_archetypes()
    {
        var document = await DocumentAsync();

        var sources = Operation(document, SourcesModule.Route);
        ParameterNames(sources).ShouldBe(["year", "status"]);
        ResponseSchema(sources).ShouldBe("#/components/schemas/SourceDto");

        var neighbourhoods = Operation(document, HousingModule.Route + "/neighbourhoods");
        ParameterNames(neighbourhoods).ShouldBe(["year"]);
        ResponseSchema(neighbourhoods).ShouldBe("#/components/schemas/NeighbourhoodDto");

        var archetypes = Operation(document, ComparisonModule.Route + "/archetypes");
        ParameterNames(archetypes).ShouldBe(["year"]);
        ResponseSchema(archetypes).ShouldBe("#/components/schemas/HouseholdArchetypeDto");
        document["info"]!["title"]!.GetValue<string>().ShouldBe("Ottawa vs Gatineau");
    }

    // An endpoint added to a module is in the document without a test of its own: every GET of the application is there, but the
    // document itself, the health check that Railway calls (task 5.14) and that of the outbox, which the site never reads.
    [Fact]
    public async Task Describes_every_endpoint_of_the_modules()
    {
        await using var app = new AppFactory(database);
        var document = await DocumentAsync(app);

        var endpoints = app.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>()
            .Select(endpoint => "/" + endpoint.RoutePattern.RawText!.Trim('/'))
            .Where(route => route != ApiDocumentServiceCollectionExtensions.DocumentPath && route != ApiHealthCheckServiceCollectionExtensions.HealthPath
                && route != ApiHealthCheckServiceCollectionExtensions.OutboxHealthPath)
            .Distinct()
            .Order()
            .ToList();
        endpoints.ShouldNotBeEmpty();
        document["paths"]!.AsObject().Select(path => path.Key).Order().ShouldBe(endpoints);
    }

    private async Task<JsonNode> DocumentAsync()
    {
        await using var app = new AppFactory(database);
        return await DocumentAsync(app);
    }

    private static async Task<JsonNode> DocumentAsync(AppFactory app)
    {
        var response = await app.CreateClient().GetAsync(ApiDocumentServiceCollectionExtensions.DocumentPath, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/json");
        var document = JsonNode.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        document.ShouldNotBeNull();
        document["openapi"]!.GetValue<string>().ShouldStartWith("3.");
        return document;
    }

    private static JsonNode Operation(JsonNode document, string path)
    {
        var item = document["paths"]![path];
        item.ShouldNotBeNull($"The document has no path {path}.");
        item.AsObject().Select(method => method.Key).ShouldBe(["get"]);
        return item["get"]!;
    }

    private static IEnumerable<string> ParameterNames(JsonNode operation) =>
        operation["parameters"]!.AsArray().Select(parameter =>
        {
            parameter!["in"]!.GetValue<string>().ShouldBe("query");
            return parameter["name"]!.GetValue<string>();
        });

    private static JsonNode ParameterSchema(JsonNode operation, string name) =>
        operation["parameters"]!.AsArray().Single(parameter => parameter!["name"]!.GetValue<string>() == name)!["schema"]!;

    // The schema of the 200: that of its DTO, or of each element of its list. Each endpoint of the API has a validator, so it declares
    // its 400 too, the problem details of the validation (ProducesValidationProblem, task 5.H).
    private static string ResponseSchema(JsonNode operation)
    {
        operation["responses"]!.AsObject().Select(response => response.Key).ShouldBe(["200", "400"]);
        operation["responses"]!["400"]!["content"]!["application/problem+json"]!["schema"]!["$ref"]!.GetValue<string>()
            .ShouldBe("#/components/schemas/HttpValidationProblemDetails");
        var schema = operation["responses"]!["200"]!["content"]!["application/json"]!["schema"]!;
        return (schema["$ref"] ?? schema["items"]!["$ref"])!.GetValue<string>();
    }

    private static JsonNode Schema(JsonNode document, string name) => document["components"]!["schemas"]![name]!;
}
