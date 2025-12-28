using Microsoft.Extensions.Configuration;

namespace Quizzy.Backend.Infrastructure.Configuration;
public static class DatabaseSettingHelper
{
    public static string GetValidConnectionString(this IConfiguration config, string envVarName = "CONNECTION_STRING") =>
       ConfigHelper.GetEnvOrConfig<string>(
           config,
           envVarName,
           $"{AppSettings.SectionName}:{nameof(AppSettings.DefaultConnection)}");


    public static string GetJwtSecret(this IConfiguration config, string envVarName = "JWT-Secret") =>
        ConfigHelper.GetEnvOrConfig<string>(
            config,
            envVarName,
           $"{AppSettings.SectionName}:{nameof(AppSettings.Secret)}" );

}