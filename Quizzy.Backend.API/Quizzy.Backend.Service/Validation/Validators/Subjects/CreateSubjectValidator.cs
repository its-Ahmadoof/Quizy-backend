using FluentValidation;
using Quizzy.Backend.Service.DTOs.Subjects.Requests;
using Quizzy.Backend.Service.Validation.Localization;

namespace Quizzy.Backend.Service.Validation.Validators.Subjects;

public class CreateSubjectValidator : AbstractValidator<CreateSubjectDto>
{
    public CreateSubjectValidator()
    {
        RuleFor(x => x.Name)
           .NotEmpty()
           .WithMessage(ValidationMessages.Required("اسم المادة"));
    }
}
