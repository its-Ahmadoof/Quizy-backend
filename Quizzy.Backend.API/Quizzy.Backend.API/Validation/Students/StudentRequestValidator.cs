using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Students.Requests;

namespace Quizzy.Backend.API.Validation.Students;

public class StudentRequestValidator : AbstractValidator<StudentRequest>
{
    public StudentRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("الاسم الأول"));

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم العائلة"));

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

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("رقم الجوال"));
    }
}

public class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("الاسم الأول"));

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم العائلة"));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("البريد الإلكتروني"))
            .EmailAddress()
            .WithMessage(ValidationMessages.Invalid("البريد الإلكتروني"));

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("رقم الجوال"));
    }
}
