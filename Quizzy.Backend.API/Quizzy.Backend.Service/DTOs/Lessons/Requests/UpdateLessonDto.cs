namespace Quizzy.Backend.Service.DTOs.Lessons.Request;

public record UpdateLessonDto(Guid Id,string? Name, string? Desc, Guid UnitId);
                              