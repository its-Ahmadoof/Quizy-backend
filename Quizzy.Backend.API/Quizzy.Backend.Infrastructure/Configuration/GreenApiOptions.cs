using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Infrastructure.Configuration;

public class GreenApiOptions
{
    public const string SectionName = "GreenApi";

    [Required]
    [Url]
    public string BaseUrl { get; set; } = "https://api.green-api.com/";

    [Required]
    [MinLength(5)]
    public string InstanceId { get; set; } = "7107364906";

    [Required]
    [MinLength(10)]
    public string Token { get; set; } = "3100e8b9eaf048118c9785757e91d41ae9f6760a01da4e6cb5";

    /// <summary>
    /// Optional default country code (e.g. "1" for US) applied when the incoming phone number contains only national digits.
    /// </summary>
    public string? DefaultCountryCode { get; set; } = "963";
}
