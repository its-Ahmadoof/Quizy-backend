using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Specifications;
using System.Linq.Expressions;

namespace Quizzy.Backend.Core.Interfaces;
public interface IRepository<T> where T : BaseEntity
{
    T? GetByIdWithAllIncludes(Guid id);
    T? GetById(Guid id);
    T? GetById(Guid id, params Expression<Func<T, object>>[] includes);
    T? GetByItem(Expression<Func<T, bool>>? filter = null);
    IEnumerable<T> GetAll(
        Expression<Func<T, bool>>? filter = null,
        Expression<Func<T, object>>? orderBy = null,
        bool ascending = true,
        params Expression<Func<T, object>>[] includes);
    IEnumerable<T> GetByIds(IEnumerable<Guid> ids,
         params Expression<Func<T, object>>[] includes);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    void HardDelete(T entity);
    bool Exists(Guid id);
    int Count();

    Task<T?> GetByIdAsync(Guid id);
    Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] includes);
    Task<T?> GetByItemAsync(Expression<Func<T, bool>> filter);
    Task<T?> GetByItemAsync(Expression<Func<T, bool>> filter, params Expression<Func<T, object>>[] includes);
    Task<T?> GetByItemAsync(Expression<Func<T, bool>> filter, Expression<Func<T, object>>? orderBy = null, bool ascending = true);
    Task<T?> GetByIdWithAllIncludesAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync(
       Expression<Func<T, bool>>? filter = null,
       Expression<Func<T, object>>? orderBy = null,
       bool ascending = true,
       params Expression<Func<T, object>>[] includes);
    Task<IEnumerable<T>> GetByIdsAsync(IEnumerable<Guid> ids,
        params Expression<Func<T, object>>[] includes);

    Task<List<T>> ListAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<PagedResult<T>> PagedListAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<T?> GetBySpecAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
    Task DeleteRangeAsync(IEnumerable<T> entities);
    Task HardDeleteAsync(T entity);
    Task HardDeleteRangeAsync(IEnumerable<T> entities);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>>? filter = null);
    Task<bool> AnyAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes);
    Task<int> CountAsync();
    Task<IEnumerable<T>> GetBySpecAsync(ISpecification<T> spec);
    public Task<IEnumerable<TResult>> GetProjectedAsync<TResult>(ISpecification<T> spec);
}