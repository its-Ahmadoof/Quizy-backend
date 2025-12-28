using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class Lesson : BaseEntity
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public Guid UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
    public List<Question> Questions { get; set; } = [];
    public List<QuestionLesson> QuestionLessons { get; set; } = [];
}
