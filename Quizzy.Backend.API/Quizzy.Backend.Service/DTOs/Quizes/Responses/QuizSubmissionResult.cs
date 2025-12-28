namespace Quizzy.Backend.Service.DTOs.Quizes.Responses;

public record QuizSubmissionResult(
    Guid QuizId,
    Guid StudentId,
    int TotalQuestions,
    int SolvedQuestions,
    double SolvedPercentage,
    bool IsCompleted,
    int TimeSpentSeconds);
