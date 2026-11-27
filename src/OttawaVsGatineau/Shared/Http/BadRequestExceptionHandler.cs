using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;

namespace OttawaVsGatineau.Shared.Http;

// A request that ASP.NET Core cannot read, such as a malformed JSON body or a date without its offset, answered with its status,
// 400 in general. Minimal APIs throw it instead of answering once RouteHandlerOptions.ThrowOnBadRequest is on, which Program.cs sets in
// every environment: without this handler, it would become a 500.
// A parameter of the query string that does not read as its type, such as income=abc (task 4.6a), is answered as a validation error
// under the name of its field, as the validators name it, so that a page shows it next to that field: one field at a time, the first
// that ASP.NET Core fails to read.
internal sealed partial class BadRequestExceptionHandler(IProblemDetailsService problemDetails, IOptions<JsonOptions> json) : IExceptionHandler
{
    // The longest part of an unreadable value that the message repeats.
    private const int LongestValueShown = 40;

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException badRequest)
            return false;

        httpContext.Response.StatusCode = badRequest.StatusCode;
        // The status is the answer: a client whose Accept header refuses problem details still gets it, without a body.
        await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = UnreadableParameter().Match(badRequest.Message) is { Success: true } parameter
                ? new HttpValidationProblemDetails(new Dictionary<string, string[]>
                {
                    [FieldOf(parameter.Groups["name"].Value)] = [MessageOf(parameter.Groups["type"].Value, parameter.Groups["value"].Value)],
                })
                : new Microsoft.AspNetCore.Mvc.ProblemDetails { Title = "The request could not be read.", Detail = badRequest.InnerException?.Message ?? badRequest.Message },
        });
        return true;
    }

    // The field as the client writes it, Income as income.
    private string FieldOf(string parameter) => json.Value.SerializerOptions.PropertyNamingPolicy?.ConvertName(parameter) ?? parameter;

    // What the value should have been, in French, the language of the site that shows it. An empty value, such as the income of a
    // field left blank (secondIncome=), is named as such rather than repeated.
    private static string MessageOf(string type, string value)
    {
        var kind = TypeName().Match(type).Groups["type"].Value;
        if (value.Length == 0)
        {
            return kind switch
            {
                "decimal" or "double" => "Ce champ est vide : écrivez un montant en chiffres, comme 55000 ou 55000.50.",
                "int" or "long" => "Ce champ est vide : écrivez un nombre entier.",
                "bool" => "Ce champ est vide : écrivez true ou false.",
                _ => "Ce champ est vide.",
            };
        }

        var shown = value.Length <= LongestValueShown ? value : value[..LongestValueShown] + "…";
        return kind switch
        {
            "decimal" or "double" => $"« {shown} » n'est pas un montant : écrivez des chiffres, avec un point avant les cents, comme 55000 ou 55000.50.",
            "int" or "long" => $"« {shown} » n'est pas un nombre entier.",
            "bool" => $"« {shown} » n'est ni true ni false.",
            _ => $"« {shown} » ne se lit pas.",
        };
    }

    // The message of ASP.NET Core for a parameter it cannot read: Failed to bind parameter "Nullable<decimal> Income" from "abc".
    [GeneratedRegex("^Failed to bind parameter \"(?<type>.+) (?<name>[A-Za-z0-9_]+)\" from \"(?<value>.*)\"\\.$", RegexOptions.CultureInvariant | RegexOptions.Singleline)]
    private static partial Regex UnreadableParameter();

    // The type of a parameter, without Nullable<>: decimal of Nullable<decimal>.
    [GeneratedRegex("^(?:Nullable<)?(?<type>[^<>]+)>?$", RegexOptions.CultureInvariant)]
    private static partial Regex TypeName();
}
