using OttawaVsGatineau.Features.Benefits;
using OttawaVsGatineau.Features.Childcare;
using OttawaVsGatineau.Features.Comparison;
using OttawaVsGatineau.Features.Housing;
using OttawaVsGatineau.Features.Sources;
using OttawaVsGatineau.Features.Taxation;
using OttawaVsGatineau.Features.Transportation;
using OttawaVsGatineau.Shared.Behaviors;
using OttawaVsGatineau.Shared.Http;
using OttawaVsGatineau.Shared.Messaging;
using OttawaVsGatineau.Shared.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
// A date and time without its offset is answered with 400 instead of being read in the time zone of the server.
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new ExplicitOffsetJsonConverter()));
// The clock handlers inject instead of reading DateTime.UtcNow (HS010); the host does not register it.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddMediator();
builder.Services.AddPipelineBehaviors();
builder.Services.AddSourcesModule();
builder.Services.AddTaxationModule();
builder.Services.AddChildcareModule();
builder.Services.AddBenefitsModule();
builder.Services.AddHousingModule();
builder.Services.AddTransportationModule();
builder.Services.AddComparisonModule();

var app = builder.Build();

app.UseExceptionHandler();

app.MapSourcesModule();
app.MapTaxationModule();
app.MapChildcareModule();
app.MapBenefitsModule();
app.MapHousingModule();
app.MapTransportationModule();
app.MapComparisonModule();

app.Run();
