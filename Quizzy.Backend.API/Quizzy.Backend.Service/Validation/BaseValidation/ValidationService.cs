using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;

namespace Quizzy.Backend.Service.Validation.BaseValidation;

public sealed class ValidationService : IValidationService
{
    private readonly IServiceProvider _serviceProvider;
    public ValidationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task ValidateAsync<T>(T instance, CancellationToken ct = default)
    {
        var validator = _serviceProvider.GetService<IValidator<T>>();
        if (validator is null) return; // No validator registered → skip

        ValidationResult result = await validator.ValidateAsync(instance, ct);
        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            throw new ValidationException("فشل التحقق من البيانات", result.Errors);
        }
    }
}
