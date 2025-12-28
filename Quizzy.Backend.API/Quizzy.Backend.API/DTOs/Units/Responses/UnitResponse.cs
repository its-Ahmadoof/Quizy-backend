using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.API.DTOs.Units.Responses;

public class UnitResponse
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public Guid SubjectId { get; set; }
    public Guid Id { get; set; }

    public static UnitResponse Transform(Unit unit)
    {
        return new UnitResponse
        {
            Name = unit.Name,
            Description = unit.Description,
            SubjectId = unit.SubjectId,
            Id = unit.Id
        };
    }
}

