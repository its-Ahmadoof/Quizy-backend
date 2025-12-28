using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Teachers.Requests;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Teachers;

public class UpdateTeacherValidator : EntityExistenceValidator<UpdateTeacherDto, Teacher>
{
    public UpdateTeacherValidator(IUnitOfWork uow)
        : base(uow, u => u.TeacherRepository, dto => dto.Id)
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("الاسم الأول"));

        RuleFor(x => x.Phone)
            .MaximumLength(15)
            .WithMessage(ValidationMessages.MaxLength("رقم الجوال", 15));

        RuleFor(x => x.Desc)
            .MaximumLength(500)
            .WithMessage(ValidationMessages.MaxLength("الوصف", 500));
    }
}
