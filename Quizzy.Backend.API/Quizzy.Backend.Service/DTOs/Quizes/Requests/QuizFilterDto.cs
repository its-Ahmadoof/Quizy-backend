namespace Quizzy.Backend.Service.DTOs.Quizes.Requests;

public record QuizFilterDto(Guid? SubjectId, Guid? TeacherId, bool? IsLesson, bool? IsSolved, bool? IsBought);
