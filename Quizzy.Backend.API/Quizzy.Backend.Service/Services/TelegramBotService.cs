using Microsoft.Extensions.Logging;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Enums;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Service.DTOs.QrCodes.Requests;
using Quizzy.Backend.Service.IServices;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Quizzy.Backend.Service.Services;

/// <summary>
/// Service for handling Telegram bot interactions and conversation flow
/// </summary>
public class TelegramBotService(
    ITelegramBotClient botClient,
    IPointOfSaleService pointOfSaleService,
    IQrCodeService qrCodeService,
    IQrCodeImageService qrCodeImageService,
    IQrCodePdfService qrCodePdfService,
    ISubjectService subjectService,
    IUnitOfWork uow,
    ILogger<TelegramBotService> logger) : ITelegramBotService
{
    private const int MaxQrCodeCount = 500;
    private const int MinQrCodeCount = 1;

    public async Task HandleUpdateAsync(Update update, CancellationToken ct = default)
    {
        try
        {
            Console.WriteLine($"[BOT] Handling update ID: {update.Id}, Type: {update.Type}");
            logger.LogInformation("Handling update ID: {UpdateId}, Type: {UpdateType}", update.Id, update.Type);
            
            // Handle different update types
            switch (update.Type)
            {
                case UpdateType.Message:
                    Console.WriteLine("[BOT] Processing message update");
                    logger.LogDebug("Processing message update");
                    await HandleMessageAsync(update.Message!, ct);
                    break;
                case UpdateType.CallbackQuery:
                    Console.WriteLine("[BOT] Processing callback query update");
                    logger.LogDebug("Processing callback query update");
                    await HandleCallbackQueryAsync(update.CallbackQuery!, ct);
                    break;
                default:
                    Console.WriteLine($"[BOT] Unhandled update type: {update.Type}");
                    logger.LogWarning("Unhandled update type: {UpdateType}", update.Type);
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[BOT] ❌ Error handling update: {ex.Message}");
            logger.LogError(ex, "Error handling Telegram update ID: {UpdateId}", update.Id);
            await SendErrorMessageAsync(update, ct);
        }
    }

    private async Task HandleMessageAsync(Message message, CancellationToken ct)
    {
        if (message.From == null)
        {
            logger.LogWarning("Message has no From field");
            return;
        }

        var userId = message.From.Id;
        var username = message.From.Username;
        
        Console.WriteLine($"[BOT] Message from user {userId} (@{username}): {message.Text}");
        logger.LogInformation("Processing message from user {UserId} (@{Username}): {Text}", userId, username, message.Text);

        // Get or create conversation state
        var state = await GetOrCreateConversationStateAsync(userId, username, ct);

        // Handle commands
        if (message.Type == MessageType.Text && message.Text != null)
        {
            if (message.Text.StartsWith("/start"))
            {
                Console.WriteLine($"[BOT] User {userId} sent /start command");
                logger.LogInformation("User {UserId} sent /start command", userId);
                await HandleStartCommandAsync(message, state, ct);
            }
            else if (message.Text.StartsWith("/cancel"))
            {
                await HandleCancelCommandAsync(message, state, ct);
            }
            else if (state.CurrentStep == BotStep.WaitingForQrCount)
            {
                await HandleQrCountInputAsync(message, state, ct);
            }
            else
            {
                await botClient.SendTextMessageAsync(
                    message.Chat.Id,
                    "Please use /start to begin or /cancel to cancel the current operation.",
                    cancellationToken: ct);
            }
        }
    }

    private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery, CancellationToken ct)
    {
        if (callbackQuery.From == null || callbackQuery.Message == null) return;

        var userId = callbackQuery.From.Id;
        var username = callbackQuery.From.Username;

        // Answer callback query to remove loading state
        await botClient.AnswerCallbackQueryAsync(callbackQuery.Id, cancellationToken: ct);

        var state = await GetOrCreateConversationStateAsync(userId, username, ct);

        if (callbackQuery.Data != null && callbackQuery.Data.StartsWith("pos_"))
        {
            await HandlePointOfSaleSelectionAsync(callbackQuery, state, ct);
        }
        else if (callbackQuery.Data != null && callbackQuery.Data.StartsWith("subj_"))
        {
            await HandleSubjectSelectionAsync(callbackQuery, state, ct);
        }
    }

    private async Task HandleStartCommandAsync(Message message, TelegramConversationState state, CancellationToken ct)
    {
        // Reset state
        state.CurrentStep = BotStep.SelectingPointOfSale;
        state.SelectedPointOfSaleId = null;
        state.SelectedSubjectId = null;
        state.PendingQrCount = null;
        await uow.TelegramConversationStateRepository.UpdateAsync(state);
        await uow.CompleteAsync(ct);

        // Get all points of sale
        var pointOfSalesResult = await pointOfSaleService.GetAllAsync(ct);
        
        if (!pointOfSalesResult.IsSuccess || !pointOfSalesResult.Value.Any())
        {
            await botClient.SendTextMessageAsync(
                message.Chat.Id,
                "No points of sale are available. Please contact the administrator.",
                cancellationToken: ct);
            return;
        }

        // Create inline keyboard with points of sale
        var keyboard = new InlineKeyboardMarkup(
            pointOfSalesResult.Value.Select(pos => new[]
            {
                InlineKeyboardButton.WithCallbackData(
                    $"{pos.Name} {(string.IsNullOrEmpty(pos.Location) ? "" : $"({pos.Location})")}",
                    $"pos_{pos.Id}")
            }));

        await botClient.SendTextMessageAsync(
            message.Chat.Id,
            "Please select a Point of Sale:",
            replyMarkup: keyboard,
            cancellationToken: ct);
    }

    private async Task HandlePointOfSaleSelectionAsync(CallbackQuery callbackQuery, TelegramConversationState state, CancellationToken ct)
    {
        if (callbackQuery.Data == null) return;

        var pointOfSaleId = Guid.Parse(callbackQuery.Data.Replace("pos_", ""));

        // Validate point of sale exists
        var posResult = await pointOfSaleService.GetByIdAsync(pointOfSaleId, ct);
        if (!posResult.IsSuccess)
        {
            await botClient.SendTextMessageAsync(
                callbackQuery.Message!.Chat.Id,
                "Selected point of sale not found. Please try again.",
                cancellationToken: ct);
            return;
        }

        // Update state
        state.SelectedPointOfSaleId = pointOfSaleId;
        state.SelectedSubjectId = null;
        state.CurrentStep = BotStep.SelectingSubject;
        await uow.TelegramConversationStateRepository.UpdateAsync(state);
        await uow.CompleteAsync(ct);

        // Ask to select subject
        var subjectsResult = await subjectService.GetAllAsync(ct);
        if (!subjectsResult.IsSuccess || !subjectsResult.Value.Any())
        {
            await botClient.SendTextMessageAsync(
                callbackQuery.Message!.Chat.Id,
                "No subjects are available. Please contact the administrator.",
                cancellationToken: ct);
            // reset
            state.CurrentStep = BotStep.None;
            await uow.TelegramConversationStateRepository.UpdateAsync(state);
            await uow.CompleteAsync(ct);
            return;
        }

        var subjectKeyboard = new InlineKeyboardMarkup(
            subjectsResult.Value.Select(subj => new[]
            {
                InlineKeyboardButton.WithCallbackData(
                    $"{subj.Name}",
                    $"subj_{subj.Id}")
            }));

        await botClient.SendTextMessageAsync(
            callbackQuery.Message!.Chat.Id,
            $"Selected POS: {posResult.Value.Name}\n\nPlease select a Subject:",
            replyMarkup: subjectKeyboard,
            cancellationToken: ct);
    }

    private async Task HandleSubjectSelectionAsync(CallbackQuery callbackQuery, TelegramConversationState state, CancellationToken ct)
    {
        if (callbackQuery.Data == null || state.SelectedPointOfSaleId == null)
        {
            await botClient.SendTextMessageAsync(
                callbackQuery.Message!.Chat.Id,
                "Please start again with /start.",
                cancellationToken: ct);
            return;
        }

        var subjectId = Guid.Parse(callbackQuery.Data.Replace("subj_", ""));

        // Validate subject exists
        var subjResult = await subjectService.GetByIdAsync(subjectId, ct);
        if (!subjResult.IsSuccess)
        {
            await botClient.SendTextMessageAsync(
                callbackQuery.Message!.Chat.Id,
                "Selected subject not found. Please try again.",
                cancellationToken: ct);
            return;
        }

        // Update state
        state.SelectedSubjectId = subjectId;
        state.CurrentStep = BotStep.WaitingForQrCount;
        await uow.TelegramConversationStateRepository.UpdateAsync(state);
        await uow.CompleteAsync(ct);

        await botClient.SendTextMessageAsync(
            callbackQuery.Message!.Chat.Id,
            $"Selected Subject: {subjResult.Value.Name}\n\nPlease enter the number of QR Codes to generate (1-{MaxQrCodeCount}):",
            cancellationToken: ct);
    }

    private async Task HandleQrCountInputAsync(Message message, TelegramConversationState state, CancellationToken ct)
    {
        if (message.Text == null || !int.TryParse(message.Text, out var count))
        {
            await botClient.SendTextMessageAsync(
                message.Chat.Id,
                $"Please enter a valid number between {MinQrCodeCount} and {MaxQrCodeCount}.",
                cancellationToken: ct);
            return;
        }

        if (count < MinQrCodeCount || count > MaxQrCodeCount)
        {
            await botClient.SendTextMessageAsync(
                message.Chat.Id,
                $"The number must be between {MinQrCodeCount} and {MaxQrCodeCount}.",
                cancellationToken: ct);
            return;
        }

        if (state.SelectedPointOfSaleId == null)
        {
            await botClient.SendTextMessageAsync(
                message.Chat.Id,
                "Point of sale not selected. Please use /start to begin again.",
                cancellationToken: ct);
            return;
        }
        if (state.SelectedSubjectId == null)
        {
            await botClient.SendTextMessageAsync(
                message.Chat.Id,
                "Subject not selected. Please use /start to begin again.",
                cancellationToken: ct);
            return;
        }

        // Update state
        state.PendingQrCount = count;
        state.CurrentStep = BotStep.Processing;
        await uow.TelegramConversationStateRepository.UpdateAsync(state);
        await uow.CompleteAsync(ct);

        // Send processing message
        var processingMessage = await botClient.SendTextMessageAsync(
            message.Chat.Id,
            $"Generating {count} QR code(s)... Please wait.",
            cancellationToken: ct);

        try
        {
            // Generate QR codes
            var bulkCreateDto = new BulkCreateQrCodeDto(count, state.SelectedSubjectId.Value, state.SelectedPointOfSaleId.Value);
            var qrCodesResult = await qrCodeService.BulkCreateQrCodesAsync(bulkCreateDto, ct);

            if (!qrCodesResult.IsSuccess)
            {
                await botClient.EditMessageTextAsync(
                    message.Chat.Id,
                    processingMessage.MessageId,
                    $"Error generating QR codes: {qrCodesResult.Error}",
                    cancellationToken: ct);
                return;
            }

            var qrCodes = qrCodesResult.Value.ToList();

            // Delete processing message
            await botClient.DeleteMessageAsync(message.Chat.Id, processingMessage.MessageId, ct);

            // Send success message
            await botClient.SendTextMessageAsync(
                message.Chat.Id,
                $"✅ Successfully generated {qrCodes.Count} QR code(s)!",
                cancellationToken: ct);

            // Send QR codes as images
            await SendQrCodesAsImagesAsync(message.Chat.Id, qrCodes, ct);

            // Send QR codes as PDF
            await SendQrCodesAsPdfAsync(message.Chat.Id, qrCodes, ct);

            // Reset state
            state.CurrentStep = BotStep.None;
            state.SelectedPointOfSaleId = null;
            state.SelectedSubjectId = null;
            state.PendingQrCount = null;
            await uow.TelegramConversationStateRepository.UpdateAsync(state);
            await uow.CompleteAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error generating QR codes");
            await botClient.EditMessageTextAsync(
                message.Chat.Id,
                processingMessage.MessageId,
                $"Error generating QR codes: {ex.Message}",
                cancellationToken: ct);
        }
    }

    private async Task SendQrCodesAsImagesAsync(long chatId, List<QrCode> qrCodes, CancellationToken ct)
    {
        await botClient.SendTextMessageAsync(
            chatId,
            "📷 Sending QR codes as images...",
            cancellationToken: ct);

        // Send images in batches (Telegram allows up to 10 media in a group)
        const int batchSize = 10;
        for (int i = 0; i < qrCodes.Count; i += batchSize)
        {
            var batch = qrCodes.Skip(i).Take(batchSize).ToList();
            var mediaGroup = new List<InputMediaPhoto>();

            foreach (var qrCode in batch)
            {
                var imageBytes = await qrCodeImageService.GenerateQrCodeImageAsync(qrCode.Code ?? string.Empty, 300);
                var inputFile = InputFile.FromStream(new MemoryStream(imageBytes), $"{qrCode.Code}.png");
                mediaGroup.Add(new InputMediaPhoto(inputFile) { Caption = qrCode.Code });
            }

            if (mediaGroup.Count == 1)
            {
                // Single image
                var imageBytes = await qrCodeImageService.GenerateQrCodeImageAsync(batch[0].Code ?? string.Empty, 300);
                await botClient.SendPhotoAsync(
                    chatId,
                    InputFile.FromStream(new MemoryStream(imageBytes), $"{batch[0].Code}.png"),
                    caption: batch[0].Code,
                    cancellationToken: ct);
            }
            else
            {
                // Multiple images as media group
                await botClient.SendMediaGroupAsync(chatId, mediaGroup, cancellationToken: ct);
            }

            // Small delay to avoid rate limiting
            await Task.Delay(500, ct);
        }
    }

    private async Task SendQrCodesAsPdfAsync(long chatId, List<QrCode> qrCodes, CancellationToken ct)
    {
        try
        {
            await botClient.SendTextMessageAsync(
                chatId,
                "📄 Generating PDF file...",
                cancellationToken: ct);

            var pdfBytes = await qrCodePdfService.GeneratePdfAsync(qrCodes);
            var pdfStream = new MemoryStream(pdfBytes);

            await botClient.SendDocumentAsync(
                chatId,
                InputFile.FromStream(pdfStream, "qr-codes.pdf"),
                caption: $"QR Codes ({qrCodes.Count} codes)",
                cancellationToken: ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error sending PDF");
            await botClient.SendTextMessageAsync(
                chatId,
                $"Error generating PDF: {ex.Message}",
                cancellationToken: ct);
        }
    }

    private async Task HandleCancelCommandAsync(Message message, TelegramConversationState state, CancellationToken ct)
    {
        state.CurrentStep = BotStep.None;
        state.SelectedPointOfSaleId = null;
        state.SelectedSubjectId = null;
        state.PendingQrCount = null;
        await uow.TelegramConversationStateRepository.UpdateAsync(state);
        await uow.CompleteAsync(ct);

        await botClient.SendTextMessageAsync(
            message.Chat.Id,
            "Operation cancelled. Use /start to begin again.",
            cancellationToken: ct);
    }

    private async Task<TelegramConversationState> GetOrCreateConversationStateAsync(long userId, string? username, CancellationToken ct)
    {
        var state = await uow.TelegramConversationStateRepository.GetByTelegramUserIdAsync(userId, ct);

        if (state == null)
        {
            state = new TelegramConversationState
            {
                Id = Guid.NewGuid(),
                TelegramUserId = userId,
                Username = username,
                CurrentStep = BotStep.None
            };
            await uow.TelegramConversationStateRepository.AddAsync(state);
            await uow.CompleteAsync(ct);
        }
        else if (state.Username != username)
        {
            state.Username = username;
            await uow.TelegramConversationStateRepository.UpdateAsync(state);
            await uow.CompleteAsync(ct);
        }

        return state;
    }

    private async Task SendErrorMessageAsync(Update update, CancellationToken ct)
    {
        try
        {
            long chatId = 0;
            if (update.Message != null)
                chatId = update.Message.Chat.Id;
            else if (update.CallbackQuery?.Message != null)
                chatId = update.CallbackQuery.Message.Chat.Id;

            if (chatId != 0)
            {
                await botClient.SendTextMessageAsync(
                    chatId,
                    "An error occurred while processing your request. Please try again or use /start to begin.",
                    cancellationToken: ct);
            }
        }
        catch
        {
            // Ignore errors when sending error message
        }
    }
}

