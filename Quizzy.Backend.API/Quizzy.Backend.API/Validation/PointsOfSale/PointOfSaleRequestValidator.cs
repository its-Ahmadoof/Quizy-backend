using FluentValidation;
using Quizzy.Backend.API.Common.Localization;
using Quizzy.Backend.API.DTOs.PointsOfSale.Requests;

namespace Quizzy.Backend.API.Validation.PointsOfSale;

public class PointOfSaleRequestValidator : AbstractValidator<PointOfSaleRequest>
{
    public PointOfSaleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم نقطة البيع"));

        RuleFor(x => x.Location)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("موقع نقطة البيع"));
    }
}
