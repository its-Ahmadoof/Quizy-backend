using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Lessons.Request;

namespace Quizzy.Backend.Service.IServices;

public interface ILessonService
{
    Task<Result<PagedResult<Lesson>>> GetAllAsync(PaginationParameter paginationParameter, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<Lesson>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<Lesson>> GetByIdAsync(Guid Id, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(CreateLessonDto createLessonDto);
    Task<IEnumerable<Guid>> AddRangeAsync(IEnumerable<CreateLessonDto> createLessonDtos);
    Task<Guid> UpdateAsync(UpdateLessonDto updateSDto);
    Task DeleteAsync(DeleteLessonDto deleteSubjectDto);
}
