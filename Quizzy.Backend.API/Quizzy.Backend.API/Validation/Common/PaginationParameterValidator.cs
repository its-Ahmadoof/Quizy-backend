using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.Core.DTOs;

namespace Quizzy.Backend.API.Validation.Common;

public class PaginationParameterValidator : AbstractValidator<PaginationParameter>
{
    public PaginationParameterValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage(ValidationMessages.MustBePositive("رقم الصفحة"));

        RuleFor(x => x.PerPage)
            .InclusiveBetween(1, 1000)
            .WithMessage(ValidationMessages.MustBeBetween("عدد العناصر في الصفحة", 1, 1000));
    }
}
