using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Core.Specifications;
using Quizzy.Backend.Infrastructure.Specifications;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Quizzy.Backend.Infrastructure.Persistence.Repositories;

public class Repository<T>(DbContext context, IDistributedCache cache) : IRepository<T> where T : BaseEntity
{
    private readonly DbContext _context = context;
    private readonly IDistributedCache _cache = cache;
    private readonly Lazy<DbSet<T>> _lazyEntities = new(() => context.Set<T>());
    protected DbSet<T> Entities => _lazyEntities.Value;


    public T? GetByIdWithAllIncludes(Guid id)
    {
        var entityType = context.Model.FindEntityType(typeof(T));
        if (entityType == null) return null;

        IQueryable<T> query = Entities;

        // Dynamically include all navigation properties
        foreach (var navigation in entityType.GetNavigations())
        {
            query = query.Include(navigation.Name);
        }

        var keyProperty = entityType.FindPrimaryKey()?.Properties.FirstOrDefault();
        if (keyProperty == null) return null;

        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.Property(parameter, keyProperty.Name);
        var constant = Expression.Constant(id);
        var equality = Expression.Equal(property, constant);
        var lambda = Expression.Lambda<Func<T, bool>>(equality, parameter);

        return query.FirstOrDefault(lambda);
    }
    public T? GetById(Guid id)
        => Entities.FirstOrDefault(e => e.Id == id);
    public T? GetById(Guid id, params Expression<Func<T, object>>[] includes)
    {
        {
            var query = Entities.AsQueryable();

            // Apply includes if any
            if (includes != null && includes.Length > 0)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query?.FirstOrDefault(e => e.Id == id);
        }
    }
    public T? GetByItem(Expression<Func<T, bool>>? filter = null)
    {
        var query = Entities.AsQueryable();

        if (filter != null)
        {
            return query?.FirstOrDefault(filter);
        }
        else
        {
            return query?.FirstOrDefault();
        }
    }
    public IEnumerable<T> GetAll(
        Expression<Func<T, bool>>? filter = null,
        Expression<Func<T, object>>? orderBy = null,
        bool ascending = true,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = Entities.AsQueryable();

        // Apply includes
        if (includes != null && includes.Length > 0)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }

        // Apply filter
        if (filter != null)
        {
            query = query.Where(filter);
        }

        // Apply ordering
        if (orderBy != null)
        {
            query = ascending ?
                query.OrderBy(orderBy) :
                query.OrderByDescending(orderBy);
        }

        return query.ToList();
    }

    public IEnumerable<T> GetByIds(IEnumerable<Guid> ids, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = context.Set<T>();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return query.Where(entity => ids.Contains(entity.Id)).ToList();
    }
    public void Add(T entity)
        => Entities.Add(entity);
    public void Update(T entity)
        => Entities.Update(entity);

    public void Delete(T entity)
    {
        entity.DeletedAt = DateTime.UtcNow;
        Entities.Update(entity);
    }
    public void HardDelete(T entity)
    {
        Entities.Remove(entity);
    }


    public bool Exists(Guid id)
        => Entities.Any(e => e.Id == id && !e.DeletedAt.HasValue);
    public int Count()
        => Entities.Count();

    // Asynchronous implementations
    public async Task<T?> GetByIdAsync(Guid id)
        => await Entities.FirstOrDefaultAsync(e => e.Id == id);

    public async Task<T?> GetByIdWithAllIncludesAsync(Guid id)
    {
        var entityType = context.Model.FindEntityType(typeof(T));
        if (entityType == null) return null;

        IQueryable<T> query = Entities;

        // Dynamically include all navigation properties
        foreach (var navigation in entityType.GetNavigations())
        {
            query = query.Include(navigation.Name);
        }

        var keyProperty = entityType.FindPrimaryKey()?.Properties.FirstOrDefault();
        if (keyProperty == null) return null;

        var parameter = Expression.Parameter(typeof(T), "x");
        var property = Expression.Property(parameter, keyProperty.Name);
        var constant = Expression.Constant(id);
        var equality = Expression.Equal(property, constant);
        var lambda = Expression.Lambda<Func<T, bool>>(equality, parameter);

        return await query.FirstOrDefaultAsync(lambda);
    }
    public async Task<T?> GetByIdAsync(Guid id, params Expression<Func<T, object>>[] includes)
    {
        var query = Entities.AsQueryable();

        // Apply includes if any
        if (includes != null && includes.Length > 0)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }

        return await query.FirstOrDefaultAsync(e => e.Id == id);
    }
    public async Task<T?> GetByItemAsync(Expression<Func<T, bool>> filter)
    {
        var query = Entities.AsQueryable();

        return await query.FirstOrDefaultAsync(filter);
    }

    public async Task<T?> GetByItemAsync(Expression<Func<T, bool>> filter, params Expression<Func<T, object>>[] includes)
    {
        var query = Entities.AsQueryable();
        if (includes != null && includes.Length > 0)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }

        return await query.FirstOrDefaultAsync(filter);
    }
    public async Task<T?> GetByItemAsync(Expression<Func<T, bool>>? filter = null, Expression<Func<T, object>>? orderBy = null, bool ascending = true)
    {

        var query = Entities.AsQueryable();
        if (orderBy != null)
        {
            query = ascending ?
                query.OrderBy(orderBy) :
                query.OrderByDescending(orderBy);
        }


        return await query.FirstOrDefaultAsync(filter);
    }

    public async Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, object>>? orderBy = null,
            bool ascending = true,
            params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = Entities.AsQueryable();

        // Apply includes
        if (includes != null && includes.Length > 0)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }

        // Apply filter
        if (filter != null)
        {
            query = query.Where(filter);
        }

        // Apply ordering
        if (orderBy != null)
        {
            query = ascending ?
                query.OrderBy(orderBy) :
                query.OrderByDescending(orderBy);
        }

        return await query.ToListAsync();
    }

    public List<T> GetByNavigationFilter<TNavigation>(
        Expression<Func<T, IEnumerable<TNavigation>>> navigationProperty,
        Expression<Func<TNavigation, bool>> predicate,
        Expression<Func<T, bool>>? filter = null,
        params Expression<Func<T, object>>[] includes)
        where TNavigation : BaseEntity
    {
        IQueryable<T> query = Entities;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        // apply includes if requested
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // build: where entity.Navigation.Any(predicate)
        var anyLambda = Expression.Lambda<Func<T, bool>>(
            Expression.Call(
                typeof(Enumerable),
                nameof(Enumerable.Any),
                new[] { typeof(TNavigation) },
                navigationProperty.Body,
                predicate
            ),
            navigationProperty.Parameters
        );

        return query.Where(anyLambda).ToList();
    }
    public async Task<IEnumerable<T>> GetByIdsAsync(IEnumerable<Guid> ids, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = context.Set<T>();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.Where(entity => ids.Contains(entity.Id)).ToListAsync();
    }

    public async Task<bool> AnyAsync(Expression<Func<T, bool>>? filter = null)
    {
        var query = Entities.AsQueryable();

        bool exist;

        if (filter != null)
        {

            exist = await query.AnyAsync(filter);
        }
        else
        {
            exist = await query.AnyAsync();
        }

        return false;
    }
    public async Task<bool> AnyAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes)
    {
        var query = Entities.AsQueryable();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        var exist = await query.AnyAsync(filter);

        return exist;
    }

    public async Task AddAsync(T entity)
        => await Entities.AddAsync(entity);
    public async Task UpdateAsync(T entity)
    {
        Entities.Update(entity);
        await Task.CompletedTask; // Update is not async in EF Core
    }
    public async Task DeleteAsync(T entity)
    {
        // Soft delete async implementation
        entity.DeletedAt = DateTime.UtcNow;
        await UpdateAsync(entity);
    }

    public async Task DeleteRangeAsync(IEnumerable<T> entities)
    {
        foreach (var entity in entities)
        {
            entity.DeletedAt = DateTime.UtcNow;
            await UpdateAsync(entity);
        }
    }

    public async Task HardDeleteAsync(T entity)
    {
        Entities.Remove(entity);
        await Task.CompletedTask;
    }

    public async Task HardDeleteRangeAsync(IEnumerable<T> entities)
    {
        Entities.RemoveRange(entities);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
        => await Entities.AnyAsync(e => e.Id == id && !e.DeletedAt.HasValue, ct);

    public async Task<int> CountAsync()
        => await Entities.CountAsync();


    public async Task<bool> AnyAsync(ISpecification<T> spec) => await ApplySpecification(spec).AnyAsync();

    public virtual async Task RestoreAsync(Guid id)
    {
        var spec = new BaseSpecification<T>(e => e.Id == id);
        spec.BypassSoftDeleteFilter(); // Critical for restore!

        var entity = await ApplySpecification(spec).FirstOrDefaultAsync();
        if (entity == null)
            throw new KeyNotFoundException($"{typeof(T).Name} with ID {id} not found.");

        // entity.IsDeleted = false;
        entity.DeletedAt = null;
        Entities.Update(entity);
    }

    public async Task<IEnumerable<T>> GetBySpecAsync(ISpecification<T> spec)
    {
        var query = ApplySpecification(spec);
        return await query.ToListAsync();
    }

    public async Task<int> CountAsync(ISpecification<T>? spec = null)
    {
        var query = Entities.AsQueryable();

        // Apply specification filters if provided
        if (spec != null)
        {
            // Apply Criteria (WHERE clause)
            if (spec.Criteria != null)
                query = query.Where(spec.Criteria);

            // Apply Includes (JOINs) - Necessary if Criteria uses navigation properties
            query = spec.Includes
                .Aggregate(query, (current, include) => current.Include(include));
        }

        return await query.CountAsync();
    }

    public async Task<bool> ExistsAsync(ISpecification<T> spec)
    {
        var query = Entities.AsQueryable();

        // Apply Criteria (WHERE clause)
        if (spec.Criteria != null)
            query = query.Where(spec.Criteria);

        // Apply Includes (JOINs) - Only needed if Criteria uses navigation properties
        query = spec.Includes
            .Aggregate(query, (current, include) => current.Include(include));

        return await query.AnyAsync();
    }

    public async Task<IEnumerable<TResult>> GetProjectedAsync<TResult>(ISpecification<T> spec)
    {
        var query = ApplySpecification(spec);

        if (spec is BaseSpecification<T> baseSpec && baseSpec.Selector is Expression<Func<T, TResult>> selector)
        {
            return await query.Select(selector).ToListAsync();
        }

        throw new InvalidOperationException("Specification does not contain a valid selector.");
    }


    private IQueryable<T> ApplySpecification(ISpecification<T> spec)
    {
        return SpecificationEvaluator<T>.GetQuery(Entities, spec);
    }



    public async Task<List<T>> GetByNavigationFilterAsync<TNavigation>(
      Expression<Func<T, IEnumerable<TNavigation>>> navigationProperty,
      Expression<Func<TNavigation, bool>> predicate,
      params Expression<Func<T, object>>[] includes)
      where TNavigation : BaseEntity
    {
        IQueryable<T> query = Entities;

        // apply includes if requested
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // build: where entity.Navigation.Any(predicate)
        var anyLambda = Expression.Lambda<Func<T, bool>>(
            Expression.Call(
                typeof(Enumerable),
                nameof(Enumerable.Any),
                new[] { typeof(TNavigation) },
                navigationProperty.Body,
                predicate
            ),
            navigationProperty.Parameters
        );

        return await query.Where(anyLambda).ToListAsync();
    }
    public async Task<List<T>> GetByNavigationFilterAsync<TNavigation>(
     Expression<Func<T, IEnumerable<TNavigation>>> navigationProperty,
     Expression<Func<TNavigation, bool>> predicate,
     Expression<Func<T, bool>>? filter = null,
     params Expression<Func<T, object>>[] includes)
        where TNavigation : BaseEntity
    {
        IQueryable<T> query = Entities;

        if (filter != null)
        {
            query = query.Where(filter);
        }

        // apply includes if requested
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        // build: where entity.Navigation.Any(predicate)
        var anyLambda = Expression.Lambda<Func<T, bool>>(
            Expression.Call(
                typeof(Enumerable),
                nameof(Enumerable.Any),
                new[] { typeof(TNavigation) },
                navigationProperty.Body,
                predicate
            ),
            navigationProperty.Parameters
        );

        return await query.Where(anyLambda).ToListAsync();
    }

    //cache 
    public async Task<List<T>> ListAsync(ISpecification<T> spec, CancellationToken ct = default)
    {
        if (spec is BaseSpecification<T> baseSpec && baseSpec.EnableCaching && !string.IsNullOrEmpty(baseSpec.CacheKey))
        {
            var serializerOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = false
            };

            var cached = await _cache.GetStringAsync(baseSpec.CacheKey, ct);

            if (cached != null)
                return JsonSerializer.Deserialize<List<T>>(cached, serializerOptions)!;

            var query = SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
            var result = await query.ToListAsync(ct);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) // cache duration
            };

            await _cache.SetStringAsync(baseSpec.CacheKey, JsonSerializer.Serialize(result, serializerOptions), options, ct);
            return result;
        }
        else
        {
            var query = SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
            return await query.ToListAsync(ct);
        }
    }

    public async Task<PagedResult<T>> PagedListAsync(ISpecification<T> spec, CancellationToken ct = default)
    {
        if (spec is not BaseSpecification<T> baseSpec)
            throw new InvalidOperationException("Paging requires BaseSpecification<T>.");

        if (!baseSpec.Take.HasValue || !baseSpec.Skip.HasValue)
            throw new InvalidOperationException("Specification must include pagination (use .Paginate()).");

        var pageSize = baseSpec.Take.Value;
        var pageNumber = (baseSpec.Skip.Value / pageSize) + 1;

        // Default cache key
        string baseCacheKey = baseSpec.CacheKey ?? typeof(T).Name.ToLower();

        // Composite cache keys
        string pageCacheKey = $"{baseCacheKey}_page_{pageNumber}_size_{pageSize}";
        string countCacheKey = $"{baseCacheKey}_total_count";

        List<T>? items = null;
        int? totalCount = null;
        JsonSerializerOptions? serializerOptions = null;

        if (baseSpec.EnableCaching)
        {
            serializerOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = false
            };

            // Try fetch from cache
            var cachedItems = await _cache.GetStringAsync(pageCacheKey, ct);
            var cachedCount = await _cache.GetStringAsync(countCacheKey, ct);

            if (cachedItems != null)
                items = JsonSerializer.Deserialize<List<T>>(cachedItems, serializerOptions)!;

            if (cachedCount != null && int.TryParse(cachedCount, out var parsedCount))
                totalCount = parsedCount;

            if (items != null && totalCount.HasValue)
                return new PagedResult<T>(items, totalCount.Value, pageNumber, pageSize);
        }

        // No cache found ? query the database
        var baseQuery = _context.Set<T>().AsQueryable();

        var filteredQuery = SpecificationEvaluator<T>.GetQuery(baseQuery, spec);

        // Get total count (without pagination)
        totalCount ??= await _context.Set<T>()
            .Where(baseSpec.Criteria)
            .CountAsync(ct);

        // Execute paged query
        items ??= await filteredQuery.ToListAsync(ct);

        // Cache both list and count
        if (baseSpec.EnableCaching)
        {
            await _cache.SetStringAsync(
                pageCacheKey,
                JsonSerializer.Serialize(items, serializerOptions ?? new JsonSerializerOptions()),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                },
                ct
            );

            //await _cache.SetStringAsync(countCacheKey, totalCount?.ToString(), options, ct);
        }

        return new PagedResult<T>(items, totalCount.Value, pageNumber, pageSize);
    }

    public async Task<T?> GetBySpecAsync(ISpecification<T> spec, CancellationToken ct = default)
    {
        if (spec is BaseSpecification<T> baseSpec && baseSpec.EnableCaching && !string.IsNullOrEmpty(baseSpec.CacheKey))
        {
            // Use cache key from spec
            var cacheKey = baseSpec.CacheKey;

            // Try cache first
            var cached = await _cache.GetStringAsync(cacheKey, ct);
            if (cached != null)
                return JsonSerializer.Deserialize<T>(cached);

            // Query database
            var query = SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
            var entity = await query.FirstOrDefaultAsync(ct);

            if (entity is not null)
            {
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                };

                await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(entity), options, ct);
            }

            return entity;
        }
        else
        {
            var query = SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
            return await query.FirstOrDefaultAsync(ct);
        }
    }


}

