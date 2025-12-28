using Telegram.Bot.Types;

namespace Quizzy.Backend.Service.IServices;

/// <summary>
/// Service for handling Telegram bot interactions and conversation flow
/// </summary>
public interface ITelegramBotService
{
    /// <summary>
    /// Handles incoming Telegram update
    /// </summary>
    Task HandleUpdateAsync(Update update, CancellationToken ct = default);
}





