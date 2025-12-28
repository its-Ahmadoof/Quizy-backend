using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.Quizes.Requests;
using Quizzy.Backend.API.Validation.Questions;

namespace Quizzy.Backend.API.Validation.Quizes;

public class QuizRequestValidator : AbstractValidator<QuizRequest>
{
    public QuizRequestValidator()
    {
        RuleFor(x => x.TeacherId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("›??›??›??›??›?? ›??›??›??›??›??›??"));

        RuleFor(x => x.TimeExpiration)
            .GreaterThan(0)
            .WithMessage(ValidationMessages.MustBePositive("›??›??›??›??›?? ›??›??›??›??›??›??›?? ›??›??›??›??›??›??›??›??"));

        RuleFor(x => x.Questions)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("›??›?ƒ??›??›??"));

        RuleForEach(x => x.Questions)
            .SetValidator(new QuestionRequestValidator());

        RuleFor(x => x.Questions)
            .Must(qs => qs.Select(q => q.Order).Distinct().Count() == qs.Count)
            .WithMessage("Question order values must be unique.")
            .When(x => x.Questions is { Count: > 0 });

        RuleForEach(x => x.EntityIds ?? new List<Guid>())
            .Must(id => id != Guid.Empty)
            .WithMessage(ValidationMessages.Invalid("›??›??›??›??›?? ›??›??›??›??›?›?›??"));
    }
}

public class SubmitQuizResultRequestValidator : AbstractValidator<SubmitQuizResultRequest>
{
    public SubmitQuizResultRequestValidator()
    {
        RuleFor(x => x.StudentId)
            .Must(id => !id.HasValue || id.Value != Guid.Empty)
            .WithMessage(ValidationMessages.Invalid("›??›??›??›??›?? ›??›??›??›??›??›??"));

        RuleFor(x => x.Questions)
            .NotEmpty()
            .WithMessage(ValidationMessages.ListNotEmpty("›??›?ƒ??›??›??"));

        RuleForEach(x => x.Questions)
            .SetValidator(new QuestionResultRequestValidator());
    }
}

public class QuestionResultRequestValidator : AbstractValidator<QuestionResultRequest>
{
    public QuestionResultRequestValidator()
    {
        RuleFor(x => x.QuestionId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("›??›??›??›??›?? ›??›??›??›?ƒ??›??›??"));

        RuleFor(x => x.AnswerId)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("Answer is required."));

        RuleFor(x => x.TimeSpentSeconds)
            .GreaterThanOrEqualTo(0)
            .WithMessage(ValidationMessages.Invalid("›??›??›??›??›?? ›??›??›??›??›??›??›??›??›??"));
    }
}
