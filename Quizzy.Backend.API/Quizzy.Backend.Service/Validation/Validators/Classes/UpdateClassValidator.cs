using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Classes.Requests;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Classes;

public class UpdateClassValidator : EntityExistenceValidator<UpdateClassDto, Class>
{
    public UpdateClassValidator(IUnitOfWork uow)
        : base(uow, u => u.ClassRepository, dto => dto.Id)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم الصف"));
    }
}
