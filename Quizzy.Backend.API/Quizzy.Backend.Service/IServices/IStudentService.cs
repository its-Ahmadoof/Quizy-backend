using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Students.Requests;

namespace Quizzy.Backend.Service.IServices;

public interface IStudentService
{
    Task<Result<PagedResult<Student>>> GetAllAsync(PaginationParameter paginationParameter,
        CancellationToken ct = default);
    Task<Result<Student>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> AddAsync(CreateStudentDto studentDto);
    Task<Guid> UpdateAsync(UpdateStudentDto updateStudentDto);
    Task DeleteAsync(DeleteStudentDto deleteStudentDto);
}
