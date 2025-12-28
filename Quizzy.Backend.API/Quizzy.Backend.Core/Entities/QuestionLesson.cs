using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class QuestionLesson : BaseEntity
{
    public Lesson Lesson { get; set; }
    public Guid LessonId { get; set; }
    public Question Question { get; set; }
    public Guid QuestionId { get; set; }
}