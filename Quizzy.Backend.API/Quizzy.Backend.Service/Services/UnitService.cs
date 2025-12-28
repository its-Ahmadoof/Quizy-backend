using FluentValidation;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Units;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;
using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.Services;

public class UnitService(IUnitOfWork uow,IValidationService validator) : IUnitService
{
    public async Task<Result<PagedResult<Unit>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Unit>()
                .Include(x => x.Subject)
                .Paginate(paginationParameter.Page, paginationParameter.PerPage);
              //  .UseCache(CacheKeys<Unit>.All);

            return Result<PagedResult<Unit>>.Success(await uow.UnitRepository.PagedListAsync(spec, ct));
        }
        catch (Exception ex)
        {

            return Result<PagedResult<Unit>>.Failure(ex.Message);
        }
    }
    public async Task<Result<IEnumerable<Unit>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<Unit>()
                .Include(x => x.Subject);
            var lessons = await uow.UnitRepository.ListAsync(spec, ct);
            return Result<IEnumerable<Unit>>.Success(lessons);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Unit>>.Failure(ex.Message);
        }
    }

    public async Task<Result<Unit>> GetByIdAsync(Guid Id, CancellationToken ct)
    {
        var spec = new BaseSpecification<Unit>()
              .Include(x => x.Subject);

        var unit = await uow.UnitRepository.GetBySpecAsync(spec, ct);

        return unit is null
            ? Result<Unit>.Failure("Unit not found")
            : Result<Unit>.Success(unit);
    }
    public async Task<Guid> AddAsync(CreateUnitDto createUnitDto)
    {
        await validator.ValidateAsync(createUnitDto);
        var Unit = new Unit
        {
            Name = createUnitDto.Name,
            Description = createUnitDto.Desc,
            SubjectId = createUnitDto.SubjectId
        };
        await uow.UnitRepository.AddAsync(Unit);
        await uow.CompleteAsync();
        return Unit.Id;

    }
    public async Task<Guid> UpdateAsync(UpdateUnitDto updateUnitDto)
    {
        await validator.ValidateAsync(updateUnitDto);
        var unit = await uow.UnitRepository.GetByIdAsync(updateUnitDto.Id);
        var Unit = new Unit
        {
            Name = updateUnitDto.Name,
            Description = updateUnitDto.Desc,
            SubjectId = updateUnitDto.SubjectId
        };
        await uow.UnitRepository.UpdateAsync(Unit);
        await uow.CompleteAsync();
        return Unit.Id;
    }
    public async Task DeleteAsync(DeleteUnitDto deleteUnitDto)
    {
        await validator.ValidateAsync(deleteUnitDto.Id);
        var unit = await uow.UnitRepository.GetByIdAsync(deleteUnitDto.Id);
        await uow.UnitRepository.DeleteAsync(unit);
        await uow.CompleteAsync();
    }
}
