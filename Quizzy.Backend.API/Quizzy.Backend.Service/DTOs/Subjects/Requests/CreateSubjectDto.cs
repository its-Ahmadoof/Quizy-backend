namespace Quizzy.Backend.Service.DTOs.Subjects.Requests;
public record CreateSubjectDto(string Name, IEnumerable<Guid> ClassIds);


