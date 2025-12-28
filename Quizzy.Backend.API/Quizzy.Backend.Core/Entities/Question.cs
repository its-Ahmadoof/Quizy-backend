using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class Question : BaseEntity
{
    public string? Title { get; set; }
    public string? Hint { get; set; }
    public string? Description { get; set; }
    public List<Answer> Answers { get; set; } = [];
    public List<QuizQuestion> QuizQuestions { get; set; } = [];
    public List<QuestionLesson> QuestionLessons { get; set; } = [];
}
