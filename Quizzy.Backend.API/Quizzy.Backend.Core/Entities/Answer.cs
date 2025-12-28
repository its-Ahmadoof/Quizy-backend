using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class Answer : BaseEntity
{
    public string? Title { get; set; }
    public Guid QuistionId { get; set; }
    public Question Quistion { get; set; } = null!;
    public bool IsCorrect { get; set; }
}