using System.Diagnostics;
using Quizzy.Backend.Core.Interfaces.Logging;

namespace Quizzy.Backend.API.Middlewares;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly IFileLogger _fileLogger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger, IFileLogger fileLogger)
    {
        _next = next;
        _logger = logger;
        _fileLogger = fileLogger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        var request = context.Request;
        _logger.LogInformation("Incoming Request: {method} {path}{query}",
            request.Method,
            request.Path,
            request.QueryString);
        await WriteRequestLogAsync($"Incoming {request.Method} {request.Path}{request.QueryString}", context.RequestAborted);

        await _next(context);

        stopwatch.Stop();

        var response = context.Response;
        _logger.LogInformation("Response: {statusCode} for {method} {path} in {elapsed}ms",
            response.StatusCode,
            request.Method,
            request.Path,
            stopwatch.ElapsedMilliseconds);
        await WriteRequestLogAsync(
            $"Response {response.StatusCode} for {request.Method} {request.Path} in {stopwatch.ElapsedMilliseconds}ms",
            context.RequestAborted);
    }

    private async Task WriteRequestLogAsync(string message, CancellationToken cancellationToken)
    {
        try
        {
            await _fileLogger.LogAsync(message, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            // Respect request cancellation without raising an additional error
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist request log entry to file");
        }
    }
}
