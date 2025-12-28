using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Http;

namespace Quizzy.Backend.API.Extensions;
public static class StaticFilesExtensions
{
    public static void AddCustomStaticFiles(this IApplicationBuilder app, ILogger logger)
    {
        var storagePath = Path.Combine(app.ApplicationServices.GetRequiredService<IWebHostEnvironment>().ContentRootPath, "Storage");

        try
        {
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(storagePath),
                RequestPath = "/Storage",
                OnPrepareResponse = ctx =>
                {
                    // Add caching headers to reduce repeated requests
                    var headers = ctx.Context.Response.Headers;
                    headers.Append("Cache-Control", "public,max-age=31536000"); // 1 year cache
                    headers.Append("Expires", DateTime.UtcNow.AddYears(1).ToString("R"));
                }
            });
        }
        catch (Exception ex)
        {

            Directory.CreateDirectory(storagePath);

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(storagePath),
                RequestPath = "/Storage",
                OnPrepareResponse = ctx =>
                {
                    // Add caching headers to reduce repeated requests
                    var headers = ctx.Context.Response.Headers;
                    headers.Append("Cache-Control", "public,max-age=31536000"); // 1 year cache
                    headers.Append("Expires", DateTime.UtcNow.AddYears(1).ToString("R"));
                }
            });
        }
    }
}

