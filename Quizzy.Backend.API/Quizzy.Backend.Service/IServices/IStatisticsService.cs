using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Service.DTOs.Statistics.Responses;

namespace Quizzy.Backend.Service.IServices;

public interface IStatisticsService
{
    Task<Result<StatisticsSummaryDto>> GetSummaryAsync(CancellationToken ct = default);
}
