using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Subjects.Requests;
using Quizzy.Backend.API.DTOs.Subjects.Response;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Subjects.Requests;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SubjectsController(ISubjectService subjectService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<GeneralSubjectResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        var subjects = await subjectService.GetAllAsync(paginationParameter);

        return subjects.EnsureMapped(
            result => result.Map(GeneralSubjectResponse.Transform),
            () => ApiException.Internal("تعذر جلب المواد."));
    }

    [HttpGet("Brief")]
    public async Task<ActionResult<IEnumerable<GeneralSubjectResponse>>> GetAllBrief()
    {
        var subjects = await subjectService.GetAllAsync();
        var values = subjects.EnsureValue(() => ApiException.Internal("تعذر جلب المواد."));
        return Ok(values.Select(GeneralSubjectResponse.Transform));
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetByIdAsync(Guid Id, CancellationToken ct = default)
    {
        var result = await subjectService.GetByIdAsync(Id, ct);
        var subject = result.EnsureValue(() => ApiException.NotFound("المادة غير موجودة."));
        return Ok(GeneralSubjectResponse.Transform(subject));
    }

    [HttpPost]
    public async Task<IActionResult> AddSubject(SubjectRequest subjectRequest)
    {
        var subject = new CreateSubjectDto(subjectRequest.Name, subjectRequest.ClassIds);
        var subjectId = await subjectService.AddAsync(subject);
        return Ok(subjectId);
    }

    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateSubject(Guid Id, SubjectRequest subjectRequest)
    {
        var updateSubject = new UpdateSubjectDto(Id, subjectRequest.Name, subjectRequest.ClassIds);
        var subjectId = await subjectService.UpdateAsync(updateSubject);
        return Ok(subjectId);
    }

    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteSubject(Guid Id)
    {
        var deleteSubject = new DeleteSubjectDto(Id);
        await subjectService.DeleteAsync(deleteSubject);
        return Ok();
    }
}
