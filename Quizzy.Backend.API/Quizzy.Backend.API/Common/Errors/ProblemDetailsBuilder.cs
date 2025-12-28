using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Text.Json;

namespace Quizzy.Backend.API.Common.Errors;

public class ProblemDetailsBuilder
{
    private readonly JsonSerializerOptions _serializerOptions;

    public ProblemDetailsBuilder(IOptions<JsonOptions> options)
    {
        _serializerOptions = options.Value.JsonSerializerOptions;
    }

    public ProblemDetails Create(
        HttpContext httpContext,
        string errorCode,
        int statusCode,
        string title,
        string detail,
        IDictionary<string, string[]>? errors = null)
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path,
            Type = $"https://httpstatuses.com/{statusCode}"
        };

        problemDetails.Extensions["code"] = errorCode;
        problemDetails.Extensions["traceId"] = traceId;

        if (errors is not null && errors.Any())
        {
            problemDetails.Extensions["errors"] = errors;
        }

        return problemDetails;
    }

    public Task WriteAsync(HttpContext context, ProblemDetails problemDetails, CancellationToken cancellationToken = default)
    {
        context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json; charset=utf-8";
        return JsonSerializer.SerializeAsync(context.Response.Body, problemDetails, _serializerOptions, cancellationToken);
    }
}
