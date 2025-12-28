using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quizzy.Backend.Infrastructure.Configuration;

namespace Quizzy.Backend.Service.Notifications;

public class FirebaseMessagingClient : IFirebaseMessagingClient
{
    private readonly FirebaseOptions _options;
    private readonly ILogger<FirebaseMessagingClient> _logger;
    private readonly SemaphoreSlim _initializationLock = new(1, 1);
    private FirebaseApp? _app;

    public FirebaseMessagingClient(
        IOptions<FirebaseOptions> options,
        ILogger<FirebaseMessagingClient> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<BatchResponse?> SendMulticastAsync(
        IEnumerable<string> deviceTokens,
        string title,
        string body,
        string? imageUrl,
        IDictionary<string, string>? data,
        CancellationToken ct = default)
    {
        if (!_options.Enabled)
        {
            _logger.LogWarning("Firebase messaging is disabled; skipping push notification.");
            return null;
        }

        var tokens = deviceTokens
            .Where(token => !string.IsNullOrWhiteSpace(token))
            .Select(token => token.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (tokens.Count == 0)
        {
            _logger.LogWarning("No device tokens provided; Firebase notification will not be sent.");
            return null;
        }

        var messaging = await GetMessagingAsync(ct);
        if (messaging is null)
        {
            _logger.LogError("Firebase messaging client is not available.");
            return null;
        }

        var message = new MulticastMessage
        {
            Tokens = tokens,
            Notification = new FirebaseAdmin.Messaging.Notification
            {
                Title = title,
                Body = body,
                ImageUrl = imageUrl
            },
            Data = data is null
                ? new Dictionary<string, string>()
                : new Dictionary<string, string>(data)
        };

        try
        {
            var response = await messaging.SendEachForMulticastAsync(message, ct);

            if (response.FailureCount > 0)
            {
                _logger.LogWarning(
                    "Firebase multicast sent with {SuccessCount} successes and {FailureCount} failures.",
                    response.SuccessCount,
                    response.FailureCount);
            }
            else
            {
                _logger.LogInformation("Firebase multicast message sent successfully to {Count} devices.", tokens.Count);
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Firebase multicast notification.");
            throw;
        }
    }

    private async Task<FirebaseMessaging?> GetMessagingAsync(CancellationToken ct)
    {
        if (FirebaseApp.DefaultInstance is not null && _app is null)
        {
            _app = FirebaseApp.DefaultInstance;
        }

        if (_app is not null)
        {
            return FirebaseMessaging.GetMessaging(_app);
        }

        await _initializationLock.WaitAsync(ct);
        try
        {
            if (_app is not null)
            {
                return FirebaseMessaging.GetMessaging(_app);
            }

            var credential = await ResolveCredentialAsync();

            var appOptions = new AppOptions
            {
                Credential = credential,
                ProjectId = string.IsNullOrWhiteSpace(_options.ProjectId)
                    ? null
                    : _options.ProjectId
            };

            var appName = $"quizzy-firebase-{Guid.NewGuid():N}";
            _app = FirebaseApp.Create(appOptions, appName);
        }
        finally
        {
            _initializationLock.Release();
        }

        return FirebaseMessaging.GetMessaging(_app);
    }

    private Task<GoogleCredential> ResolveCredentialAsync()
    {
        var privateKey = NormalizePrivateKey(_options.PrivateKey);

        if (string.IsNullOrWhiteSpace(privateKey))
        {
            throw new InvalidOperationException("Firebase private key is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_options.ClientEmail))
        {
            throw new InvalidOperationException("Firebase client email is not configured.");
        }

        var payload = new Dictionary<string, object?>
        {
            ["type"] = string.IsNullOrWhiteSpace(_options.Type) ? "service_account" : _options.Type,
            ["project_id"] = _options.ProjectId,
            ["private_key_id"] = _options.PrivateKeyId,
            ["private_key"] = privateKey,
            ["client_email"] = _options.ClientEmail,
            ["client_id"] = _options.ClientId,
            ["auth_uri"] = _options.AuthUri,
            ["token_uri"] = _options.TokenUri,
            ["auth_provider_x509_cert_url"] = _options.AuthProviderX509CertUrl,
            ["client_x509_cert_url"] = _options.ClientX509CertUrl,
            ["universe_domain"] = _options.UniverseDomain
        };

        var filteredPayload = payload
            .Where(pair => pair.Value is not null)
            .ToDictionary(pair => pair.Key, pair => pair.Value!);

        var json = JsonSerializer.Serialize(filteredPayload, new JsonSerializerOptions
        {
            WriteIndented = false
        });

        return Task.FromResult(GoogleCredential.FromJson(json));
    }

    private static string NormalizePrivateKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        var trimmed = key.Trim();
        return trimmed.Replace("\\n", "\n", StringComparison.Ordinal);
    }
}
