namespace Quizzy.Backend.Service.DTOs.Units;

public record CreateUnitDto(string Name, string Desc, Guid SubjectId);
