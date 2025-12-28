using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class StudentQrCodeRepository(QuizzyDbContext context, IDistributedCache cache) : Repository<StudentQrCode>(context, cache), IStudentQrCodeRepository
{
}
