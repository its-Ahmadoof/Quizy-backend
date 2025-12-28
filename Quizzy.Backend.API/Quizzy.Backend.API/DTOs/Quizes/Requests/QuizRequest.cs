using Quizzy.Backend.API.DTOs.Questions.Requests;

namespace Quizzy.Backend.API.DTOs.Quizes.Requests;

public record QuizRequest
{
    public Guid TeacherId { get; init; }
    public int TimeExpiration { get; init; }
    public List<Guid>? EntityIds { get; init; } = [];
    public List<QuestionRequest> Questions { get; init; } = [];
}
