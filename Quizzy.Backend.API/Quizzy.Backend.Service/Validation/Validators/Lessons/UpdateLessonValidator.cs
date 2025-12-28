using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Lessons.Request;
using Quizzy.Backend.Service.Validation.Localization;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Lessons;

public class UpdateLessonValidator : EntityExistenceValidator<UpdateLessonDto, Lesson>
{
    public UpdateLessonValidator(IUnitOfWork uow)
        : base(uow, u => u.LessonRepository, dto => dto.Id)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(ValidationMessages.Required("اسم الدرس"));
    }
}
