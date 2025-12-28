using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quizzy.Backend.Infrastructure.Persistence;

namespace Quizzy.Backend.Infrastructure.Configuration;
public static class DatabaseConfiguration
{
    public static IServiceCollection AddAppDbContext(
       this IServiceCollection services,
       IConfiguration config)
    {
        var provider = config.GetValue<string>("DatabaseProvider") ?? "SqlServer";
        var connectionString = config.GetValidConnectionString();


        services.AddSingleton<ILoggerFactory>(LoggerFactory.Create(builder =>
        {
            builder.AddConsole()
                   .AddFilter((category, level) =>
                       category == DbLoggerCategory.Database.Command.Name &&
                       level == LogLevel.Information)
                   .AddSimpleConsole(options =>
                   {
                       options.SingleLine = true;
                       options.TimestampFormat = "HH:mm:ss ";
                   });
        }));

        services.AddDbContext<QuizzyDbContext>((sp, options) =>
        {
            var loggerFactory = sp.GetRequiredService<ILoggerFactory>();
            options.UseLoggerFactory(loggerFactory);

            switch (provider.ToLower())
            {
                case "postgres":
                    options.UseNpgsql(connectionString);
                    break;
                case "sqlite":
                    options.UseSqlite(connectionString);
                    break;
                default: // sqlserver
                    options.UseSqlServer(connectionString, sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(3);
                        sqlOptions.MigrationsAssembly(typeof(QuizzyDbContext).Assembly.FullName);
                    });
                    break;
            }
        });

        return services;
    }
}