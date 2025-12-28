namespace Quizzy.Backend.Service.DTOs.Quizes.Requests;

public record SubmitQuizResultDto(Guid QuizId, Guid StudentId, IReadOnlyCollection<SubmittedQuestionResultDto> Questions);

public record SubmittedQuestionResultDto(Guid QuestionId, Guid AnswerId, int TimeSpentSeconds);
