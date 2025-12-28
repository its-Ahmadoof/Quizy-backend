namespace Quizzy.Backend.API.DTOs.Quizes.Requests;

public class SubmitQuizResultRequest
{
    public Guid? StudentId { get; init; }
    public List<QuestionResultRequest> Questions { get; init; } = [];
}

public class QuestionResultRequest
{
    public Guid QuestionId { get; init; }
    public Guid AnswerId { get; init; }
    public int TimeSpentSeconds { get; init; }
}
