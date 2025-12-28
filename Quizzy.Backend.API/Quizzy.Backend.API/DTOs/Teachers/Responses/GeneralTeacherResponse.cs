using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.Teachers.Responses;

public class GeneralTeacherResponse
{
    public Guid Id { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Description { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int NumberOfQuizzes { get; set; }
    public static GeneralTeacherResponse Transfrom(Teacher teacher)
    {
        return new GeneralTeacherResponse()
        { 
            Description = teacher.Description,
            Id = teacher.Id,
            PhoneNumber = teacher.PhoneNumber,
            FirstName = teacher.FirstName,
            LastName = teacher.LastName
        };
    }
}
