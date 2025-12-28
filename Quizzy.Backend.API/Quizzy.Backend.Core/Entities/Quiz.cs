using System.ComponentModel.DataAnnotations.Schema;
using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class Quiz : BaseEntity
{
    public Teacher Teacher { get; set; } = null!;
    public Guid TeacherId { get; set; }
    public List<LinkedQuiz> LinkedQuizes { get; set; } = [];
    public int TimeExpiration { get; set; }
    public List<QuizQuestion> QuizQuestions { get; set; } = [];
    public List<StudentQuizQuestion> StudentQuizQuestions { get; set; } = [];

    [NotMapped]
    public QuizStudentProgress StudentProgress { get; set; } = QuizStudentProgress.Empty();

    [NotMapped]
    public bool IsPurchased { get; set; }
}

public sealed class QuizStudentProgress
{
    public bool IsSolved { get; init; }
    public double SolvedPercentage { get; init; }
    public int TimeSpentSeconds { get; init; }

    public static QuizStudentProgress Empty() => new()
    {
        IsSolved = false,
        SolvedPercentage = 0,
        TimeSpentSeconds = 0
    };
}

