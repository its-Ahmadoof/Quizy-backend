using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Units;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Units;

public class UpdateUnitValidator : EntityExistenceValidator<UpdateUnitDto, Unit>
{
    public UpdateUnitValidator(IUnitOfWork uow)
        : base(uow, u => u.UnitRepository, dto => dto.Id)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم الوحدة"));
    }
}
