using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class Unit : BaseEntity
{
    public string? Name { get; set; } 
    public string? Description { get; set; } 
    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    public List<Lesson> Lessons { get; set; } = [];
}
