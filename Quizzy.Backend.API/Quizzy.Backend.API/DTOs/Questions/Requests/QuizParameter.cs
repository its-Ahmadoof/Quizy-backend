namespace Quizzy.Backend.API.DTOs.Questions.Requests;

public class QuizParameter
{
    public Guid? SubjectId { get; set; }
    public Guid? TeacherId { get; set; }
    public bool? IsLesson { get; set; }
    public bool? IsSolved { get; set; }
    public bool? IsBought { get; set; }
}
