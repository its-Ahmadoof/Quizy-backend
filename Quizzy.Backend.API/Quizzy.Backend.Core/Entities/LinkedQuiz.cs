using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class LinkedQuiz : BaseEntity
{
    public Guid QuizId { get; set; }
    public Quiz Quiz { get; set; } = null!;
    public Guid EntityId { get; set; }
    public string? Name { get; set; }
    public QuizBelong QuizBelong { get; set; }
}
public enum QuizBelong
{
    Lesson,
    Unit,
    Subject
}