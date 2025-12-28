using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Enums;

namespace Quizzy.Backend.Core.Entities;

/// <summary>
/// Represents the conversation state for a Telegram user
/// </summary>
public class TelegramConversationState : BaseEntity
{
    public long TelegramUserId { get; set; }
    public string? Username { get; set; }
    public Guid? SelectedPointOfSaleId { get; set; }
    public Guid? SelectedSubjectId { get; set; }
    public BotStep CurrentStep { get; set; } = BotStep.None;
    public int? PendingQrCount { get; set; }
}





