using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Infrastructure.Persistence;
using Quizzy.Backend.Service.DTOs.Subjects.Requests;
using Quizzy.Backend.Service.DTOs.Units;

namespace Quizzy.Backend.Service.IServices;

public interface IUnitService
{
    Task<Result<PagedResult<Unit>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<Unit>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<Unit>> GetByIdAsync(Guid Id, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(CreateUnitDto createUnitDto);
    Task<Guid> UpdateAsync(UpdateUnitDto updateUnitDto);
    Task DeleteAsync(DeleteUnitDto deleteUnitDto);
}
