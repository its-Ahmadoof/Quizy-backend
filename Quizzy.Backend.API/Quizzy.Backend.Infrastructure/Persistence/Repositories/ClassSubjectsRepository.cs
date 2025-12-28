using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class ClassSubjectsRepository(QuizzyDbContext context, IDistributedCache cache) : Repository<ClassSubject>(context, cache), IClassSubjectRepository
{
}
