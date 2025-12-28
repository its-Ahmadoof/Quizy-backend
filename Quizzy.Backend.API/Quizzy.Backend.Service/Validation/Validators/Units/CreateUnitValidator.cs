using FluentValidation;
using Quizzy.Backend.Service.DTOs.Units;
using Quizzy.Backend.Service.Validation.Localization;

namespace Quizzy.Backend.Service.Validation.Validators.Units;

public class CreateUnitValidator : AbstractValidator<CreateUnitDto>
{
    public CreateUnitValidator()
    {
        RuleFor(x => x.Name)
           .NotEmpty()
           .WithMessage(ValidationMessages.Required("اسم الوحدة"));
    }
}
