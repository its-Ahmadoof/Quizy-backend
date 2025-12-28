namespace Quizzy.Backend.API.DTOs.Students.Requests;


public record StudentRequest(string? FirstName, string? LastName, string? Email, string? Password, string? PhoneNumber);

public record UpdateStudentRequest(string? FirstName, string? LastName, string? Email, string? PhoneNumber);

