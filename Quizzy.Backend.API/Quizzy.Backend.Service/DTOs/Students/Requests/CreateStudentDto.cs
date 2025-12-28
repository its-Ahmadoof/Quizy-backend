namespace Quizzy.Backend.Service.DTOs.Students.Requests;

public record CreateStudentDto(string? FirstName, string? LastName, string? Email, string? Password, string? PhoneNumber);

