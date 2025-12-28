using FluentValidation;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.Validation.Localization;

namespace Quizzy.Backend.Service.Validation.Utilities;

public abstract class EntityExistenceValidator<TDto, TEntity> : AbstractValidator<TDto>
    where TEntity : BaseEntity
    where TDto : class
{
    protected EntityExistenceValidator(
        IUnitOfWork uow,
        Func<IUnitOfWork, IRepository<TEntity>> repoSelector,
        Func<TDto, Guid> idSelector,
        string operationName = "Operation")
    {
        RuleFor(dto => idSelector(dto))
            .NotEmpty().WithMessage(ValidationMessages.Required("المعرّف"))
            .MustAsync(async (id, ct) =>
            {
                var repo = repoSelector(uow);
                return await repo.ExistsAsync(id, ct);
            })
            .WithMessage(ValidationMessages.NotFound("العنصر المطلوب"));
    }
}
