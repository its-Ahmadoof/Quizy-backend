using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.DTOs.Notifications.Requests;

public class RegisterDeviceRequestDto
{
    [Required]
    public Guid UserId { get; set; }

    [Required, MinLength(10), MaxLength(512)]
    public string DeviceToken { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? DeviceType { get; set; }

    [MaxLength(150)]
    public string? DeviceName { get; set; }

    [MaxLength(50)]
    public string? Platform { get; set; }
}
