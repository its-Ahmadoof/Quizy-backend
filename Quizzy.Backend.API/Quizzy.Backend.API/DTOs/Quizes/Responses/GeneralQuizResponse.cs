using System;
using System.Linq;
using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.Quizes.Response;

internal static class QuizResponseHelper
{
    internal static string BuildTeacherName(Teacher? teacher)
    {
        var first = teacher?.FirstName ?? string.Empty;
        var last = teacher?.LastName ?? string.Empty;
        return string.Join(" ", new[] { first, last }.Where(part => !string.IsNullOrWhiteSpace(part)));
    }

    internal static string FormatDuration(int totalSeconds)
    {
        if (totalSeconds <= 0)
        {
            return "00:00:00";
        }

        var span = TimeSpan.FromSeconds(totalSeconds);
        return span.ToString(span.TotalHours >= 1 ? "hh\\:mm\\:ss" : "mm\\:ss");
    }
}

public class GeneralQuizResponse
{
    public Guid Id { get; set; }
    public Guid TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public int TimeExpiration { get; set; }
    public bool IsSolved { get; set; }
    public double SolvedPercentage { get; set; }
    public int TimeSpentSeconds { get; set; }
    public int QuestionsCount { get; set; }
    public string TimeSpentFormatted { get; set; } = "00:00:00";
    public List<LinkedQuizResponse> LinkedQuiz { get; set; } = [];
    public bool IsPurchased { get; set; }

    public static GeneralQuizResponse Transfrom(Quiz quiz)
    {
        var progress = quiz.StudentProgress ?? QuizStudentProgress.Empty();

        return new GeneralQuizResponse
        {
            Id = quiz.Id,
            TeacherId = quiz.TeacherId,
            TeacherName = QuizResponseHelper.BuildTeacherName(quiz.Teacher),
            LinkedQuiz = quiz.LinkedQuizes?.Select(LinkedQuizResponse.Transform).ToList() ?? new List<LinkedQuizResponse>(),
            TimeExpiration = quiz.TimeExpiration,
            IsSolved = progress.IsSolved,
            SolvedPercentage = Math.Round(progress.SolvedPercentage, 2),
            TimeSpentSeconds = progress.TimeSpentSeconds,
            TimeSpentFormatted = QuizResponseHelper.FormatDuration(progress.TimeSpentSeconds),
            QuestionsCount = quiz.QuizQuestions?.Count ?? 0,
            IsPurchased = quiz.IsPurchased
        };
    }
}

public class SpecificQuizResponse
{
    public Guid Id { get; set; }
    public Guid TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public int TimeExpiration { get; set; }
    public bool IsSolved { get; set; }
    public double SolvedPercentage { get; set; }
    public int TimeSpentSeconds { get; set; }
    public string TimeSpentFormatted { get; set; } = "00:00:00";
    public List<LinkedQuizResponse> LinkedQuiz { get; set; } = [];
    public List<QuestionResponse> Questions { get; set; } = [];
    public bool IsPurchased { get; set; }

    public static SpecificQuizResponse Transfrom(Quiz quiz)
    {
        var progress = quiz.StudentProgress ?? QuizStudentProgress.Empty();

        return new SpecificQuizResponse
        {
            Id = quiz.Id,
            TeacherId = quiz.TeacherId,
            TeacherName = QuizResponseHelper.BuildTeacherName(quiz.Teacher),
            LinkedQuiz = quiz.LinkedQuizes?.Select(LinkedQuizResponse.Transform).ToList() ?? new List<LinkedQuizResponse>(),
            TimeExpiration = quiz.TimeExpiration,
            IsSolved = progress.IsSolved,
            SolvedPercentage = Math.Round(progress.SolvedPercentage, 2),
            TimeSpentSeconds = progress.TimeSpentSeconds,
            TimeSpentFormatted = QuizResponseHelper.FormatDuration(progress.TimeSpentSeconds),
            Questions = quiz.QuizQuestions?
                .OrderBy(qq => qq.Order)
                .Select(qq => QuestionResponse.Transform(qq.Question, qq.Order))
                .ToList() ?? new List<QuestionResponse>(),
            IsPurchased = quiz.IsPurchased
        };
    }
}

public class QuestionResponse
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string? Hint { get; set; }
    public string? Description { get; set; }
    public int CorrectTitle { get; set; }
    public int Order { get; set; }
    public List<AnswerResponse> Answers { get; set; } = [];
    public List<string> LessonNames { get; set; } = [];

    public static QuestionResponse Transform(Question question, int order = 0)
    {
        return new QuestionResponse
        {
            Answers = question.Answers?.Select(AnswerResponse.Transfrom).ToList() ?? new List<AnswerResponse>(),
            Description = question.Description ?? string.Empty,
            Hint = question.Hint ?? string.Empty,
            Title = question.Title ?? string.Empty,
            LessonNames = question.QuestionLessons?.Select(ll => ll.Lesson?.Name ?? string.Empty).ToList() ?? new List<string>(),
            Id = question.Id,
            Order = order
        };
    }
}

public class BriefQuestionResponse
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public List<string> LessonNames { get; set; } = [];
    public string? Description { get; set; }
    public int CorrectTitle { get; set; }

    public static BriefQuestionResponse Transform(Question question)
    {
        return new BriefQuestionResponse
        {
            Description = question.Description ?? string.Empty,
            Title = question.Title ?? string.Empty,
            LessonNames = question.QuestionLessons?.Select(ll => ll.Lesson?.Name ?? string.Empty).ToList() ?? new List<string>(),
        };
    }
}

public class AnswerResponse
{
    public Guid AnswerId { get; set; }
    public string? Title { get; set; }
    public bool IsCorrect { get; set; }

    public static AnswerResponse Transfrom(Answer answer)
    {
        return new AnswerResponse
        {
            AnswerId = answer.Id,
            Title = answer.Title ?? string.Empty,
            IsCorrect = answer.IsCorrect,
        };
    }
}

public class QuizzesByTeacherResponse
{
    public Guid TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public int NumberOfQuizzes { get; set; }
}

public class QuizzesBySubjectResponse
{
    public string? SubjectName { get; set; }
    public int NumberOfQuizzes { get; set; }
    public List<QuizWithTeacherResponse> Quizzes { get; set; } = [];
}

public class QuizWithTeacherResponse
{
    public Guid Id { get; set; }
    public Guid TeacherId { get; set; }
    public string? TeacherName { get; set; }
    public int TimeExpiration { get; set; }
    public List<LinkedQuizResponse> LinkedQuiz { get; set; } = [];

    public static QuizWithTeacherResponse Transform(Quiz quiz)
    {
        return new QuizWithTeacherResponse
        {
            Id = quiz.Id,
            TeacherId = quiz.TeacherId,
            TeacherName = QuizResponseHelper.BuildTeacherName(quiz.Teacher),
            TimeExpiration = quiz.TimeExpiration,
            LinkedQuiz = quiz.LinkedQuizes?.Select(LinkedQuizResponse.Transform).ToList() ?? new List<LinkedQuizResponse>()
        };
    }
}
