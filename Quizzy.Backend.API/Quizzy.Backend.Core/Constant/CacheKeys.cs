namespace Quizzy.Backend.Core.Constant;

public static class CacheKeys<T>
{
    private static string Prefix => typeof(T).Name.ToLowerInvariant();

    public static string All => $"{Prefix}:all";
    public static string ById(Guid id) => $"{Prefix}:{id}";
    public static string ByForeignKey(Guid foreignKey, string relatedEntityName)
        => $"{Prefix}:{relatedEntityName.ToLowerInvariant()}:{foreignKey}";
}
