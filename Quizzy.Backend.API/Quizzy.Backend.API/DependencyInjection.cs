using Quizzy.Backend.API.Extensions;
using Quizzy.Backend.Infrastructure.Configuration;

namespace Quizzy.Backend.API;
public static class DependencyInjection
{
    public static IServiceCollection AddAPI(this IServiceCollection services, IConfiguration config)
    {
        services.AddCustomLogging(config);
        services.AddCustomSwagger();
        services.AddCustomCors(config);
        //services.Configure<GreenApiOptions>(config.GetSection("GreenApi"));
        return services;
    }
}

