using Microsoft.AspNetCore.Http;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Quizes.Requests;
using Quizzy.Backend.Service.DTOs.Quizes.Responses;
using System.Collections.Generic;

namespace Quizzy.Backend.Service.IServices;

public interface IQuizService
{
    Task<Result<PagedResult<Quiz>>> GetAll(PaginationParameter paginationParameter, QuizFilterDto? filter, Guid? studentId, CancellationToken cancellationToken);
    Task<Result<IEnumerable<Quiz>>> GetAllAsync(Guid? studentId = null, CancellationToken ct = default);
    Task<Result<Dictionary<Guid, int>>> GetQuizCountsByTeacherIdsAsync(IEnumerable<Guid> teacherIds, CancellationToken cancellationToken = default);
    Task<Result<Quiz>> Get(Guid id, Guid? studentId, CancellationToken cancellationToken);
    Task<Result<Quiz>> GetQuizByTeacherId(Guid teacherId, CancellationToken cancellationToken);
    Task<Result<Quiz>> GetQuizBySbjectId(Guid subjectId, CancellationToken cancellationToken);
    Task<Result<IEnumerable<Quiz>>> GetQuizzesByTeacherIdAsync(Guid teacherId, Guid? studentId = null, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<Quiz>>> GetQuizzesBySubjectIdAsync(Guid subjectId, Guid? studentId = null, CancellationToken cancellationToken = default);
    Task<Result<QuizSubmissionResult>> SubmitQuizResultAsync(SubmitQuizResultDto dto, CancellationToken cancellationToken = default);
    Task<Result<StudentQuizAnswersResult>> GetStudentQuizAnswersAsync(Guid quizId, Guid studentId, CancellationToken cancellationToken = default);
    Task<Guid> AddAsync(CreateQuizDto createQuizDto);
    Task<Guid> UpdateAsync(UpdateQuizDto createQuizDto);
    Task DeleteAsync(DeleteQuizDto deleteQuizDto);
}
