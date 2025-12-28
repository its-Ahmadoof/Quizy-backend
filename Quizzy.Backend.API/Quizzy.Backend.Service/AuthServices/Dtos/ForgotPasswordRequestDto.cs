using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Service.AuthServices.Dtos;

public class ForgotPasswordRequestDto
{
    [Required]
    [StringLength(20, MinimumLength = 6)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(5, MinimumLength = 1, ErrorMessage = "Country calling code must be between 1 and 5 characters.")]
    [RegularExpression(@"^\+?\d{1,4}$", ErrorMessage = "Country calling code must contain 1 to 4 digits and may start with '+' only.")]
    public string? CountryCallingCode { get; set; }
}
