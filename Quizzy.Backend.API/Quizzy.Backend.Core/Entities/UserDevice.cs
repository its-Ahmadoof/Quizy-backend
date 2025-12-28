using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class UserDevice : BaseEntity
{
    public Guid UserId { get; set; }
    public User? User { get; set; }

    public string DeviceToken { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? DeviceName { get; set; }
    public string? Platform { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime? LastSyncedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public ICollection<NotificationTarget> NotificationTargets { get; set; } = new List<NotificationTarget>();
}
