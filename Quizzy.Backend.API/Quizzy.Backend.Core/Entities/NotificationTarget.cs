using Quizzy.Backend.Core.Common;

namespace Quizzy.Backend.Core.Entities;

public class NotificationTarget : BaseEntity
{
    public Guid NotificationId { get; set; }
    public Notification? Notification { get; set; }

    public Guid? UserId { get; set; }
    public User? User { get; set; }

    public Guid? UserDeviceId { get; set; }
    public UserDevice? UserDevice { get; set; }

    public DateTime? DeliveredAt { get; set; }
    public DateTime? ReadAt { get; set; }
}
