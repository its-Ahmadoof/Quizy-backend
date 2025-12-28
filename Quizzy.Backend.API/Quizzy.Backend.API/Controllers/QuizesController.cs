using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Questions.Requests;
using Quizzy.Backend.API.DTOs.Quizes.Requests;
using Quizzy.Backend.API.DTOs.Quizes.Response;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Questions.Requests;
using Quizzy.Backend.Service.DTOs.Quizes.Requests;
using Quizzy.Backend.Service.IServices;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class QuizesController(IQuizService quizService, ISubjectService subjectService, ITeacherService teacherService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<GeneralQuizResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter, [FromQuery] QuizParameter? quizParameter, [FromQuery] Guid? studentId)
    {
        quizParameter ??= new QuizParameter();

        var filter = new QuizFilterDto(quizParameter.SubjectId, quizParameter.TeacherId, quizParameter.IsLesson, quizParameter.IsSolved, quizParameter.IsBought);

        var result = await quizService.GetAll(paginationParameter, filter, studentId, default);

        return result.EnsureMapped(
            quizzes => quizzes.Map(GeneralQuizResponse.Transfrom),
            () => ApiException.Internal("تعذر جلب الاختبارات."));
    }

    [HttpGet("Brief")]
    public async Task<ActionResult<IEnumerable<GeneralQuizResponse>>> GetAllBrief([FromQuery] Guid? studentId)
    {
        var result = await quizService.GetAllAsync(studentId, default);
        var values = result.EnsureValue(() => ApiException.Internal("تعذر جلب الاختبارات."));

        return Ok(values.Select(GeneralQuizResponse.Transfrom));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SpecificQuizResponse>> Get(Guid id)
    {
        var studentId = GetStudentIdFromClaims(User);
        var result = await quizService.Get(id, studentId, default);

        var quiz = result.EnsureValue(() => ApiException.NotFound("الاختبار غير موجود."));
        return SpecificQuizResponse.Transfrom(quiz);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Add([FromBody] QuizRequest quizRequest)
    {
        var entityIds = quizRequest.EntityIds ?? [];

        var createQuizDto = new CreateQuizDto(
            quizRequest.TeacherId,
            quizRequest.TimeExpiration,
            entityIds,
            quizRequest.Questions.Select(x =>
                new CreateQuestionDto(
                    x.Id,
                    x.Title,
                    x.Hint,
                    x.Description,
                    x.LessonIds,
                    x.Answers.Select(s => new Service.DTOs.Answers.Requests.CreateAnswerDto(s.Title, s.IsCorrect)).ToList(),
                    x.Order))
            .ToList());

        var quizId = await quizService.AddAsync(createQuizDto);

        return Ok(quizId);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> Update(Guid id, [FromBody] QuizRequest quizRequest)
    {
        var entityIds = quizRequest.EntityIds ?? [];

        var updateQuizDto = new UpdateQuizDto(
            id,
            quizRequest.TeacherId,
            quizRequest.TimeExpiration,
            entityIds,
            quizRequest.Questions.Select(x =>
                new CreateQuestionDto(
                    x.Id,
                    x.Title,
                    x.Hint,
                    x.Description,
                    x.LessonIds,
                    x.Answers.Select(s => new Service.DTOs.Answers.Requests.CreateAnswerDto(s.Title, s.IsCorrect)).ToList(),
                    x.Order))
            .ToList());

        var quizId = await quizService.UpdateAsync(updateQuizDto);

        return Ok(quizId);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await quizService.DeleteAsync(new DeleteQuizDto(id));
        return Ok();
    }

    [HttpPost("{quizId}/results")]
    public async Task<ActionResult<QuizSubmissionResponse>> SubmitResult(Guid quizId, [FromBody] SubmitQuizResultRequest request)
    {
        var studentId = request.StudentId ?? GetStudentIdFromClaims(User);
        if (studentId is null)
        {
            throw ApiException.Unauthorized("يجب تسجيل الدخول أو إرسال معرّف الطالب.");
        }

        var dto = new SubmitQuizResultDto(
            quizId,
            studentId.Value,
            request.Questions.Select(q => new SubmittedQuestionResultDto(q.QuestionId, q.AnswerId, q.TimeSpentSeconds)).ToList());

        var result = await quizService.SubmitQuizResultAsync(dto, default);
        var submission = result.EnsureValue(() => ApiException.BadRequest("تعذر حفظ نتيجة الاختبار."));

        return Ok(QuizSubmissionResponse.FromResult(submission));
    }

    [HttpGet("{quizId}/results")]
    public async Task<ActionResult<StudentQuizAnswersResponse>> GetStudentQuizAnswers(Guid quizId)
    {
        var studentId = GetStudentIdFromClaims(User);
        if (studentId is null)
        {
            throw ApiException.Unauthorized("â?á?á? á?á?á?â?â? á?â?á?á?â?â? áśâ? á?á?á?á?â? â?á?á?â?â? á?â?áúá?â?á?.");
        }

        var result = await quizService.GetStudentQuizAnswersAsync(quizId, studentId.Value, default);
        var submission = result.EnsureValue(() => ApiException.NotFound("á?â?á?á?á?á?á?á? á?â?á? â?â?á?â?á?."));

        return Ok(StudentQuizAnswersResponse.FromResult(submission));
    }

    [HttpGet("teacher/{teacherId}")]
    public async Task<ActionResult<QuizzesByTeacherResponse>> GetQuizzesByTeacherId(Guid teacherId)
    {
        var studentId = GetStudentIdFromClaims(User);

        var teacherResult = await teacherService.GetByIdAsync(teacherId, default);
        var teacher = teacherResult.EnsureValue(() => ApiException.NotFound("المعلم غير موجود."));

        var result = await quizService.GetQuizzesByTeacherIdAsync(teacherId, studentId, default);
        var quizzes = result.EnsureValue(() => ApiException.Internal("تعذر جلب الاختبارات.")).ToList();

        var response = new QuizzesByTeacherResponse
        {
            TeacherId = teacherId,
            TeacherName = QuizResponseHelper.BuildTeacherName(teacher),
            NumberOfQuizzes = quizzes.Count
        };

        return Ok(response);
    }

    [HttpGet("subject/{subjectId}")]
    public async Task<ActionResult<QuizzesBySubjectResponse>> GetQuizzesBySubjectId(Guid subjectId)
    {
        var studentId = GetStudentIdFromClaims(User);

        var subjectResult = await subjectService.GetByIdAsync(subjectId, default);
        var subject = subjectResult.EnsureValue(() => ApiException.NotFound("المادة غير موجودة."));

        var quizzesResult = await quizService.GetQuizzesBySubjectIdAsync(subjectId, studentId, default);
        var quizzes = quizzesResult.EnsureValue(() => ApiException.Internal("تعذر جلب الاختبارات.")).ToList();

        var response = new QuizzesBySubjectResponse
        {
            SubjectName = subject.Name ?? string.Empty,
            NumberOfQuizzes = quizzes.Count,
            Quizzes = quizzes.Select(QuizWithTeacherResponse.Transform).ToList()
        };

        return Ok(response);
    }

    private static Guid? GetStudentIdFromClaims(ClaimsPrincipal? principal)
    {
        if (principal == null)
            return null;

        var idValue = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                     ?? principal.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? principal.FindFirstValue(ClaimTypes.Name);

        return Guid.TryParse(idValue, out var userId) ? userId : null;
    }
}
