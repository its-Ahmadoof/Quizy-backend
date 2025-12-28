using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Questions.Requests;

namespace Quizzy.Backend.API.Validation.Questions;

public class AnswerRequestValidator : AbstractValidator<AnswerRequest>
{
    public AnswerRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("â?áć á?â?á?á?á?á?á?"));
    }
}

public class CreateQuestionRequestValidator : AbstractValidator<CreateQuestionRequest>
{
    public CreateQuestionRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("á?â?â?á?â? á?â?á?á”á?â?"));

        RuleFor(x => x.Hint)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("á?â?á?â?â?â?á?"));

        RuleFor(x => x.LessonIds)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("á?á?á?"))
            .Must(ids => ids.All(id => id != Guid.Empty))
            .WithMessage(ValidationMessages.Invalid("â?á?á?â?â? á?â?á?á?á?"));

        RuleFor(x => x.Answers)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("á?á?á?á?á?"))
            .Must(list => list.Count(a => a.IsCorrect) == 1)
            .WithMessage("â?á?á? á?á?á?â?á?á? á?á?á?á?á? áćá?â?á?á? â?á?á?á?á? â?â?áú.");

        RuleForEach(x => x.Answers)
            .SetValidator(new AnswerRequestValidator());
    }
}

public class QuestionRequestValidator : AbstractValidator<QuestionRequest>
{
    public QuestionRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("á?â?â?á?â? á?â?á?á”á?â?"));

        RuleFor(x => x.Hint)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("á?â?á?â?â?â?á?"));

        RuleFor(x => x.LessonIds)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("á?á?á?"))
            .Must(ids => ids.All(id => id != Guid.Empty))
            .WithMessage(ValidationMessages.Invalid("â?á?á?â?â? á?â?á?á?á?"));

        RuleFor(x => x.Answers)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("á?á?á?á?á?"))
            .Must(list => list.Count(a => a.IsCorrect) == 1)
            .WithMessage("â?á?á? á?á?á?â?á?á? á?á?á?á?á? áćá?â?á?á? â?á?á?á?á? â?â?áú.");

        RuleForEach(x => x.Answers)
            .SetValidator(new AnswerRequestValidator());

        RuleFor(x => x.Order)
            .GreaterThan(0)
            .WithMessage(ValidationMessages.MustBePositive("á?â?á?á?á? á?â?â?á?â? â?â?á?"));
    }
}
