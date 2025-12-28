using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Lessons.Request;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Lessons;

public class DeleteLessonValidator : EntityExistenceValidator<DeleteLessonDto, Lesson>
{
    public DeleteLessonValidator(IUnitOfWork uow)
        : base(uow, u => u.LessonRepository, dto => dto.Id)
    {
    }
}
