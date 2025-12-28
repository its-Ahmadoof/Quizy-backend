using Quizzy.Backend.Service.DTOs.Answers.Requests;
using Quizzy.Backend.Service.DTOs.Questions.Requests;

namespace Quizzy.Backend.API.DTOs.Questions.Requests;


public record QuestionRequest(Guid? Id, string Title, string Hint, string? Description,
    int CorrectTitle, List<Guid> LessonIds, List<AnswerRequest> Answers, int Order);

public record CreateQuestionRequest(string Title, string Hint, string? Description,
    List<Guid> LessonIds, List<AnswerRequest> Answers)
{
    public CreateQuestionDto ToDto()
    {
        return new CreateQuestionDto(null, Title, Hint, Description, LessonIds,
            Answers.Select(a => new CreateAnswerDto(a.Title, a.IsCorrect)).ToList());
    }
    public CreateQuestionDto ToDto(Guid id)
    {
        return new CreateQuestionDto(id, Title, Hint, Description, LessonIds,
            Answers.Select(a => new CreateAnswerDto(a.Title, a.IsCorrect)).ToList());
    }
}
