using Quizzy.Backend.Service.DTOs.Quizes.Responses;

namespace Quizzy.Backend.API.DTOs.Quizes.Response;

public class QuizSubmissionResponse
{
    public Guid QuizId { get; set; }
    public Guid StudentId { get; set; }
    public int TotalQuestions { get; set; }
    public int SolvedQuestions { get; set; }
    public double SolvedPercentage { get; set; }
    public bool IsCompleted { get; set; }
    public int TimeSpentSeconds { get; set; }
    public string TimeSpentFormatted { get; set; } = "00:00:00";

    public static QuizSubmissionResponse FromResult(QuizSubmissionResult result)
    {
        return new QuizSubmissionResponse
        {
            QuizId = result.QuizId,
            StudentId = result.StudentId,
            TotalQuestions = result.TotalQuestions,
            SolvedQuestions = result.SolvedQuestions,
            SolvedPercentage = Math.Round(result.SolvedPercentage, 2),
            IsCompleted = result.IsCompleted,
            TimeSpentSeconds = result.TimeSpentSeconds,
            TimeSpentFormatted = QuizResponseHelper.FormatDuration(result.TimeSpentSeconds)
        };
    }
}
