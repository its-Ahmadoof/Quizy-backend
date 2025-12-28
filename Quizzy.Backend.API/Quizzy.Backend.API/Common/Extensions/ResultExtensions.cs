using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.API.Common.Extensions;

public static class ResultExtensions
{
    public static T EnsureValue<T>(this Result<T> result, Func<ApiException> exceptionFactory)
    {
        if (result.IsSuccess && result.Value is not null)
        {
            return result.Value;
        }

        throw exceptionFactory();
    }

    public static TResult EnsureMapped<T, TResult>(this Result<T> result, Func<T, TResult> mapper, Func<ApiException> exceptionFactory)
    {
        var value = result.EnsureValue(exceptionFactory);
        return mapper(value);
    }
}
