namespace Quizzy.Backend.Core.Entities;

public class Student : User
{
    public List<StudentQrCode> StudentQrCodes { get; set; } = [];
    public List<StudentQuizQuestion> StudentQuizQuestions { get; set; } = [];
}

