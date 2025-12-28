using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.Students.Responses;

public class StudentResponse
{
    public Guid Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }

    public static StudentResponse Transform(Student student)
    {
        return new StudentResponse
        {
            FirstName = student.FirstName,
            LastName = student.LastName,
            Email = student.Email,
            PhoneNumber = student.PhoneNumber,
            Id = student.Id
        };
    }
}