using FluentValidation;
using Quizzy.Backend.Service.DTOs.Students.Requests;
using Quizzy.Backend.Service.Validation.Localization;

namespace Quizzy.Backend.Service.Validation.Validators.Students;

public class CreateStudentValidator : AbstractValidator<CreateStudentDto>
{
    public CreateStudentValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("الاسم الأول"));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("البريد الإلكتروني"))
            .EmailAddress()
            .WithMessage(ValidationMessages.Invalid("البريد الإلكتروني"));

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("كلمة المرور"))
            .MinimumLength(6)
            .WithMessage(ValidationMessages.MinLength("كلمة المرور", 6));
    }
}
