using Microsoft.AspNetCore.Mvc;
using Quizzy.Backend.API.Common.Errors;
using Quizzy.Backend.Service.IServices;
using Telegram.Bot.Types;

namespace Quizzy.Backend.API.Controllers;

/// <summary>
/// Controller for receiving Telegram webhook updates
/// </summary>
[ApiController]
[Route("api/telegram")]
public class TelegramWebhookController(ITelegramBotService telegramBotService, ILogger<TelegramWebhookController> logger) : ControllerBase
{
    /// <summary>
    /// Receives Telegram webhook updates
    /// </summary>
    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook([FromBody] Update update, CancellationToken ct = default)
    {
        if (update == null)
        {
            logger.LogWarning("Received null update from Telegram");
            throw ApiException.BadRequest("البيانات المستلمة من تيليجرام غير صالحة.");
        }

        // Handle update asynchronously (fire and forget pattern)
        _ = Task.Run(async () =>
        {
            try
            {
                await telegramBotService.HandleUpdateAsync(update, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing Telegram update");
            }
        }, ct);

        // Return OK immediately to Telegram (webhook must respond within a few seconds)
        return Ok();
    }

    /// <summary>
    /// Health check endpoint for Telegram webhook
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "ok", service = "telegram-webhook" });
    }
}





