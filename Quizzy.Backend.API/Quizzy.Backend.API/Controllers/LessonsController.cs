using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Lesson.Requests;
using Quizzy.Backend.API.DTOs.Lesson.Responses;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Lessons.Request;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LessonsController(ILessonService lessonService) : ControllerBase
{
    [HttpGet("Brief")]
    public async Task<ActionResult<IEnumerable<LessonResponse>>> GetAllBrief()
    {
        var lessons = await lessonService.GetAllAsync();
        var value = lessons.EnsureValue(() => ApiException.Internal("تعذر جلب الدروس."));
        return Ok(value.Select(LessonResponse.Transform));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<LessonResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        var lessons = await lessonService.GetAllAsync(paginationParameter);

        return lessons.EnsureMapped(
            response => response.Map(LessonResponse.Transform),
            () => ApiException.Internal("تعذر جلب الدروس."));
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetByIdAsync(Guid Id, CancellationToken ct = default)
    {
        var result = await lessonService.GetByIdAsync(Id, ct);
        var lesson = result.EnsureValue(() => ApiException.NotFound("الدرس غير موجود."));
        return Ok(LessonResponse.Transform(lesson));
    }

    [HttpPost]
    public async Task<IActionResult> AddLesson(LessonRequest lessonRequest)
    {
        var lesson = new CreateLessonDto(lessonRequest.Name, lessonRequest.Desc, lessonRequest.UnitId);
        var lessonId = await lessonService.AddAsync(lesson);
        return Ok(lessonId);
    }

    [HttpPost("List")]
    public async Task<ActionResult<IEnumerable<Guid>>> AddLessons([FromBody] List<LessonRequest> lessonRequests)
    {
        var createLessonDtos = lessonRequests.Select(lr => new CreateLessonDto(lr.Name, lr.Desc, lr.UnitId));
        var lessonIds = await lessonService.AddRangeAsync(createLessonDtos);
        return Ok(lessonIds);
    }

    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateLesson(Guid Id, LessonRequest lessonRequest)
    {
        var updateUnit = new UpdateLessonDto(Id, lessonRequest.Name, lessonRequest.Desc, lessonRequest.UnitId);
        var lessonId = await lessonService.UpdateAsync(updateUnit);
        return Ok(lessonId);
    }

    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteLesson(Guid Id)
    {
        var deleteLesson = new DeleteLessonDto(Id);
        await lessonService.DeleteAsync(deleteLesson);
        return Ok();
    }
}
