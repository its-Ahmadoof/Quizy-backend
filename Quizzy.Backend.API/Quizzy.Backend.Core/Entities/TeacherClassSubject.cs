using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class TeacherClassSubject : BaseEntity
{
    public Guid TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;
    public Guid ClassSubjectId { get; set; }
    public ClassSubject ClassSubject { get; set; } = null!;
}