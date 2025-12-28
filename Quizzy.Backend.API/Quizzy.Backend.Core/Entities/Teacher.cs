namespace Quizzy.Backend.Core.Entities;

public class Teacher : User
{
    public string? Description { get; set; }
    public string? Url { get; set; }
    public List<TeacherClassSubject> TeacherSubjects { get; set; } = [];
}