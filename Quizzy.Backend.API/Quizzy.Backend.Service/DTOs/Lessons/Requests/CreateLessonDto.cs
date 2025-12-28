namespace Quizzy.Backend.Service.DTOs.Lessons.Request;

public record CreateLessonDto(string? Name,string? Desc, Guid UnitId);
                              