using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Auth.Requests;

namespace Quizzy.Backend.API.Validation.Auth;

public class AuthRequestValidator : AbstractValidator<AuthRequest>
{
    public AuthRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم المستخدم"));

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("كلمة المرور"))
            .MinimumLength(6)
            .WithMessage(ValidationMessages.MinLength("كلمة المرور", 6));
    }
}
