using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Students.Requests;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Students;

public class DeleteStudentValidator : EntityExistenceValidator<DeleteStudentDto, Student>
{
    public DeleteStudentValidator(IUnitOfWork uow)
        : base(uow, u => u.StudentRepository, dto => dto.Id)
    {
    }
}
