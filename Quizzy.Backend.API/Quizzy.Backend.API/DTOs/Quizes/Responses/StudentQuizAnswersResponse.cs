using System.Collections.Generic;
using System.Linq;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.DTOs.Quizes.Responses;

namespace Quizzy.Backend.API.DTOs.Quizes.Response;

public class StudentQuizAnswersResponse
{
    public SpecificQuizResponse Quiz { get; set; } = new();
    public Guid StudentId { get; set; }
    public List<StudentQuestionAnswerResponse> Answers { get; set; } = [];

    public static StudentQuizAnswersResponse FromResult(StudentQuizAnswersResult result)
    {
        var quizResponse = SpecificQuizResponse.Transfrom(result.Quiz);

        var answerTitles = result.Quiz.QuizQuestions?
            .SelectMany(qq => qq.Question?.Answers ?? Enumerable.Empty<Answer>())
            .ToDictionary(a => a.Id, a => a.Title ?? string.Empty)
            ?? new Dictionary<Guid, string>();

        var answers = result.Answers
            .Select(a => new StudentQuestionAnswerResponse
            {
                QuestionId = a.QuestionId,
                AnswerId = a.AnswerId,
                AnswerTitle = answerTitles.TryGetValue(a.AnswerId, out var title) ? title : string.Empty,
                IsCorrect = a.IsCorrect,
                TimeSpentSeconds = a.TimeSpentSeconds
            })
            .ToList();

        return new StudentQuizAnswersResponse
        {
            Quiz = quizResponse,
            StudentId = result.StudentId,
            Answers = answers
        };
    }
}

public class StudentQuestionAnswerResponse
{
    public Guid QuestionId { get; set; }
    public Guid AnswerId { get; set; }
    public string AnswerTitle { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int TimeSpentSeconds { get; set; }
}
