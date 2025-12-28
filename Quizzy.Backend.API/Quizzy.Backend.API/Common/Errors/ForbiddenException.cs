namespace Quizzy.Backend.API.Common.Errors;

public sealed class ForbiddenException : ApiException
{
    public ForbiddenException(string? userMessage = null)
        : base(ApiErrorCodes.Forbidden, StatusCodes.Status403Forbidden, userMessage)
    {
    }
}
