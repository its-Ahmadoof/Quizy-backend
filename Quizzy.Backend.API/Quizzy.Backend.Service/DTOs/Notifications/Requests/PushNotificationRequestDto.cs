using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.DTOs.Notifications.Requests;

public class PushNotificationRequestDto
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Body { get; set; } = string.Empty;

    public Dictionary<string, string>? Data { get; set; }

    [Url]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Optional target user ids. When omitted or empty the notification is treated as broadcast.
    /// </summary>
    public ICollection<Guid>? UserIds { get; set; }
}
