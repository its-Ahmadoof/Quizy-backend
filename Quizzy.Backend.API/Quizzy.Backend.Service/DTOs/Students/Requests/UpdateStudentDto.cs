namespace Quizzy.Backend.Service.DTOs.Students.Requests;

public record UpdateStudentDto(Guid Id, string? FirstName, string? LastName, string? Email, string? PhoneNumber);

