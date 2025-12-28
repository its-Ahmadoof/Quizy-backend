namespace Quizzy.Backend.Service.DTOs.Notifications.Responses;

public class NotificationDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsBroadcast { get; set; }
    public DateTime SentAt { get; set; }
    public Guid? SentBy { get; set; }
    public Dictionary<string, string>? Data { get; set; }
    public IReadOnlyCollection<Guid> TargetUserIds { get; set; } = Array.Empty<Guid>();
}
