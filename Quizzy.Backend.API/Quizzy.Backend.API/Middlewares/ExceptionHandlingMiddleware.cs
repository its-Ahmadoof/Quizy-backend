using FluentValidation;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Localization;

namespace Quizzy.Backend.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly ProblemDetailsBuilder _problemDetailsBuilder;
    private readonly IErrorMessageProvider _messageProvider;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        ProblemDetailsBuilder problemDetailsBuilder,
        IErrorMessageProvider messageProvider)
    {
        _next = next;
        _logger = logger;
        _problemDetailsBuilder = problemDetailsBuilder;
        _messageProvider = messageProvider;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogWarning("Response already started; unable to render problem details");
            throw exception;
        }

        var language = context.Request.Headers.AcceptLanguage.FirstOrDefault();
        var (statusCode, errorCode, userMessage, errors) = MapException(exception);
        var (title, detail) = _messageProvider.GetTexts(errorCode, userMessage, language);

        var problemDetails = _problemDetailsBuilder.Create(context, errorCode, statusCode, title, detail, errors);
        await _problemDetailsBuilder.WriteAsync(context, problemDetails, context.RequestAborted);
    }

    private (int StatusCode, string ErrorCode, string? Message, IDictionary<string, string[]>? Errors) MapException(Exception exception)
    {
        switch (exception)
        {
            case ForbiddenException forbiddenEx:
                Log(forbiddenEx, LogLevel.Warning);
                return (forbiddenEx.StatusCode, forbiddenEx.ErrorCode, forbiddenEx.UserMessage, forbiddenEx.Errors);
            case ApiException apiEx:
                Log(apiEx);
                return (apiEx.StatusCode, apiEx.ErrorCode, apiEx.UserMessage, apiEx.Errors);
            case ValidationException validationEx:
                Log(validationEx, LogLevel.Warning);
                var validationErrors = validationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "قيمة غير صالحة" : e.ErrorMessage).ToArray());
                return (StatusCodes.Status422UnprocessableEntity, ApiErrorCodes.ValidationFailed, null, validationErrors);
            case UnauthorizedAccessException unauthorizedEx:
                Log(unauthorizedEx, LogLevel.Warning);
                return (StatusCodes.Status401Unauthorized, ApiErrorCodes.Unauthorized, null, null);
            case KeyNotFoundException keyNotFoundEx:
                Log(keyNotFoundEx, LogLevel.Warning);
                return (StatusCodes.Status404NotFound, ApiErrorCodes.NotFound, null, null);
            case ArgumentException argEx:
                Log(argEx, LogLevel.Warning);
                return (StatusCodes.Status400BadRequest, ApiErrorCodes.BadRequest, null, null);
            case InvalidOperationException invalidOpEx:
                Log(invalidOpEx, LogLevel.Warning);
                return (StatusCodes.Status409Conflict, ApiErrorCodes.Conflict, null, null);
            default:
                Log(exception, LogLevel.Error);
                return (StatusCodes.Status500InternalServerError, ApiErrorCodes.InternalServerError, null, null);
        }
    }

    private void Log(Exception ex, LogLevel level = LogLevel.Error)
    {
        if (level == LogLevel.Error)
        {
            _logger.LogError(ex, "Unhandled exception");
        }
        else
        {
            _logger.Log(level, ex, ex.Message);
        }
    }
}
