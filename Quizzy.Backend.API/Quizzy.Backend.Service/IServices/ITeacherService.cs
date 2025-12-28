using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Teachers.Requests;
namespace Quizzy.Backend.Service.IServices;

public interface ITeacherService
{
    Task<Result<PagedResult<Teacher>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken ct = default);
    Task<Result<IEnumerable<Teacher>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<Teacher>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> AddAsync(CreateTeacherDto createTeacherDto);
    Task<Guid> UpdateAsync(UpdateTeacherDto updateTeacherDto);
    Task DeleteAsync(Guid Id);
}