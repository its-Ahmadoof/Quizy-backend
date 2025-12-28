namespace Quizzy.Backend.Service.DTOs.Teachers.Requests;

public record CreateTeacherDto(string FirstName, string LastName, string? PhoneNumber, string? Description, string? Url, List<TeacherClassSubjectDto> ClassSubjects);

