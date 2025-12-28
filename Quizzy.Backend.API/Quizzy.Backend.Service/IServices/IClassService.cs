using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Classes.Requests;

namespace Quizzy.Backend.Service.IServices;

public interface IClassService
{
    Task<Result<PagedResult<Class>>> GetAllAsync(PaginationParameter paginationParameter,
        CancellationToken ct = default);
    Task<Result<IEnumerable<Class>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<Class>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> AddAsync(CreateClassDto createClassDto);
    Task<Guid> UpdateAsync(UpdateClassDto updateClassDto);
    Task DeleteAsync(DeleteClassDto deleteClassDto);
}