using Microsoft.EntityFrameworkCore;
using Quizzy.Backend.Core.Common;
using Quizzy.Backend.Core.Specifications;
using System.Linq.Expressions;

namespace Quizzy.Backend.Infrastructure.Specifications;
public static class SpecificationEvaluator<T> where T : BaseEntity
{

    public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> spec)
    {
        var query = spec.IgnoreSoftDeleteFilter
        ? inputQuery.IgnoreQueryFilters()
        : inputQuery.AsQueryable();

        if (spec.AsNoTracking)
        {
            query = query.AsNoTracking();
        }

        //
        if (spec.EnableCaching)
        {
            // add something
        }

        // Filter
        //
        if (spec.Criteria != null)
            query = query.Where(spec.Criteria);

        // Includes
        //
        query = spec.Includes
            .Aggregate(query, (current, include) => current.Include(include));

        // Apply string-based includes
        query = spec.StringIncludes
            .Aggregate(query, (current, include) => current.Include(include));

        // Apply string-based includes
       

        // Sorting
        if (spec.OrderBy != null)
            query = query.OrderBy(spec.OrderBy);
        else if (spec.OrderByDescending != null)
            query = query.OrderByDescending(spec.OrderByDescending);


        if (spec is BaseSpecification<T> baseSpec)
        {
            if (baseSpec.Skip.HasValue)
                query = query.Skip(baseSpec.Skip.Value);
            if (baseSpec.Take.HasValue)
                query = query.Take(baseSpec.Take.Value);

            if (baseSpec.Orderings.Count != 0)
            {
                IOrderedQueryable<T>? orderedQuery = null;

                foreach (var (keySelector, desc) in baseSpec.Orderings)
                {
                    if (orderedQuery == null)
                        orderedQuery = desc ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
                    else
                        orderedQuery = desc ? orderedQuery.ThenByDescending(keySelector) : orderedQuery.ThenBy(keySelector);
                }

                query = orderedQuery ?? query;
            }

            if (baseSpec.Selectors.Count != 0)
            {
                query = query.Select(baseSpec.Selectors.First() as Expression<Func<T, T>>) ?? query;
            }

            if (baseSpec.UseSplitQuery)
                query = query.AsSplitQuery();
        }
        return query;
    }
}