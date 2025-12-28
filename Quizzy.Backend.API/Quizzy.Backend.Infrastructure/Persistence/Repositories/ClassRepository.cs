using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class ClassRepository(QuizzyDbContext context, IDistributedCache cache) : Repository<Class>(context, cache), IClassRepository
{
    public async Task<Class?> GetClassWithIncludes(Guid id)
    {
        var dbClass = await context.Classes.Include(x => x.ClassSubjects)
            .ThenInclude(x => x.TeacherClassSubjects)
            .FirstOrDefaultAsync(x => x.Id == id);

        return dbClass;
    }
}
