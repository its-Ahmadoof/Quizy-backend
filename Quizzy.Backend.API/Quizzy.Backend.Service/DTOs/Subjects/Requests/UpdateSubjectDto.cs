namespace Quizzy.Backend.Service.DTOs.Subjects.Requests;
public record UpdateSubjectDto(Guid Id,string Name, IEnumerable<Guid> ClassIds);
