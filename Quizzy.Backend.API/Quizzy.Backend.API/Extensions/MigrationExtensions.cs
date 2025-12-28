using Microsoft.EntityFrameworkCore;
using Quizzy.Backend.Infrastructure.Persistence;

namespace Quizzy.Backend.API.Extensions;

public static class MigrationExtensions
{
    public static void ApplyDatabaseMigrations(this IApplicationBuilder app, ILogger logger)
    {
        try
        {
            using var scope = app.ApplicationServices.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<QuizzyDbContext>();

            logger.LogInformation("Applying database migrations...");
            context.Database.Migrate();
            logger.LogInformation("Migrations applied successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying migrations.");
        }
    }
}