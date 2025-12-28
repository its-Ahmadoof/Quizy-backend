using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Classes.Responses;
using Quizzy.Backend.API.DTOs.Questions.Requests;
using Quizzy.Backend.API.DTOs.Quizes.Response;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class QestionsController(IQuestionService questionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<QuestionResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        var result = await questionService.GetAllAsync(paginationParameter);
        return result.EnsureMapped(
            questions => questions.Map(question => QuestionResponse.Transform(question)),
            () => ApiException.Internal("طتعذر طلب قائمة الأسئلة."));
    }


    [HttpGet("Brief")]
    public async Task<ActionResult<IEnumerable<BriefQuestionResponse>>> GetAll()
    {
        var result = await questionService.GetAllAsync();
        var items = result.EnsureValue(() => ApiException.Internal("طتعذر طلب قائمة الأسئلة."));
        return Ok(items.Select(BriefQuestionResponse.Transform));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<QuestionResponse>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var result = await questionService.GetByIdAsync(id, ct);
        var question = result.EnsureValue(() => ApiException.NotFound("السؤال غير موجود."));
        return QuestionResponse.Transform(question);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> AddAsync(CreateQuestionRequest createQuestionRequest)
    {
        var newQuestionId = await questionService.AddAsync(createQuestionRequest.ToDto());
        return Ok(newQuestionId);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> UpdateAsync(Guid id, CreateQuestionRequest questionRequest)
    {
        var newQuestionId = await questionService.UpdateAsync(questionRequest.ToDto(id));
        return Ok(newQuestionId);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        await questionService.DeleteAsync(id);
        return Ok();
    }
}
