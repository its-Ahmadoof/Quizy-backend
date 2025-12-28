

using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Classes.Requests;
using Quizzy.Backend.Service.DTOs.Questions.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quizzy.Backend.Service.IServices;

public interface IQuestionService
{

    Task<Result<PagedResult<Question>>> GetAllAsync(PaginationParameter paginationParameter,
     CancellationToken ct = default);
    Task<Result<IEnumerable<Question>>> GetAllAsync(CancellationToken ct = default);
    Task<Result<Question>> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> AddAsync(CreateQuestionDto createQuestionDto);
    Task<Guid> UpdateAsync(CreateQuestionDto updateQuestionDto);
    Task DeleteAsync(Guid id);
}

