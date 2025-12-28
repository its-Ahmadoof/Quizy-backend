using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.QrCodes.Requests;
using Quizzy.Backend.API.DTOs.QrCodes.Responses;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.QrCodes.Requests;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class QrCodesController(IQrCodeService qrCodeService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<QrCodeResponse>> CreateQrCode([FromBody] CreateQrCodeRequest request)
    {
        var dto = new CreateQrCodeDto(request.SubjectId, request.PointOfSaleId);
        var result = await qrCodeService.CreateQrCodeAsync(dto);

        var qrCode = result.EnsureValue(() => ApiException.BadRequest("تعذر إنشاء رمز الاستجابة."));
        return Ok(QrCodeResponse.Transform(qrCode));
    }

    [HttpPost("bulk")]
    public Task<ActionResult<IEnumerable<QrCodeResponse>>> BulkCreateQrCodes([FromBody] BulkCreateQrCodeRequest request)
        => HandleBulkCreateQrCodes(request);

    [HttpPost("dashboard/bulk")]
    public Task<ActionResult<IEnumerable<QrCodeResponse>>> DashboardBulkCreateQrCodes([FromBody] BulkCreateQrCodeRequest request)
        => HandleBulkCreateQrCodes(request);

    private async Task<ActionResult<IEnumerable<QrCodeResponse>>> HandleBulkCreateQrCodes(BulkCreateQrCodeRequest request)
    {
        var dto = new BulkCreateQrCodeDto(request.Count, request.SubjectId, request.PointOfSaleId);
        var result = await qrCodeService.BulkCreateQrCodesAsync(dto);

        var codes = result.EnsureValue(() => ApiException.BadRequest("تعذر إنشاء رموز الاستجابة."));
        return Ok(codes.Select(QrCodeResponse.Transform));
    }

    [HttpPost("assign-student")]
    public async Task<ActionResult> AssignQrCodeToStudent([FromBody] AssignQrCodeToStudentRequest request)
    {
        var dto = new AssignQrCodeToStudentDto(request.QrCodeId, request.StudentId);
        var result = await qrCodeService.AssignQrCodeToStudentAsync(dto);

        var assignment = result.EnsureValue(() => ApiException.NotFound("الطالب أو الرمز غير متوفر."));
        return Ok(new { message = "تم ربط الرمز بالطالب بنجاح", studentQrCodeId = assignment.Id });
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<QrCodeResponse>>> GetAll(
        [FromQuery] PaginationParameter paginationParameter,
        [FromQuery] Guid? pointOfSaleId = null,
        [FromQuery] Guid? subjectId = null)
    {
        var result = await qrCodeService.GetAllAsync(paginationParameter, pointOfSaleId, subjectId);
        return result.EnsureMapped(
            page => page.Map(QrCodeResponse.Transform),
            () => ApiException.Internal("تعذر جلب رموز الاستجابة."));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<QrCodeResponse>> GetById(Guid id, CancellationToken ct = default)
    {
        var result = await qrCodeService.GetByIdAsync(id, ct);
        var qrCode = result.EnsureValue(() => ApiException.NotFound("رمز الاستجابة غير موجود."));
        return Ok(QrCodeResponse.Transform(qrCode));
    }

    [HttpPost("crud")]
    public async Task<ActionResult<QrCodeResponse>> CreateQrCodeCrud([FromBody] CreateQrCodeCrudRequest request)
    {
        var dto = new CreateQrCodeCrudDto(request.SubjectId, request.PointOfSaleId, request.StudentIds);
        var result = await qrCodeService.CreateQrCodeCrudAsync(dto);

        var qrCode = result.EnsureValue(() => ApiException.BadRequest("تعذر إنشاء رمز الاستجابة."));
        return Ok(QrCodeResponse.Transform(qrCode));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<QrCodeResponse>> UpdateQrCode(Guid id, [FromBody] UpdateQrCodeRequest request)
    {
        if (id != request.Id)
        {
            throw ApiException.BadRequest("المعرّف في الرابط يجب أن يطابق المعرّف في الطلب.");
        }

        var dto = new UpdateQrCodeDto(request.Id, request.SubjectId, request.PointOfSaleId, request.StudentIds);
        var result = await qrCodeService.UpdateQrCodeCrudAsync(dto);

        var qrCode = result.EnsureValue(() => ApiException.NotFound("رمز الاستجابة غير موجود."));
        return Ok(QrCodeResponse.Transform(qrCode));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteQrCode(Guid id, CancellationToken ct = default)
    {
        var result = await qrCodeService.DeleteQrCodeCrudAsync(id, ct);
        result.EnsureValue(() => ApiException.NotFound("رمز الاستجابة غير موجود."));

        return Ok(new { message = "تم حذف الرمز بنجاح" });
    }

    [HttpPost("link-students")]
    public async Task<ActionResult> LinkQrCodeToStudents([FromBody] LinkQrCodeToStudentsRequest request)
    {
        var dto = new LinkQrCodeToStudentsDto(request.QrCodeId, request.StudentIds);
        var result = await qrCodeService.LinkQrCodeToStudentsAsync(dto);

        var assignments = result.EnsureValue(() => ApiException.BadRequest("تعذر ربط الرمز بالطلاب."));

        return Ok(new
        {
            message = "تم ربط الرمز بالطلاب بنجاح",
            studentQrCodeIds = assignments.Select(sqc => sqc.Id).ToList()
        });
    }
}
