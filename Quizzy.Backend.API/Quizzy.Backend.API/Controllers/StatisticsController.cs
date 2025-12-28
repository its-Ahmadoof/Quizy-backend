using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.API.Common.Extensions;
using Quizzy.Backend.API.DTOs.Statistics.Responses;
using Quizzy.Backend.Service.IServices;

namespace Quizzy.Backend.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StatisticsController(IStatisticsService statisticsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StatisticsResponse>> GetAsync(CancellationToken ct = default)
    {
        var result = await statisticsService.GetSummaryAsync(ct);
        var summary = result.EnsureValue(() => ApiException.Internal("Failed to load statistics."));

        return StatisticsResponse.FromDto(summary);
    }
}
