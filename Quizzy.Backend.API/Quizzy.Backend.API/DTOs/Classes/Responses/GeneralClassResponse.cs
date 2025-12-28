using Quizzy.Backend.API.DTOs.Subjects.Response;

namespace Quizzy.Backend.API.DTOs.Classes.Responses;

public class GeneralClassResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public List<GeneralSubjectResponse> Subjects { get; set; } = [];

    public static GeneralClassResponse Transform(Core.Entities.Class cls) => new()
    {
        Id = cls.Id,
        Name = cls.Name,
        Subjects = cls.ClassSubjects?.Select(cs => GeneralSubjectResponse.Transform(cs.Subject)).ToList() ?? []
    };
}
public class BriefClassResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public static BriefClassResponse Transform(Core.Entities.Class cls) => new()
    {
        Id = cls.Id,
        Name = cls.Name
    };
}