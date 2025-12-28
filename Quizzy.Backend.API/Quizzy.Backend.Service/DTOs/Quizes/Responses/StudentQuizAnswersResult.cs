using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.Service.DTOs.Quizes.Responses;

public record StudentQuizAnswersResult(
    Quiz Quiz,
    Guid StudentId,
    IReadOnlyCollection<StudentQuestionAnswerResult> Answers);

public record StudentQuestionAnswerResult(
    Guid QuestionId,
    Guid AnswerId,
    int TimeSpentSeconds,
    bool IsCorrect);
