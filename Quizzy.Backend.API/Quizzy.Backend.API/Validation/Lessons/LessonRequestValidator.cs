using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Lesson.Requests;

namespace Quizzy.Backend.API.Validation.Lessons;

public class LessonRequestValidator : AbstractValidator<LessonRequest>
{
    public LessonRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم الدرس"));

        RuleFor(x => x.UnitId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("معرّف الوحدة"));
    }
}

public class LessonRequestListValidator : AbstractValidator<List<LessonRequest>>
{
    public LessonRequestListValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("درس"));

        RuleForEach(x => x).SetValidator(new LessonRequestValidator());
    }
}
