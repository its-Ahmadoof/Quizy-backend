namespace Quizzy.Backend.Core.Common;

public record PagedResult<T>(List<T> Items, int TotalCount, int PageNumber, int PageSize)
{
    public PagedResult<TResult> Map<TResult>(Func<T, TResult> selector)
     => new(Items.Select(selector).ToList(), TotalCount, PageNumber, PageSize);
}
