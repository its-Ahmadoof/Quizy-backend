namespace Quizzy.Backend.API.DTOs.Subjects.Requests;

public record SubjectRequest(string Name, IEnumerable<Guid> ClassIds);