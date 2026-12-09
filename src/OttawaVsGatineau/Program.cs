using System.Text.Json.Serialization;
using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Features.Waitlist;
using OttawaVsGatineau.Shared.Behaviors;
using OttawaVsGatineau.Shared.Http;
using OttawaVsGatineau.Shared.Messaging;
using OttawaVsGatineau.Shared.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
// A date and time without its offset is answered with 400 instead of being read in the time zone of the server.
// A number is read from a JSON number only, never from a string, which the web defaults accept: the OpenAPI document then types each
// number of a request and a response as a number. No response changes, since the option only reads.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new ExplicitOffsetJsonConverter());
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});
// The clock handlers inject instead of reading DateTime.UtcNow (HS010); the host does not register it.
builder.Services.AddSingleton(TimeProvider.System);
// A request that ASP.NET Core cannot read throws in every environment, not only in Development, so that BadRequestExceptionHandler
// answers it with problem details that name the field at fault, such as income=abc (task 4.6a), instead of a 400 without a body.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
// The OpenAPI document of the API, served at /openapi/v1.json, from which the site generates its TypeScript types (D7).
builder.Services.AddApiDocument();
// The origins whose pages may call the API from a browser, and the limit of requests by address (Shared/Http).
builder.Services.AddCrossOriginPolicy();
builder.Services.AddRateLimitingPerAddress();
// Behind the edge of Railway, the address of the visitor, which the limit by address reads; the responses compressed; the health
// check that Railway calls (task 5.14).
builder.Services.AddForwardedHeadersOfTheEdge();
builder.Services.AddResponseCompressionOfTheApi();
builder.Services.AddHealthCheckOfTheApi();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddMediator();
builder.Services.AddPipelineBehaviors();
// The outbox: the external effects of the commands, published to their after-commit handlers once the commands have committed.
// No module registers one yet: OutboxPublisher stops at start and reads nothing.
builder.Services.AddOutbox();
builder.Services.AddSourcesModule();
builder.Services.AddTaxationModule();
builder.Services.AddChildcareModule();
builder.Services.AddBenefitsModule();
builder.Services.AddHousingModule();
builder.Services.AddTransportationModule();
builder.Services.AddComparisonModule();
builder.Services.AddWaitlistModule();

var app = builder.Build();

app.UseForwardedHeadersOfTheEdge();
app.UseResponseCompression();
app.UseExceptionHandler();
// Before the rate limiter: its 429, like every other response to an allowed origin, carries the CORS headers that a page reads.
app.UseCors();
app.UseRateLimiter();

app.MapOpenApi(ApiDocumentServiceCollectionExtensions.DocumentPath).RequireRateLimiting(RateLimitingServiceCollectionExtensions.PerAddressPolicy);
app.MapHealthCheckOfTheApi();

app.MapSourcesModule();
app.MapTaxationModule();
app.MapChildcareModule();
app.MapBenefitsModule();
app.MapHousingModule();
app.MapTransportationModule();
app.MapComparisonModule();
app.MapWaitlistModule();

app.Run();
