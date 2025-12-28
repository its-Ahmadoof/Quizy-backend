using FluentValidation;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Classes.Requests;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Classes
{
    public class DeleteClassValidator : EntityExistenceValidator<DeleteClassDto, Class>
    {
        public DeleteClassValidator(IUnitOfWork uow)
            : base(uow, u => u.ClassRepository, dto => dto.Id)
        {

        }

    }
}