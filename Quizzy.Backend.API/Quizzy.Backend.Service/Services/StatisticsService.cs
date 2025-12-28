using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Specifications;
using Quizzy.Backend.Service.DTOs.Statistics.Responses;
using Quizzy.Backend.Service.IServices;
using Microsoft.Data.SqlClient;

namespace Quizzy.Backend.Service.Services;

public class StatisticsService(IUnitOfWork uow) : IStatisticsService
{
    public async Task<Result<StatisticsSummaryDto>> GetSummaryAsync(CancellationToken ct = default)
    {
        try
        {
            // Run counts synchronously/sequentially to avoid parallel connection pressure on limited servers
            var studentsCount = uow.StudentRepository.Count();
            var teachersCount = uow.TeacherRepository.Count();
            var quizzesCount = uow.QuizRepository.Count();
            var pointOfSaleCount = uow.PointOfSaleRepository.Count();

            var topStudents = await GetTopStudentsAsync(ct);

            var summary = new StatisticsSummaryDto(
                studentsCount,
                teachersCount,
                quizzesCount,
                pointOfSaleCount,
                topStudents);

            return Result<StatisticsSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            return Result<StatisticsSummaryDto>.Failure(ex.Message);
        }
    }

    private async Task<IReadOnlyList<StudentPerformanceDto>> GetTopStudentsAsync(CancellationToken ct)
    {
        List<StudentAnswerSnapshot> answerSnapshots;

        try
        {
            var snapshotSpec = new BaseSpecification<StudentQuizQuestion>()
                .ApplyNoTracking()
                .Select(sqq => new StudentAnswerSnapshot(
                    sqq.StudentId,
                    sqq.Answer != null && sqq.Answer.IsCorrect));

            answerSnapshots = (await uow.StudentQuizQuestion
                .GetProjectedAsync<StudentAnswerSnapshot>(snapshotSpec))
                .ToList();
        }
        catch (SqlException ex) when (ex.Message.Contains("AnswerId", StringComparison.OrdinalIgnoreCase))
        {
            // Database is missing AnswerId column; degrade gracefully for current server
            return Array.Empty<StudentPerformanceDto>();
        }

        var aggregates = answerSnapshots
            .Where(s => s.StudentId != Guid.Empty)
            .GroupBy(s => s.StudentId)
            .Select(g =>
            {
                var totalAnswers = g.Count();
                var correctAnswers = g.Count(x => x.IsCorrect);
                var correctPercentage = totalAnswers == 0
                    ? 0
                    : Math.Round((double)correctAnswers / totalAnswers * 100, 2);

                return new StudentAggregate(g.Key, totalAnswers, correctAnswers, correctPercentage);
            })
            .OrderByDescending(x => x.CorrectPercentage)
            .ThenByDescending(x => x.TotalAnswers)
            .Take(10)
            .ToList();

        if (aggregates.Count == 0)
        {
            return Array.Empty<StudentPerformanceDto>();
        }

        var studentIds = aggregates.Select(a => a.StudentId).ToList();
        var students = await uow.StudentRepository.GetByIdsAsync(studentIds);
        var studentLookup = students.ToDictionary(s => s.Id, s => s);

        var topStudents = aggregates.Select(a =>
        {
            studentLookup.TryGetValue(a.StudentId, out var student);

            return new StudentPerformanceDto(
                a.StudentId,
                student?.FirstName,
                student?.LastName,
                student?.Email,
                a.TotalAnswers,
                a.CorrectAnswers,
                a.CorrectPercentage);
        }).ToList();

        return topStudents;
    }
}

internal readonly record struct StudentAnswerSnapshot(Guid StudentId, bool IsCorrect);
internal readonly record struct StudentAggregate(Guid StudentId, int TotalAnswers, int CorrectAnswers, double CorrectPercentage);
