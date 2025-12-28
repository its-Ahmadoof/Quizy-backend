using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Infrastructure.Configuration;
public class AppSettings
{
    public const string SectionName = "AppSettings";

    [Required, MinLength(16)] // e.g. JWT secret should be long enough
    public string Secret { get; set; } = string.Empty;

    [Required]
    public string DefaultConnection { get; set; } = string.Empty;
}