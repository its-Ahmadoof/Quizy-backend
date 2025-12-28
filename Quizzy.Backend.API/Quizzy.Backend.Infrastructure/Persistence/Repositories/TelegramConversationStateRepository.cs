using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class TelegramConversationStateRepository(QuizzyDbContext context, IDistributedCache cache) 
    : Repository<TelegramConversationState>(context, cache), ITelegramConversationStateRepository
{
    public async Task<TelegramConversationState?> GetByTelegramUserIdAsync(long telegramUserId, CancellationToken ct = default)
    {
        return await GetByItemAsync(s => s.TelegramUserId == telegramUserId && s.DeletedAt == null);
    }
}





