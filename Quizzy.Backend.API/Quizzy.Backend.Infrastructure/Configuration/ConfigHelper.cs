using Microsoft.Extensions.Configuration;

namespace Quizzy.Backend.Infrastructure.Configuration;
public static class ConfigHelper
{
    public static T GetEnvOrConfig<T>(
        IConfiguration config,
        string envVarName,
        string configPath,
        T? defaultValue = default)
    {
        var envValue = Environment.GetEnvironmentVariable(envVarName);

        if (!string.IsNullOrWhiteSpace(envValue))
        {
            return (T)Convert.ChangeType(envValue.Trim(), typeof(T));
        }

        var value = config.GetValue<T>(configPath);

        if (value is null || value.Equals(default(T)!))
        {
            if (defaultValue is not null)
                return defaultValue;

            throw new InvalidOperationException(
                $"Missing required configuration for '{envVarName}' or '{configPath}'.");
        }

        return value;
    }
}