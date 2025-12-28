namespace Quizzy.Backend.Infrastructure.Configuration;

public class TelegramBotSettings
{
    public const string SectionName = "TelegramBot";
    
    public string BotToken { get; set; } = string.Empty;
    public string WebhookUrl { get; set; } = string.Empty;
    public string SecretToken { get; set; } = string.Empty; // Optional: for webhook security
    public bool UsePolling { get; set; } = false; // Set to true for local development
}

