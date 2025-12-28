using System;
using System.Collections.Generic;

namespace Quizzy.Backend.Service.DTOs.Statistics.Responses;

public record StudentPerformanceDto(
    Guid StudentId,
    string? FirstName,
    string? LastName,
    string? Email,
    int TotalAnswers,
    int CorrectAnswers,
    double CorrectPercentage);

public record StatisticsSummaryDto(
    int StudentsCount,
    int TeachersCount,
    int QuizzesCount,
    int PointsOfSaleCount,
    IReadOnlyList<StudentPerformanceDto> TopStudents);
