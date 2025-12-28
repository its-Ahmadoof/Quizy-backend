using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.PointsOfSale.Requests;

namespace Quizzy.Backend.Service.IServices;

public interface IPointOfSaleService
{
    Task<Result<PagedResult<PointOfSale>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken ct = default);
    Task<Result<IEnumerable<PointOfSale>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<PointOfSale>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> AddAsync(CreatePointOfSaleDto createPointOfSaleDto);
    Task<Guid> UpdateAsync(UpdatePointOfSaleDto updatePointOfSaleDto);
    Task DeleteAsync(DeletePointOfSaleDto deletePointOfSaleDto);
}

