using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.DTOs.Notifications.Requests;

public class UnregisterDeviceRequestDto
{
    [Required]
    public Guid UserId { get; set; }

    [Required, MinLength(10), MaxLength(512)]
    public string DeviceToken { get; set; } = string.Empty;
}
