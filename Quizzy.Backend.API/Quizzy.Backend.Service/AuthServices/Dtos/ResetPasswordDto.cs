using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.AuthServices.Dtos;

public class ResetPasswordDto
{
    [Required]
    [StringLength(6, MinimumLength = 4)]
    public string OtpCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string NewPassword { get; set; } = string.Empty;
}
