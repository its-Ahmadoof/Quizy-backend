using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Core.Interfaces.Logging;
using Quizzy.Backend.Infrastructure.Configuration;
using Quizzy.Backend.Infrastructure.Logging;
using Quizzy.Backend.Infrastructure.Persistence;
using FluentValidation.AspNetCore;
using Quizzy.Backend.Infrastructure.Persistence.Repositories;

namespace Quizzy.Backend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<AppSettings>()
            .Bind(config.GetSection(AppSettings.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // DbContext
        services.AddAppDbContext(config);

        // UoW
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Health check
        services.AddHealthChecks()
            .AddDbContextCheck<QuizzyDbContext>();

        // replace AddStackExchangeRedisCache with:
        services.AddDistributedMemoryCache();

        services.AddSingleton<IFileLogger, FileLogger>();

        return services;
    }
}
