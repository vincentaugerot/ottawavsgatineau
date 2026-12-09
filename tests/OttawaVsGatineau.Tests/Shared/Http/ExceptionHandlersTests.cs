using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OttawaVsGatineau.Domain;
using OttawaVsGatineau.Shared.Http;

namespace OttawaVsGatineau.Tests.Shared.Http;

// The answers of the HTTP pipeline to an unreadable request, a validation error and a domain error, as Program.cs registers them.
public sealed class ExceptionHandlersTests
{
    [Fact]
    public async Task Answers_an_unreadable_request_with_its_status_and_the_reason_it_could_not_be_read()
    {
        var unreadable = new BadHttpRequestException("Failed to read the body.", StatusCodes.Status400BadRequest, new JsonException("A date and time must be an ISO 8601 string with its offset."));

        var (handled, status, problem) = await Handle(BadRequestHandler, unreadable);

        handled.ShouldBeTrue();
        status.ShouldBe(StatusCodes.Status400BadRequest);
        problem.GetProperty("title").GetString().ShouldBe("The request could not be read.");
        problem.GetProperty("detail").GetString().ShouldBe("A date and time must be an ISO 8601 string with its offset.");
    }

    [Theory]
    [InlineData("Nullable<decimal> Income", "abc", "income", "« abc » n'est pas un montant : écrivez des chiffres, avec un point avant les cents, comme 55000 ou 55000.50.")]
    [InlineData("Nullable<int> TransitTeleworkDays", "1.5", "transitTeleworkDays", "« 1.5 » n'est pas un nombre entier.")]
    [InlineData("Nullable<bool> HeatingIncluded", "oui", "heatingIncluded", "« oui » n'est ni true ni false.")]
    [InlineData("Nullable<DateOnly> From", "hier", "from", "« hier » ne se lit pas.")]
    [InlineData("Nullable<decimal> SecondIncome", "", "secondIncome", "Ce champ est vide : écrivez un montant en chiffres, comme 55000 ou 55000.50.")]
    [InlineData("Nullable<int> Year", "", "year", "Ce champ est vide : écrivez un nombre entier.")]
    [InlineData("Nullable<bool> HeatingIncluded", "", "heatingIncluded", "Ce champ est vide : écrivez true ou false.")]
    [InlineData("Nullable<DateOnly> From", "", "from", "Ce champ est vide.")]
    public async Task Answers_a_parameter_that_does_not_read_as_its_type_with_400_under_its_field(string parameter, string value, string field, string message)
    {
        var unreadable = new BadHttpRequestException($"Failed to bind parameter \"{parameter}\" from \"{value}\".", StatusCodes.Status400BadRequest);

        var (handled, status, problem) = await Handle(BadRequestHandler, unreadable);

        handled.ShouldBeTrue();
        status.ShouldBe(StatusCodes.Status400BadRequest);
        problem.GetProperty("errors").EnumerateObject().Select(error => error.Name).ShouldBe([field]);
        problem.GetProperty("errors").GetProperty(field).EnumerateArray().Select(error => error.GetString()).ShouldBe([message]);
    }

    [Fact]
    public async Task Shortens_an_unreadable_value_too_long_to_repeat()
    {
        var unreadable = new BadHttpRequestException($"Failed to bind parameter \"Nullable<int> Year\" from \"{new string('9', 60)}\".", StatusCodes.Status400BadRequest);

        var (_, _, problem) = await Handle(BadRequestHandler, unreadable);

        problem.GetProperty("errors").GetProperty("year")[0].GetString().ShouldBe($"« {new string('9', 40)}… » n'est pas un nombre entier.");
    }

    [Fact]
    public async Task Answers_a_validation_error_with_400_and_the_failures_by_field_as_the_client_names_it()
    {
        var invalid = new ValidationException([
            new ValidationFailure("RoomId", "'roomId' must not be empty."),
            new ValidationFailure("RoomId", "'roomId' is unknown."),
            new ValidationFailure("Guests[1].Name", "'name' must not be empty.")]);

        var (handled, status, problem) = await Handle(
            services => new ValidationExceptionHandler(services.GetRequiredService<IProblemDetailsService>(), services.GetRequiredService<IOptions<JsonOptions>>()),
            invalid);

        handled.ShouldBeTrue();
        status.ShouldBe(StatusCodes.Status400BadRequest);
        problem.GetProperty("errors").GetProperty("roomId").EnumerateArray().Select(error => error.GetString())
            .ShouldBe(["'roomId' must not be empty.", "'roomId' is unknown."]);
        problem.GetProperty("errors").GetProperty("guests[1].name").EnumerateArray().Select(error => error.GetString())
            .ShouldBe(["'name' must not be empty."]);
    }

    [Fact]
    public async Task Answers_a_broken_rule_with_400_and_a_conflict_with_409()
    {
        var (ruleHandled, ruleStatus, rule) = await Handle(DomainHandler, new DomainException("The period must end after it starts."));
        var (conflictHandled, conflictStatus, conflict) = await Handle(DomainHandler, new ConflictException("The room is already booked."));

        ruleHandled.ShouldBeTrue();
        ruleStatus.ShouldBe(StatusCodes.Status400BadRequest);
        rule.GetProperty("title").GetString().ShouldBe("A business rule was violated.");
        rule.GetProperty("detail").GetString().ShouldBe("The period must end after it starts.");
        conflictHandled.ShouldBeTrue();
        conflictStatus.ShouldBe(StatusCodes.Status409Conflict);
        conflict.GetProperty("title").GetString().ShouldBe("The request conflicts with the current state.");
        conflict.GetProperty("detail").GetString().ShouldBe("The room is already booked.");
    }

    [Fact]
    public async Task Each_handler_leaves_any_other_exception_to_the_next_one()
    {
        var other = new InvalidOperationException("Not an answer of the HTTP pipeline.");

        (await Handle(BadRequestHandler, other)).Handled.ShouldBeFalse();
        (await Handle(
            services => new ValidationExceptionHandler(services.GetRequiredService<IProblemDetailsService>(), services.GetRequiredService<IOptions<JsonOptions>>()),
            other)).Handled.ShouldBeFalse();
        (await Handle(DomainHandler, other)).Handled.ShouldBeFalse();
    }

    private static BadRequestExceptionHandler BadRequestHandler(IServiceProvider services) =>
        new(services.GetRequiredService<IProblemDetailsService>(), services.GetRequiredService<IOptions<JsonOptions>>());

    private static DomainExceptionHandler DomainHandler(IServiceProvider services) => new(services.GetRequiredService<IProblemDetailsService>());

    private static async Task<(bool Handled, int Status, JsonElement Problem)> Handle(Func<IServiceProvider, IExceptionHandler> create, Exception exception)
    {
        await using var services = new ServiceCollection().AddLogging().AddProblemDetails().BuildServiceProvider();
        using var body = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = services, Response = { Body = body } };

        var handled = await create(services).TryHandleAsync(context, exception, TestContext.Current.CancellationToken);

        var problem = body.Length == 0 ? default : JsonDocument.Parse(body.ToArray()).RootElement.Clone();
        return (handled, context.Response.StatusCode, problem);
    }
}
