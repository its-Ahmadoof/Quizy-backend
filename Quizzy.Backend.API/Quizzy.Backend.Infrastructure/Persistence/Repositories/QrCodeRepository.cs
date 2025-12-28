using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class QrCodeRepository(QuizzyDbContext context, IDistributedCache cache) : Repository<QrCode>(context, cache), IQrCodeRepository
{
}
