using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Units.Requests;
using Quizzy.Backend.API.DTOs.Units.Responses;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.Units;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UnitsController(IUnitService unitService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<UnitResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        var units = await unitService.GetAllAsync(paginationParameter);

        return units.EnsureMapped(
            result => result.Map(UnitResponse.Transform),
            () => ApiException.Internal("تعذر جلب الوحدات."));
    }

    [HttpGet("Brief")]
    public async Task<ActionResult<IEnumerable<UnitResponse>>> GetAllBrief()
    {
        var units = await unitService.GetAllAsync();
        var values = units.EnsureValue(() => ApiException.Internal("تعذر جلب الوحدات."));
        return Ok(values.Select(UnitResponse.Transform));
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetByIdAsync(Guid Id, CancellationToken ct = default)
    {
        var result = await unitService.GetByIdAsync(Id, ct);
        var unit = result.EnsureValue(() => ApiException.NotFound("الوحدة غير موجودة."));
        return Ok(UnitResponse.Transform(unit));
    }

    [HttpPost]
    public async Task<IActionResult> AddUnit([FromBody] UnitRequest unitRequest)
    {
        var unit = new CreateUnitDto(unitRequest.Name, unitRequest.Desc, unitRequest.SubjectId);
        var unitId = await unitService.AddAsync(unit);
        return Ok(unitId);
    }

    [HttpPut("{Id}")]
    public async Task<IActionResult> UpdateUnit(Guid Id, [FromBody] UnitRequest unitRequest)
    {
        var updateUnit = new UpdateUnitDto(Id, unitRequest.Name, unitRequest.Desc, unitRequest.SubjectId);
        var unitId = await unitService.UpdateAsync(updateUnit);
        return Ok(unitId);
    }

    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteUnit(Guid Id)
    {
        var deleteUnit = new DeleteUnitDto(Id);
        await unitService.DeleteAsync(deleteUnit);
        return Ok();
    }
}
