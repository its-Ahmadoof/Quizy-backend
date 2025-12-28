using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.Units;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.Units;

public class DeleteUnitValidator : EntityExistenceValidator<DeleteUnitDto, Unit>
{
    public DeleteUnitValidator(IUnitOfWork uow)
        : base(uow, u => u.UnitRepository, dto => dto.Id)
    {
    }
}
