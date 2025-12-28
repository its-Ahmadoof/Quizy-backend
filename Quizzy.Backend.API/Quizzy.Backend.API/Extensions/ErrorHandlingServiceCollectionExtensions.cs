using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Localization;

namespace Quizzy.Backend.API.Extensions;

public static class ErrorHandlingServiceCollectionExtensions
{
    public static IServiceCollection AddApiErrorHandling(this IServiceCollection services)
    {
        services.AddSingleton<IErrorMessageProvider, ErrorMessageProvider>();
        services.AddSingleton<ProblemDetailsBuilder>();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var messageProvider = context.HttpContext.RequestServices.GetRequiredService<IErrorMessageProvider>();
                var problemBuilder = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsBuilder>();

                var errors = context.ModelState
                    .Where(kvp => kvp.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value!.Errors
                            .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                                ? "قيمة غير صالحة"
                                : e.ErrorMessage)
                            .ToArray());

                var language = context.HttpContext.Request.Headers.AcceptLanguage.FirstOrDefault();
                var (title, detail) = messageProvider.GetTexts(ApiErrorCodes.ValidationFailed, null, language);
                var problem = problemBuilder.Create(
                    context.HttpContext,
                    ApiErrorCodes.ValidationFailed,
                    StatusCodes.Status422UnprocessableEntity,
                    title,
                    detail,
                    errors);

                return new ObjectResult(problem)
                {
                    StatusCode = StatusCodes.Status422UnprocessableEntity
                };
            };
        });

        return services;
    }
}
