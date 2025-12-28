using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Students.Requests;
using Quizzy.Backend.API.DTOs.Students.Responses;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Students.Requests;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<StudentResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        var students = await studentService.GetAllAsync(paginationParameter);

        return students.EnsureMapped(
            result => result.Map(StudentResponse.Transform),
            () => ApiException.Internal("تعذر جلب قائمة الطلاب."));
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetByIdAsync(Guid Id, CancellationToken ct = default)
    {
        var result = await studentService.GetByIdAsync(Id, ct);
        var student = result.EnsureValue(() => ApiException.NotFound("الطالب غير موجود."));
        return Ok(StudentResponse.Transform(student));
    }

    [HttpPost]
    public async Task<IActionResult> AddStudent(StudentRequest studentRequest)
    {
        var student = new CreateStudentDto(
            studentRequest.FirstName,
            studentRequest.LastName,
            studentRequest.Email,
            studentRequest.Password,
            studentRequest.PhoneNumber);

        var studentId = await studentService.AddAsync(student);
        return Ok(studentId);
    }

    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateStudent(Guid Id, UpdateStudentRequest studentRequest)
    {
        var updateStudent = new UpdateStudentDto(
            Id,
            studentRequest.FirstName,
            studentRequest.LastName,
            studentRequest.Email,
            studentRequest.PhoneNumber);

        var studentId = await studentService.UpdateAsync(updateStudent);
        return Ok(studentId);
    }

    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteSudent(Guid Id)
    {
        var deleteStudent = new DeleteStudentDto(Id);
        await studentService.DeleteAsync(deleteStudent);
        return Ok();
    }
}
