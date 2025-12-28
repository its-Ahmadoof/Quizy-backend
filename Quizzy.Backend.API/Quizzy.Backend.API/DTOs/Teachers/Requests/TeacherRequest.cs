namespace Quizzy.Backend.API.DTOs.Teachers.Requests;

public record TeacherRequest(string FirstName, string LastName, string PhoneNumber, string Description, string Url, List<TeacherClassSubjectRequest> ClassSubjects);
public record TeacherClassSubjectRequest(Guid SubjectId, Guid ClassId);