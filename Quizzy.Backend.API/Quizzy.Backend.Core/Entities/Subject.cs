using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class Subject : BaseEntity
{
    public string? Name { get; set; }
    public ICollection<ClassSubject> ClassSubjects { get; set; } = [];
}