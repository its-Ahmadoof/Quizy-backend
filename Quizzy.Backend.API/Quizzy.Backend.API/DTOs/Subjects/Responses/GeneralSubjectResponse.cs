using Quizzy.Backend.API.DTOs.Teachers.Responses;
using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.Subjects.Response;

public class GeneralSubjectResponse
{
    public Guid Id { get; set; }
    public string? Name { get; set; }

    public static GeneralSubjectResponse Transform(Core.Entities.Subject subject) =>
        new()
        {
            Id = subject.Id,
            Name = subject.Name
        };

}