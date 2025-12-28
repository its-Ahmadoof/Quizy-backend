using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Units.Requests;

namespace Quizzy.Backend.API.Validation.Units;

public class UnitRequestValidator : AbstractValidator<UnitRequest>
{
    public UnitRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم الوحدة"));

        RuleFor(x => x.Desc)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("وصف الوحدة"));

        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف المادة"));
    }
}
