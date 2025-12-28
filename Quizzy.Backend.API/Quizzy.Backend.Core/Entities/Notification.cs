using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class Notification : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;    
    public string? ImageUrl { get; set; }
    public string? DataJson { get; set; }
    public bool IsBroadcast { get; set; }
    public DateTime SentAt { get; set; }
    public Guid? SentBy { get; set; }

    public ICollection<NotificationTarget> Targets { get; set; } = new List<NotificationTarget>();
}
