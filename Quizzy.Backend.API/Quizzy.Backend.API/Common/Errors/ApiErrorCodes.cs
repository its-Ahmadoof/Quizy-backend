namespace Quizzy.Backend.API.Common.Errors;

public static class ApiErrorCodes
{
    public const string ValidationFailed = "validation_failed";
    public const string Unauthorized = "unauthorized";
    public const string Forbidden = "forbidden";
    public const string NotFound = "not_found";
    public const string Conflict = "conflict";
    public const string BadRequest = "bad_request";
    public const string UnprocessableEntity = "unprocessable_entity";
    public const string InternalServerError = "internal_error";
}
