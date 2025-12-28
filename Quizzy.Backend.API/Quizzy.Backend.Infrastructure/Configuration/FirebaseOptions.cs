using System.ComponentModel.DataAnnotations;

namespace Quizzy.Backend.Infrastructure.Configuration;

public class FirebaseOptions
{
    public const string SectionName = "Firebase";

    [Required]
    public string ProjectId { get; set; } = string.Empty;

    [Required]
    public string PrivateKey { get; set; } = string.Empty;

    [Required]
    public string ClientEmail { get; set; } = string.Empty;

    public string? Type { get; set; } = "service_account";
    public string? PrivateKeyId { get; set; }
    public string? ClientId { get; set; }
    public string? AuthUri { get; set; } = "https://accounts.google.com/o/oauth2/auth";
    public string? TokenUri { get; set; } = "https://oauth2.googleapis.com/token";
    public string? AuthProviderX509CertUrl { get; set; } = "https://www.googleapis.com/oauth2/v1/certs";
    public string? ClientX509CertUrl { get; set; }
    public string? UniverseDomain { get; set; } = "googleapis.com";

    /// <summary>
    /// Toggle for enabling outbound push notifications.
    /// </summary>
    public bool Enabled { get; set; } = true;
}
