namespace Quizzy.Backend.Service.DTOs.Notifications.Responses;

public class UserDeviceDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string DeviceToken { get; set; } = string.Empty;
    public string? DeviceType { get; set; }
    public string? DeviceName { get; set; }
    public string? Platform { get; set; }
    public bool IsActive { get; set; }
    public DateTime? LastSyncedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}
