using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.PointsOfSale.Requests;
using Quizzy.Backend.API.DTOs.PointsOfSale.Responses;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.DTOs;
using Quizzy.Backend.Service.DTOs.PointsOfSale.Requests;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PointsOfSaleController(IPointOfSaleService pointOfSaleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<PointOfSaleResponse>>> GetAll([FromQuery] PaginationParameter paginationParameter)
    {
        var pointOfSales = await pointOfSaleService.GetAllAsync(paginationParameter);

        return pointOfSales.EnsureMapped(
            result => result.Map(PointOfSaleResponse.Transform),
            () => ApiException.Internal("تعذر جلب نقاط البيع."));
    }

    [HttpGet("Brief")]
    public async Task<ActionResult<IEnumerable<PointOfSaleResponse>>> GetAllBrief()
    {
        var pointOfSales = await pointOfSaleService.GetAllAsync();
        var values = pointOfSales.EnsureValue(() => ApiException.Internal("تعذر جلب نقاط البيع."));
        return Ok(values.Select(PointOfSaleResponse.Transform));
    }

    [HttpGet("{Id}")]
    public async Task<IActionResult> GetByIdAsync(Guid Id, CancellationToken ct = default)
    {
        var result = await pointOfSaleService.GetByIdAsync(Id, ct);
        var entity = result.EnsureValue(() => ApiException.NotFound("نقطة البيع غير موجودة."));

        return Ok(PointOfSaleResponse.Transform(entity));
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreatePointOfSale([FromBody] PointOfSaleRequest request)
    {
        var dto = new CreatePointOfSaleDto(request.Name, request.Location);
        var pointOfSaleId = await pointOfSaleService.AddAsync(dto);
        return Ok(pointOfSaleId);
    }

    [HttpPut("{Id}")]
    public async Task<ActionResult<Guid>> UpdatePointOfSale(Guid Id, [FromBody] PointOfSaleRequest request)
    {
        var dto = new UpdatePointOfSaleDto(Id, request.Name, request.Location);
        var pointOfSaleId = await pointOfSaleService.UpdateAsync(dto);
        return Ok(pointOfSaleId);
    }

    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeletePointOfSale(Guid Id)
    {
        var dto = new DeletePointOfSaleDto(Id);
        await pointOfSaleService.DeleteAsync(dto);
        return NoContent();
    }
}
