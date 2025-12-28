using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class QuestionRepository(QuizzyDbContext context, IDistributedCache cache) : Repository<Question>(context, cache), IQuestionRepository
{
}
