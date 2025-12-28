using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Quizzy.Backend.API;
using Microsoft.AspNetCore.Localization;
using Quizzy.Backend.API.Extensions;
using Quizzy.Backend.API.Middlewares;
using Quizzy.Backend.Infrastructure;
using Quizzy.Backend.Infrastructure.Configuration;
using Quizzy.Backend.Service;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using Telegram.Bot;
using Quizzy.Backend.API.Logging;
using Serilog;
using Serilog.Exceptions.Core;
using Serilog.Exceptions;
using Serilog.Exceptions.EntityFrameworkCore.Destructurers;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithExceptionDetails()
    .WriteTo.Console()
    .WriteTo.File(
        Path.Combine(builder.Environment.ContentRootPath, "Storage", "Logs", "serilog-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        shared: true)
    .CreateLogger();

builder.Host.UseSerilog(); // make ASP.NET use Serilog

// Force console logging to be visible
builder.Logging.ClearProviders();
builder.Logging.AddSimpleConsole(options =>
{
    options.IncludeScopes = true;
    options.SingleLine = false;
    options.TimestampFormat = "HH:mm:ss ";
    options.ColorBehavior = Microsoft.Extensions.Logging.Console.LoggerColorBehavior.Enabled;
});
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);
builder.Services.AddSingleton<ILoggerProvider, FileLoggerProvider>();

var configuration = builder.Configuration;                           

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddLocalization();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { "ar", "en" };
    options.SetDefaultCulture("ar");
    options.AddSupportedCultures(supportedCultures);
    options.AddSupportedUICultures(supportedCultures);
});

// Enable response compression to reduce bandwidth
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = new[]
    {
        "application/json",
        "application/xml",
        "text/plain",
        "text/css",
        "text/javascript",
        "text/html",
        "application/javascript",
        "text/json",
        "application/x-javascript",
        "image/svg+xml"
    };
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

builder.Services.AddAPI(configuration);

// Configure JSON serialization to minimize output size
builder.Services.AddControllers()
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    options.JsonSerializerOptions.WriteIndented = false; // Minimize whitespace
    options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping; // More compact encoding
})
.AddFluentValidation(options =>
{
    options.RegisterValidatorsFromAssemblyContaining<Program>();
});

builder.Services.AddApiErrorHandling();

builder.Configuration.AddEnvironmentVariables();


builder.Services.AddInfrastructure(configuration);
builder.Services.AddService(configuration);

var app = builder.Build();

var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
var fileLoggerProvider = app.Services.GetServices<ILoggerProvider>().OfType<FileLoggerProvider>().FirstOrDefault();
if (fileLoggerProvider is not null)
{
    loggerFactory.AddProvider(fileLoggerProvider);
}

var logger = loggerFactory.CreateLogger<Program>();
var localizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value;

// Write a test message to ensure console is working
Console.WriteLine("========================================");
Console.WriteLine("Application Starting...");
Console.WriteLine("Console logging is enabled");
Console.WriteLine("========================================");
logger.LogInformation("Application logger initialized");
logger.LogInformation("========================================");
logger.LogInformation("Application Starting...");
logger.LogInformation("Console logging is enabled");
logger.LogInformation("========================================");
//app.UseSerilogRequestLogging(); // optional: log HTTP requests
// Enable response compression middleware (must be early in pipeline)
app.UseRequestLocalization(localizationOptions);
app.UseResponseCompression();

app.AddCustomStaticFiles(logger);

//app.ApplyDatabaseMigrations(logger);

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.EnableFilter();
    c.DisplayOperationId();

    //c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    c.ConfigObject = new ConfigObject { DocExpansion = DocExpansion.None};

});

app.UseHttpsRedirection();

app.UseCors("Quizzy");
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapControllers();

// Setup Telegram Bot Webhook
await SetupTelegramWebhookAsync(app, logger);

app.Run();

static async Task SetupTelegramWebhookAsync(WebApplication app, Microsoft.Extensions.Logging.ILogger logger)
{
    try
    {
        var telegramSettings = app.Configuration.GetSection(TelegramBotSettings.SectionName).Get<TelegramBotSettings>();
        
        if (telegramSettings == null)
        {
            logger.LogWarning("TelegramBot section not found in appsettings.json");
            return;
        }
        
        if (string.IsNullOrEmpty(telegramSettings.BotToken))
        {
            logger.LogWarning("Telegram bot token not configured. Bot will not be set up.");
            return;
        }

        var tokenPrefix = telegramSettings.BotToken.Substring(0, Math.Min(10, telegramSettings.BotToken.Length));
        Console.WriteLine($"[TELEGRAM] Configuring bot with token: {tokenPrefix}...");
        logger.LogInformation("Configuring Telegram bot with token: {TokenPrefix}...", tokenPrefix);

        var botClient = app.Services.GetRequiredService<ITelegramBotClient>();
        
        // Test bot connection
        try
        {
            Console.WriteLine("[TELEGRAM] Testing bot connection...");
            var botInfo = await botClient.GetMeAsync(cancellationToken: default);
            Console.WriteLine($"[TELEGRAM] ✅ Bot connected! Username: @{botInfo.Username}");
            logger.LogInformation("Bot connected successfully! Bot username: @{Username}", botInfo.Username);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[TELEGRAM] ❌ Failed to connect: {ex.Message}");
            logger.LogError(ex, "Failed to connect to Telegram bot. Please check your bot token.");
            return;
        }
        
        // If UsePolling is enabled, start polling instead of webhook (for local development)
        if (telegramSettings.UsePolling)
        {
            Console.WriteLine("[TELEGRAM] Polling mode enabled. Deleting any existing webhook...");
            logger.LogInformation("Polling mode enabled. Deleting any existing webhook...");
            
            // Delete any existing webhook first
            try
            {
                await botClient.DeleteWebhookAsync(cancellationToken: default);
                Console.WriteLine("[TELEGRAM] Existing webhook deleted (if any)");
                logger.LogInformation("Existing webhook deleted (if any)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TELEGRAM] Warning: Error deleting webhook: {ex.Message}");
                logger.LogWarning(ex, "Error deleting webhook (may not exist)");
            }
            
            // Start receiving updates via polling
            var cancellationTokenSource = new CancellationTokenSource();
            var appLifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
            var serviceScopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
            
            _ = Task.Run(async () =>
            {
                try
                {
                    var offset = 0;
                    Console.WriteLine("[TELEGRAM] 🚀 Starting polling...");
                    logger.LogInformation("🚀 Starting Telegram bot polling...");
                    
                    while (!cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        try
                        {
                            var updates = await botClient.GetUpdatesAsync(
                                offset: offset,
                                limit: 100,
                                timeout: 30,
                                cancellationToken: cancellationTokenSource.Token);
                            
                            if (updates.Length > 0)
                            {
                                Console.WriteLine($"[TELEGRAM] 📨 Received {updates.Length} update(s)");
                                logger.LogInformation("Received {Count} update(s) from Telegram", updates.Length);
                            }
                            
                            foreach (var update in updates)
                            {
                                Console.WriteLine($"[TELEGRAM] Processing update ID: {update.Id}, Type: {update.Type}");
                                logger.LogDebug("Processing update ID: {UpdateId}, Type: {UpdateType}", update.Id, update.Type);
                                
                                // Create a scope for each update to resolve scoped services
                                using var updateScope = serviceScopeFactory.CreateScope();
                                var scopedTelegramBotService = updateScope.ServiceProvider.GetRequiredService<Quizzy.Backend.Service.IServices.ITelegramBotService>();
                                await scopedTelegramBotService.HandleUpdateAsync(update, cancellationTokenSource.Token);
                                
                                offset = update.Id + 1;
                            }
                        }
                        catch (TaskCanceledException)
                        {
                            logger.LogInformation("Polling cancelled");
                            break;
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Error during polling");
                            await Task.Delay(1000, cancellationTokenSource.Token);
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Polling stopped with error");
                }
            }, cancellationTokenSource.Token);
            
            // Stop polling when application shuts down
            appLifetime.ApplicationStopping.Register(() =>
            {
                logger.LogInformation("Stopping Telegram bot polling...");
                cancellationTokenSource.Cancel();
            });
            
            Console.WriteLine("[TELEGRAM] ✅ Polling started successfully!");
            Console.WriteLine("[TELEGRAM] 📱 Bot is ready! Send /start to your bot in Telegram.");
            logger.LogInformation("✅ Telegram bot polling started successfully (local development mode)");
            logger.LogInformation("📱 Bot is ready! Send /start to your bot in Telegram.");
        }
        else if (!string.IsNullOrEmpty(telegramSettings.WebhookUrl))
        {
            // Use webhook (production mode)
            await botClient.SetWebhookAsync(
                url: telegramSettings.WebhookUrl,
                secretToken: string.IsNullOrEmpty(telegramSettings.SecretToken) ? null : telegramSettings.SecretToken,
                cancellationToken: default);
            
            logger.LogInformation("Telegram webhook set to: {WebhookUrl}", telegramSettings.WebhookUrl);
        }
        else
        {
            logger.LogWarning("Telegram webhook URL not configured and polling is disabled.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error setting up Telegram webhook");
    }
}
