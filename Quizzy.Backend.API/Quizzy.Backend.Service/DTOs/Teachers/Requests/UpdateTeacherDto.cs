namespace Quizzy.Backend.Service.DTOs.Teachers.Requests;

public record UpdateTeacherDto(Guid Id, string FirstName, string LastName, string? Phone, string? Desc, string? Url, List<TeacherClassSubjectDto> ClassSubjects);