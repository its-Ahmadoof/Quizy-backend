using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.AuthServices.Dtos;

public class VerifyOtpDto
{
    [Required]
    [Phone]
    [MaxLength(20)]
    public required string PhoneNumber { get; set; }

    [Required]
    [StringLength(6, MinimumLength = 4, ErrorMessage = "OTP code must be between 4 and 6 digits.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "OTP must contain digits only.")]
    public required string OtpCode { get; set; }

    [StringLength(5, MinimumLength = 1, ErrorMessage = "Country calling code must be between 1 and 5 characters.")]
    [RegularExpression(@"^\+?\d{1,4}$", ErrorMessage = "Country calling code must contain 1 to 4 digits and may start with '+' only.")]
    public string? CountryCallingCode { get; set; }
}
