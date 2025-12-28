using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Students.Requests;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Students;

public class UpdateStudentValidator : EntityExistenceValidator<UpdateStudentDto, Student>
{
    public UpdateStudentValidator(IUnitOfWork uow)
        : base(uow, u => u.StudentRepository, dto => dto.Id)
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("الاسم الأول"));

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("البريد الإلكتروني"))
            .EmailAddress()
            .WithMessage(ValidationMessages.Invalid("البريد الإلكتروني"));
    }
}
