using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Classes.Requests;
using Quizzy.Backend.API.DTOs.Classes.Responses;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Classes.Requests;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClassesController(IClassService classService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<GeneralClassResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        var result = await classService.GetAllAsync(paginationParameter);
        return result.EnsureMapped(
            classes => classes.Map(GeneralClassResponse.Transform),
            () => ApiException.Internal("تعذر جلب قائمة الصفوف."));
    }

    [HttpGet("Brief")]
    public async Task<ActionResult<IEnumerable<BriefClassResponse>>> GetAll()
    {
        var result = await classService.GetAllAsync();
        var items = result.EnsureValue(() => ApiException.Internal("تعذر جلب قائمة الصفوف."));

        var response = items
            .Select(BriefClassResponse.Transform)
            .ToList();

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GeneralClassResponse>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var result = await classService.GetByIdAsync(id, ct);
        var classEntity = result.EnsureValue(() => ApiException.NotFound("الصف غير موجود."));
        return GeneralClassResponse.Transform(classEntity);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Add([FromBody] ClassRequest classRequest)
    {
        var createClassDto = new CreateClassDto(classRequest.Name);
        var classId = await classService.AddAsync(createClassDto);
        return Ok(classId);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Guid>> Update(Guid id, [FromBody] ClassRequest classRequest)
    {
        var updateClassDto = new UpdateClassDto(id, classRequest.Name);
        var classId = await classService.UpdateAsync(updateClassDto);
        return Ok(classId);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await classService.DeleteAsync(new DeleteClassDto(id));
        return Ok();
    }
}
