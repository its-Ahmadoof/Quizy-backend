using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Teachers.Requests;
using Quizzy.Backend.API.DTOs.Teachers.Responses;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Teachers.Requests;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TeachersController(ITeacherService teacherService, IQuizService quizService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<GeneralTeacherResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        var teachersResult = await teacherService.GetAllAsync(paginationParameter);
        var teacherPage = teachersResult.EnsureValue(() => ApiException.Internal("تعذر جلب المعلمين."));

        var teacherIds = teacherPage.Items.Select(t => t.Id).ToList();
        var quizCounts = teacherIds.Count == 0
            ? new Dictionary<Guid, int>()
            : (await quizService.GetQuizCountsByTeacherIdsAsync(teacherIds))
                .EnsureValue(() => ApiException.Internal("تعذر جلب إحصائيات الاختبارات."));

        return teacherPage.Map(teacher =>
        {
            var response = GeneralTeacherResponse.Transfrom(teacher);
            response.NumberOfQuizzes = quizCounts.TryGetValue(teacher.Id, out var count) ? count : 0;
            return response;
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GeneralTeacherResponse>> GetById(Guid id)
    {
        var teacherResult = await teacherService.GetByIdAsync(id);
        var teacher = teacherResult.EnsureValue(() => ApiException.NotFound("المعلم غير موجود."));

        var response = GeneralTeacherResponse.Transfrom(teacher);

        var quizCountsResult = await quizService.GetQuizCountsByTeacherIdsAsync(new[] { id });
        var quizCounts = quizCountsResult.EnsureValue(() => ApiException.Internal("تعذر جلب إحصائيات الاختبارات."));

        if (quizCounts.TryGetValue(id, out var count))
        {
            response.NumberOfQuizzes = count;
        }

        return Ok(response);
    }

    [HttpGet("Brief")]
    public async Task<ActionResult<IEnumerable<BriefTeacherResponse>>> GetAllBriefs()
    {
        var teachers = await teacherService.GetAllAsync();
        var values = teachers.EnsureValue(() => ApiException.Internal("تعذر جلب المعلمين."));

        return Ok(values.Select(BriefTeacherResponse.Transform));
    }

    [HttpPost]
    public async Task<IActionResult> AddTeacher(TeacherRequest teacherRequest)
    {
        var createDto = new CreateTeacherDto(
          teacherRequest.FirstName,
          teacherRequest.LastName,
          teacherRequest.PhoneNumber,
          teacherRequest.Description,
          teacherRequest.Url,
          teacherRequest.ClassSubjects
          .Select(cs => new TeacherClassSubjectDto(cs.SubjectId, cs.ClassId))
          .ToList());

        var teacherId = await teacherService.AddAsync(createDto);

        return Ok(teacherId);
    }

    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateTeacher(Guid id, TeacherRequest teacherRequest)
    {
        var updateDto = new UpdateTeacherDto(
         id,
           teacherRequest.FirstName,
          teacherRequest.LastName,
         teacherRequest.PhoneNumber,
         teacherRequest.Description,
         teacherRequest.Url,
         teacherRequest.ClassSubjects
         .Select(cs => new TeacherClassSubjectDto(cs.SubjectId, cs.ClassId))
         .ToList());
        var updateteacher = await teacherService.UpdateAsync(updateDto);
        return Ok(updateteacher);
    }

    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteTeacher(Guid Id)
    {
        await teacherService.DeleteAsync(Id);
        return Ok();
    }
}
