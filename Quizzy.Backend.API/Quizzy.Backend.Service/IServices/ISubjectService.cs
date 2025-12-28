using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Subjects.Requests;

namespace Quizzy.Backend.Service.IServices;

public interface ISubjectService
{
    Task<Result<PagedResult<Subject>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken cancellationToken = default);
    Task<Result<Subject>> GetByIdAsync(Guid Id, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<Subject>>> GetAllAsync(CancellationToken ct = default);
    Task<Guid> AddAsync(CreateSubjectDto createSubjectDto);
    Task<Guid> UpdateAsync(UpdateSubjectDto updateSubjectDto);
    Task DeleteAsync(DeleteSubjectDto deleteSubjectDto);
}
