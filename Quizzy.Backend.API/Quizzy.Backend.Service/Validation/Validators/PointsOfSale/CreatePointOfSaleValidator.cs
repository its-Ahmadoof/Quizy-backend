using FluentValidation;
using Quizzy.Backend.Service.DTOs.PointsOfSale.Requests;
using Quizzy.Backend.Service.Validation.Localization;

namespace Quizzy.Backend.Service.Validation.Validators.PointsOfSale;

public class CreatePointOfSaleValidator : AbstractValidator<CreatePointOfSaleDto>
{
    public CreatePointOfSaleValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("اسم نقطة البيع"))
            .MaximumLength(200).WithMessage(ValidationMessages.MaxLength("اسم نقطة البيع", 200));
        
        RuleFor(x => x.Location)
            .MaximumLength(500).WithMessage(ValidationMessages.MaxLength("الموقع", 500))
            .When(x => !string.IsNullOrEmpty(x.Location));
    }
}





