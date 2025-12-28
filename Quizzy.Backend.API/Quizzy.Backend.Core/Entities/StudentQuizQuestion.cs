using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class StudentQuizQuestion : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public Guid QuizId { get; set; }
    public Quiz Quiz { get; set; } = null!;

    public Question Question { get; set; } = null!;
    public Guid QuestionId { get; set; }

    public Answer? Answer { get; set; }
    public Guid? AnswerId { get; set; }

    public int TimeSpentSeconds { get; set; }
}
