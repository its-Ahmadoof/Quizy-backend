using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class ClassSubject : BaseEntity
{
    public Guid ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    public List<TeacherClassSubject> TeacherClassSubjects { get; set; } = [];
}