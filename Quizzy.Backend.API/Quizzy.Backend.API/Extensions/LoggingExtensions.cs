using Microsoft.Extensions.Logging.Console;

namespace Quizzy.Backend.API.Extensions;

public static class LoggingExtensions
{
    public static IServiceCollection AddCustomLogging(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddLogging(logging =>
        {
            logging.ClearProviders();
            logging.AddConfiguration(config.GetSection("Logging"));
            logging.AddSimpleConsole(options =>
            {
                options.SingleLine = true;
                options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
                options.IncludeScopes = true;
                options.ColorBehavior = LoggerColorBehavior.Enabled;
                options.UseUtcTimestamp = true;
            });
            logging.AddDebug();
        });


        return services;
    }
}