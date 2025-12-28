using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Subjects.Requests;

namespace Quizzy.Backend.API.Validation.Subjects;

public class SubjectRequestValidator : AbstractValidator<SubjectRequest>
{
    public SubjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم المادة"));

        RuleFor(x => x.ClassIds)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("صف"))
            .Must(ids => ids.All(id => id != Guid.Empty))
            .WithMessage(ValidationMessages.Invalid("معرّف الصف"));
    }
}
