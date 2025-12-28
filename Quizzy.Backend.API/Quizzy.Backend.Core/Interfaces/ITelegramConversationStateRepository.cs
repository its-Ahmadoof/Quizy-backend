using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.Core.Interfaces;

public interface ITelegramConversationStateRepository : IRepository<TelegramConversationState>
{
    Task<TelegramConversationState?> GetByTelegramUserIdAsync(long telegramUserId, CancellationToken ct = default);
}





