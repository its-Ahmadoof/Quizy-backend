namespace Quizzy.Backend.API.Extensions;
public static class CorsExtensions
{
    public static IServiceCollection AddCustomCors(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("Quizzy", policy =>
            {
                policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod()
                .WithExposedHeaders("X-Pagination-Total-Pages", "X-Pagination-Total-Count", "X-Pagination-Current-Page");
            });
        });

        return services;
    }
}
