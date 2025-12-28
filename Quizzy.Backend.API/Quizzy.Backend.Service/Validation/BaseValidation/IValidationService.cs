namespace Quizzy.Backend.Service.Validation.BaseValidation;
public interface IValidationService
{
    Task ValidateAsync<T>(T instance, CancellationToken ct = default);
}
