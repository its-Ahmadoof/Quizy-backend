
using Quizzy.Backend.Service.DTOs.Answers.Requests;

namespace Quizzy.Backend.Service.DTOs.Questions.Requests;

public record CreateQuestionDto(Guid? Id, string Title, string Hint, string? Description, List<Guid> LessonIds, List<CreateAnswerDto> Answers, int Order = 0);
