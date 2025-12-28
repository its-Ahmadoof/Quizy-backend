using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.Quizes.Response;

public class LinkedQuizResponse
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public string? Name { get; set; }
    public QuizBelong QuizBelong { get; set; }
    public static LinkedQuizResponse Transform(LinkedQuiz linkedQuiz)
    {
        return new LinkedQuizResponse()
        {
            EntityId = linkedQuiz.EntityId,
            Name = linkedQuiz.Name,
            Id = linkedQuiz.Id,
            QuizBelong = linkedQuiz.QuizBelong,
        };
    }
}