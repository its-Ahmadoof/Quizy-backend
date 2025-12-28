using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Subjects.Requests;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Subjects;

public class UpdateSubjectValidator : EntityExistenceValidator<UpdateSubjectDto, Subject>
{
    public UpdateSubjectValidator(IUnitOfWork uow)
        : base(uow, u => u.SubjectRepository, dto => dto.Id)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم المادة"));
    }
}
