using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Specifications;
using Quizzy.Backend.Infrastructure.Services.Expressions;
using System.Linq.Expressions;

namespace Quizzy.Backend.Infrastructure.Specifications;
public class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
{
    public Expression<Func<T, bool>> Criteria { get; private set; } = x => true;

    public List<Expression<Func<T, object>>> Includes { get; } = [];
    public Expression<Func<T, object>>? OrderBy { get; private set; }
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }

    public List<(Expression<Func<T, object>> KeySelector, bool Descending)> Orderings { get; private set; } = [];

    public bool IgnoreSoftDeleteFilter { get; protected set; }

    public List<string> StringIncludes { get; } = [];
    public LambdaExpression? Selector { get; private set; }
    public List<LambdaExpression> Selectors { get; private set; } = [];


    public int? Skip { get; private set; }
    public int? Take { get; private set; }

    public bool AsNoTracking { get; private set; } = false;
    public bool EnableCaching { get; private set; } = false;

    public bool UseSplitQuery { get; private set; } = false;
    public string? CacheKey { get; private set; }

    public BaseSpecification() { }
    public BaseSpecification(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }
    public BaseSpecification<T> AddAndFilter(Expression<Func<T, bool>> newFilter)
    {
        var parameter = Expression.Parameter(typeof(T));

        var leftVisitor = new ReplaceParameterVisitor(Criteria.Parameters[0], parameter);
        var rightVisitor = new ReplaceParameterVisitor(newFilter.Parameters[0], parameter);

        var left = leftVisitor.Visit(Criteria.Body);
        var right = rightVisitor.Visit(newFilter.Body);

        var combined = Expression.Lambda<Func<T, bool>>(
            Expression.AndAlso(left!, right!),
            parameter
        );

        Criteria = combined;
        return this;
    }
    public BaseSpecification<T> AddOrFilter(Expression<Func<T, bool>> newFilter)
    {
        var parameter = Expression.Parameter(typeof(T));

        var leftVisitor = new ReplaceParameterVisitor(Criteria.Parameters[0], parameter);
        var rightVisitor = new ReplaceParameterVisitor(newFilter.Parameters[0], parameter);

        var left = leftVisitor.Visit(Criteria.Body);
        var right = rightVisitor.Visit(newFilter.Body);

        var combined = Expression.Lambda<Func<T, bool>>(
            Expression.OrElse(left!, right!),
            parameter
        );

        Criteria = combined;
        return this;
    }
    public BaseSpecification<T> AddNotFilter(Expression<Func<T, bool>> newFilter)
    {
        var parameter = Expression.Parameter(typeof(T));
        var visitor = new ReplaceParameterVisitor(newFilter.Parameters[0], parameter);

        var notExpr = Expression.Not(visitor.Visit(newFilter.Body)!);
        var combined = Expression.Lambda<Func<T, bool>>(
            Expression.AndAlso(Criteria.Body, notExpr),
            parameter
        );

        Criteria = combined;
        return this;
    }
    public BaseSpecification<T> ApplyNoTracking()
    {
        AsNoTracking = true;
        return this;
    }
    public BaseSpecification<T> UseCache(string cacheKey)
    {
        EnableCaching = true;
        CacheKey = cacheKey;
        return this;
    }
    public BaseSpecification<T> ApplySplitQuery()
    {
        UseSplitQuery = true;
        return this;
    }
    public BaseSpecification<T> Where(Expression<Func<T, bool>> predicate)
    {
        AddFilter(predicate);
        return this;
    }
    public BaseSpecification<T> Include(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
        return this;
    }
    public BaseSpecification<T> Include(string includeString)
    {
        StringIncludes.Add(includeString);
        return this;
    }
    public BaseSpecification<T> ThenInclude<TPreviousProperty>(
       Expression<Func<T, IEnumerable<TPreviousProperty>>> previousNavigation,
       Expression<Func<TPreviousProperty, object>> navigationPropertyPath)
    {
        // For ThenInclude, EF Core actually allows chaining if using Include strings as fallback:
        // Or you can just add string includes:
        var previous = GetPropertyName(previousNavigation);
        var next = GetPropertyName(navigationPropertyPath);
        StringIncludes.Add($"{previous}.{next}");
        return this;
    }

    public BaseSpecification<T> AddOrderBy(Expression<Func<T, object>> keySelector)
    {
        Orderings.Add((keySelector, false));
        return this;
    }
    public BaseSpecification<T> AddOrderByDescending(Expression<Func<T, object>> keySelector)
    {
        Orderings.Add((keySelector, true));
        return this;
    }
    public BaseSpecification<T> AddOrdering(Expression<Func<T, object>> keySelector, bool descending = false)
    {
        Orderings.Add((keySelector, descending));
        return this;
    }
    public BaseSpecification<T> Paginate(int page, int pageSize)
    {
        Skip = (page - 1) * pageSize;
        Take = pageSize;
        return this;
    }
    public BaseSpecification<T> BypassSoftDeleteFilter()
    {
        IgnoreSoftDeleteFilter = true;
        return this;
    }
    public BaseSpecification<T> Select<TResult>(Expression<Func<T, TResult>> selector) 
    {
        Selector = selector;
        return this;
    }
    public BaseSpecification<T> AddSelector<TResult>(Expression<Func<T, TResult>> selector)
    {
        Selectors.Add(selector);
        return this;
    }
    private void AddFilter(Expression<Func<T, bool>> newFilter)
    {
        var parameter = Expression.Parameter(typeof(T));

        var leftVisitor = new ReplaceParameterVisitor(Criteria.Parameters[0], parameter);
        var rightVisitor = new ReplaceParameterVisitor(newFilter.Parameters[0], parameter);

        var left = leftVisitor.Visit(Criteria.Body);
        var right = rightVisitor.Visit(newFilter.Body);

        Criteria = Expression.Lambda<Func<T, bool>>(
            Expression.AndAlso(left!, right!),
            parameter
        );
    }

    private string GetPropertyName<L>(Expression<Func<L, object>> exp)
    {
        if (exp.Body is MemberExpression member)
            return member.Member.Name;

        if (exp.Body is UnaryExpression unary && unary.Operand is MemberExpression member2)
            return member2.Member.Name;

        throw new InvalidOperationException("Invalid include expression");
    }

    private string GetPropertyName<L, TProp>(Expression<Func<L, IEnumerable<TProp>>> exp)
    {
        if (exp.Body is MemberExpression member)
            return member.Member.Name;

        throw new InvalidOperationException("Invalid include expression");
    }
}