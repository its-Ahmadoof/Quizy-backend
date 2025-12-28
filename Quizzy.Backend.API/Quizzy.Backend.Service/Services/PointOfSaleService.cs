using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Constant;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.PointsOfSale.Requests;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Validation.BaseValidation;

namespace Quizzy.Backend.Service.Services;

public class PointOfSaleService(IUnitOfWork uow, IValidationService validator) : IPointOfSaleService
{
    public async Task<Result<PagedResult<PointOfSale>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<PointOfSale>()
                .Include(x => x.QrCodes)
                .Paginate(paginationParameter.Page, paginationParameter.PerPage)
;
            
            var pointOfSales = await uow.PointOfSaleRepository.PagedListAsync(spec, ct);
            return Result<PagedResult<PointOfSale>>.Success(pointOfSales);
        }
        catch (Exception ex)
        {
            return Result<PagedResult<PointOfSale>>.Failure(ex.Message);
        }
    }

    public async Task<Result<IEnumerable<PointOfSale>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<PointOfSale>()
                .Include(x => x.QrCodes);
            
            var pointOfSales = await uow.PointOfSaleRepository.ListAsync(spec, ct);
            return Result<IEnumerable<PointOfSale>>.Success(pointOfSales);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<PointOfSale>>.Failure(ex.Message);
        }
    }

    public async Task<Result<PointOfSale>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        try
        {
            var spec = new BaseSpecification<PointOfSale>(x => x.Id == id)
                .Include(x => x.QrCodes)
                .UseCache(CacheKeys<PointOfSale>.ById(id));
            
            var pointOfSale = await uow.PointOfSaleRepository.GetBySpecAsync(spec, ct);
            
            if (pointOfSale == null)
            {
                return Result<PointOfSale>.Failure("Point of sale not found");
            }

            return Result<PointOfSale>.Success(pointOfSale);
        }
        catch (Exception ex)
        {
            return Result<PointOfSale>.Failure(ex.Message);
        }
    }

    public async Task<Guid> AddAsync(CreatePointOfSaleDto createPointOfSaleDto)
    {
        await validator.ValidateAsync(createPointOfSaleDto);
        
        var pointOfSale = new PointOfSale
        {
            Id = Guid.NewGuid(),
            Name = createPointOfSaleDto.Name,
            Location = createPointOfSaleDto.Location
        };
        
        await uow.PointOfSaleRepository.AddAsync(pointOfSale);
        await uow.CompleteAsync();
        
        return pointOfSale.Id;
    }

    public async Task<Guid> UpdateAsync(UpdatePointOfSaleDto updatePointOfSaleDto)
    {
        await validator.ValidateAsync(updatePointOfSaleDto);
        
        var pointOfSale = await uow.PointOfSaleRepository.GetByIdAsync(updatePointOfSaleDto.Id);
        
        if (pointOfSale == null)
        {
            throw new InvalidOperationException("Point of sale not found");
        }
        
        pointOfSale.Name = updatePointOfSaleDto.Name;
        pointOfSale.Location = updatePointOfSaleDto.Location;
        
        await uow.PointOfSaleRepository.UpdateAsync(pointOfSale);
        await uow.CompleteAsync();
        
        return pointOfSale.Id;
    }

    public async Task DeleteAsync(DeletePointOfSaleDto deletePointOfSaleDto)
    {
        await validator.ValidateAsync(deletePointOfSaleDto.Id);
        
        var pointOfSale = await uow.PointOfSaleRepository.GetByIdAsync(deletePointOfSaleDto.Id);
        
        if (pointOfSale == null)
        {
            throw new InvalidOperationException("Point of sale not found");
        }
        
        await uow.PointOfSaleRepository.DeleteAsync(pointOfSale);
        await uow.CompleteAsync();
    }
}

