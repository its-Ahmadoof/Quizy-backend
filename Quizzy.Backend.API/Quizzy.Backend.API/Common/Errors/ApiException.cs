using System.Net;

namespace Quizzy.Backend.API.Common.Errors;

public class ApiException : Exception
{
    public string ErrorCode { get; }
    public int StatusCode { get; }
    public string? UserMessage { get; }
    public IDictionary<string, string[]>? Errors { get; }

    protected ApiException(
        string errorCode,
        int statusCode,
        string? userMessage = null,
        IDictionary<string, string[]>? errors = null,
        Exception? inner = null) : base(userMessage ?? errorCode, inner)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
        UserMessage = userMessage;
        Errors = errors;
    }

    public static ApiException Validation(IDictionary<string, string[]> errors, string? userMessage = null) =>
        new(ApiErrorCodes.ValidationFailed, StatusCodes.Status422UnprocessableEntity, userMessage, errors);

    public static ApiException BadRequest(string? userMessage = null, IDictionary<string, string[]>? errors = null) =>
        new(ApiErrorCodes.BadRequest, StatusCodes.Status400BadRequest, userMessage, errors);

    public static ApiException Unauthorized(string? userMessage = null) =>
        new(ApiErrorCodes.Unauthorized, StatusCodes.Status401Unauthorized, userMessage);

    public static ApiException Forbidden(string? userMessage = null) =>
        new(ApiErrorCodes.Forbidden, StatusCodes.Status403Forbidden, userMessage);

    public static ApiException NotFound(string? userMessage = null) =>
        new(ApiErrorCodes.NotFound, StatusCodes.Status404NotFound, userMessage);

    public static ApiException Conflict(string? userMessage = null) =>
        new(ApiErrorCodes.Conflict, StatusCodes.Status409Conflict, userMessage);

    public static ApiException Unprocessable(string? userMessage = null, IDictionary<string, string[]>? errors = null) =>
        new(ApiErrorCodes.UnprocessableEntity, StatusCodes.Status422UnprocessableEntity, userMessage, errors);

    public static ApiException Internal(string? userMessage = null, Exception? inner = null) =>
        new(ApiErrorCodes.InternalServerError, StatusCodes.Status500InternalServerError, userMessage, null, inner);
}
