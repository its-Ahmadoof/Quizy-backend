using Quizzy.Backend.Service.DTOs.Statistics.Responses;

namespace Quizzy.Backend.API.DTOs.Statistics.Responses;

public class StatisticsResponse
{
    public int StudentsCount { get; set; }
    public int TeachersCount { get; set; }
    public int QuizzesCount { get; set; }
    public int PointsOfSaleCount { get; set; }
    public List<TopStudentResponse> TopStudents { get; set; } = [];

    public static StatisticsResponse FromDto(StatisticsSummaryDto dto)
    {
        return new StatisticsResponse
        {
            StudentsCount = dto.StudentsCount,
            TeachersCount = dto.TeachersCount,
            QuizzesCount = dto.QuizzesCount,
            PointsOfSaleCount = dto.PointsOfSaleCount,
            TopStudents = dto.TopStudents?
                .Select(TopStudentResponse.FromDto)
                .ToList() ?? new List<TopStudentResponse>()
        };
    }
}

public class TopStudentResponse
{
    public Guid StudentId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public int TotalAnswers { get; set; }
    public int CorrectAnswers { get; set; }
    public double CorrectPercentage { get; set; }

    public static TopStudentResponse FromDto(StudentPerformanceDto dto)
    {
        var fullName = string.Join(" ", new[] { dto.FirstName, dto.LastName }
            .Where(part => !string.IsNullOrWhiteSpace(part)));

        return new TopStudentResponse
        {
            StudentId = dto.StudentId,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            FullName = fullName,
            Email = dto.Email,
            TotalAnswers = dto.TotalAnswers,
            CorrectAnswers = dto.CorrectAnswers,
            CorrectPercentage = Math.Round(dto.CorrectPercentage, 2)
        };
    }
}
