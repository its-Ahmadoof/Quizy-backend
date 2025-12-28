using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Quizzy.Backend.Infrastructure.Configuration;
using Quizzy.Backend.Service.Auth_Service.Hasher;
using Quizzy.Backend.Service.Auth_Service.TokenGenerator;
using Quizzy.Backend.Service.AuthServices.GreenApi;
using Quizzy.Backend.Service.AuthServices.Otp;
using Quizzy.Backend.Service.AuthServices.Services;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Services;
using Quizzy.Backend.Service.Validation.BaseValidation;
using Microsoft.Extensions.Options;
using Quizzy.Backend.Service.Notifications;
using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Telegram.Bot;

namespace Quizzy.Backend.Service;

public static class DependencyInjection
{
    public static IServiceCollection AddService(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<ITeacherService, TeacherService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IStudentService,StudentService>();
        services.AddScoped<IUnitService,UnitService>();
        services.AddScoped<ILessonService,LessonService>();
        services.AddScoped<ISubjectService,SubjectService>();
        services.AddScoped<IClassService,ClassService>();
        services.AddScoped<IQuestionService, QuestionService>();
        services.AddOptions<GreenApiOptions>()
            .Bind(config.GetSection(GreenApiOptions.SectionName));

        services.AddHttpClient<IGreenApiWhatsAppClient, GreenApiWhatsAppClient>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<GreenApiOptions>>().Value;
                if (!string.IsNullOrWhiteSpace(options.BaseUrl))
                {
                    var baseUrl = options.BaseUrl.EndsWith("/") ? options.BaseUrl : $"{options.BaseUrl}/";
                    client.BaseAddress = new Uri(baseUrl);
                }
            });
        services.AddScoped<IRegistrationOtpStore, RegistrationOtpStore>();
        services.AddScoped<IPasswordResetOtpStore, PasswordResetOtpStore>();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IQuizService, QuizService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IQrCodeService, QrCodeService>();
        services.AddScoped<IPointOfSaleService, PointOfSaleService>();
        services.AddScoped<IQrCodeImageService, QrCodeImageService>();
        services.AddScoped<IQrCodePdfService, QrCodePdfService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        
        // Configure Telegram Bot
        services.AddOptions<TelegramBotSettings>()
            .Bind(config.GetSection(TelegramBotSettings.SectionName));
        
        // Always register Telegram Bot Client (even if token is empty, for error handling)
        services.AddHttpClient("telegram_bot_client")
            .AddTypedClient<ITelegramBotClient>((httpClient, sp) =>
            {
                var settings = sp.GetRequiredService<IOptions<TelegramBotSettings>>().Value;
                if (string.IsNullOrEmpty(settings.BotToken))
                {
                    throw new InvalidOperationException("Telegram Bot Token is not configured in appsettings.json");
                }
                TelegramBotClientOptions options = new(settings.BotToken);
                return new TelegramBotClient(options, httpClient);
            });
        
        services.AddScoped<ITelegramBotService, TelegramBotService>();
        // services.AddTransient<IValidator<Teacher>, TeacherValidator>();
        services.AddScoped<IValidationService, ValidationService>();

        services.AddAuthentication(config);

        services.AddOptions<FirebaseOptions>()
            .Bind(config.GetSection(FirebaseOptions.SectionName));

        services.AddSingleton<IFirebaseMessagingClient, FirebaseMessagingClient>();

        return services;
    }
    public static IServiceCollection AddAuthentication(this IServiceCollection services, IConfiguration config)
    {
        var secret = config.GetJwtSecret();
        services.AddAuthentication(option =>
        {
            option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(o =>
        {
            o.RequireHttpsMetadata = false;
            o.SaveToken = false;
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
            };
        });

        services.AddAuthorization();


        services.AddServiceLayer();

        return services;
    }

    public static IServiceCollection AddServiceLayer(this IServiceCollection services)
    {
        // Register all validators in this assembly
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        // Register validation service
        services.AddScoped<IValidationService, ValidationService>();

        // Register other services
        // services.AddScoped<QuizService>();

        return services;
    }
}
