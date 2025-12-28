using Quizzy.Backend.Core.Entities;

namespace Quizzy.Backend.Core.Interfaces;

public interface IClassRepository : IRepository<Class>
{
    Task<Class?> GetClassWithIncludes(Guid id);
}
