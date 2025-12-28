namespace Quizzy.Backend.Service.DTOs.Units;

public record UpdateUnitDto(Guid Id,string Name, string Desc, Guid SubjectId);
