using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class Class : BaseEntity
{
    public required string Name { get; set; }
    public ICollection<ClassSubject> ClassSubjects { get; set; } = [];

}