using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class StudentQuizQuestionRepository(QuizzyDbContext context, IDistributedCache cache) : Repository<StudentQuizQuestion>(context, cache), IStudentQuizQuestionRepository
{
}
