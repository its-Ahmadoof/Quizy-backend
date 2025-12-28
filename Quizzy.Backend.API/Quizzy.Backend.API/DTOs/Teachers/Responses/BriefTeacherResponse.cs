using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.Teachers.Responses;
public class BriefTeacherResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public static BriefTeacherResponse Transform(Teacher teacher)
    {
        return new BriefTeacherResponse()
        {
            Id = teacher.Id,
            FirstName = teacher.FirstName,
            LastName= teacher.LastName
        };
    }
}