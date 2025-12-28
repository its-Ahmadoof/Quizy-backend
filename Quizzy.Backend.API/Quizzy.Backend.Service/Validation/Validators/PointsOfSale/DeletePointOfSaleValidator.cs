using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.PointsOfSale.Requests;
using Quizzy.Backend.Service.Validation.Utilities;

namespace Quizzy.Backend.Service.Validation.Validators.PointsOfSale;

public class DeletePointOfSaleValidator : EntityExistenceValidator<DeletePointOfSaleDto, PointOfSale>
{
    public DeletePointOfSaleValidator(IUnitOfWork uow)
        : base(uow, u => u.PointOfSaleRepository, dto => dto.Id)
    {
    }
}
