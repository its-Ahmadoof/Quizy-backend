using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Subjects.Requests;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Subjects;

public class DeleteSubjectValidator : EntityExistenceValidator<DeleteSubjectDto, Subject>
{
    public DeleteSubjectValidator(IUnitOfWork uow)
        : base(uow, u => u.SubjectRepository, dto => dto.Id)
    {
    }
}
