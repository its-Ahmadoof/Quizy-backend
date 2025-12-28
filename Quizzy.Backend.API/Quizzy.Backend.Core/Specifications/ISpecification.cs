using Quizzy.Backend.Core.Common;
using System.Linq.Expressions;

namespace Quizzy.Backend.Core.Specifications;
public interface ISpecification<T> where T : BaseEntity
{
    Expression<Func<T, bool>> Criteria { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
    List<(Expression<Func<T, object>> KeySelector, bool Descending)> Orderings { get; }
    bool IgnoreSoftDeleteFilter { get; } // New property
    public List<string> StringIncludes { get; }
    public LambdaExpression? Selector { get; }

    public int? Skip { get; }
    public int? Take { get; }

    public bool AsNoTracking { get; }
    public bool EnableCaching { get; }
    public bool UseSplitQuery { get; } 
}
