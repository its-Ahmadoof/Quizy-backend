using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Users.Requests;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Users;

public class DeleteUserValidator : EntityExistenceValidator<DeleteUserDto, User>
{
    public DeleteUserValidator(IUnitOfWork uow)
       : base(uow, u => u.UserRepository, dto => dto.Id)
    {
    }
}
