namespace Quizzy.Backend.API.DTOs.Lesson.Requests;
public record LessonRequest(string? Name, string? Desc, Guid UnitId);
