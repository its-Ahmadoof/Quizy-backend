using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Classes.Requests;

namespace Quizzy.Backend.API.Validation.Classes;

public class ClassRequestValidator : AbstractValidator<ClassRequest>
{
    public ClassRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم الصف"));
    }
}
