using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.PointsOfSale.Requests;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.PointsOfSale;

public class UpdatePointOfSaleValidator : EntityExistenceValidator<UpdatePointOfSaleDto, PointOfSale>
{
    public UpdatePointOfSaleValidator(IUnitOfWork uow)
        : base(uow, u => u.PointOfSaleRepository, dto => dto.Id)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.Required("اسم نقطة البيع"))
            .MaximumLength(200).WithMessage(ValidationMessages.MaxLength("اسم نقطة البيع", 200));
        
        RuleFor(x => x.Location)
            .MaximumLength(500).WithMessage(ValidationMessages.MaxLength("الموقع", 500))
            .When(x => !string.IsNullOrEmpty(x.Location));
    }
}
