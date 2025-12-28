using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Distributed;

namespace Quizzy.Backend.Service.AuthServices.Otp;

public class RegistrationOtpStore : IRegistrationOtpStore
{
    private const string CacheKeyPrefix = "auth:register:";
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly IDistributedCache _cache;
    private readonly TimeSpan _lifetime;

    public RegistrationOtpStore(IDistributedCache cache, TimeSpan? lifetime = null)
    {
        _cache = cache;
        _lifetime = lifetime ?? TimeSpan.FromMinutes(5);
    }

    public async Task StoreAsync(PendingRegistrationRecord record, CancellationToken ct = default)
    {
        record.ExpiresAt = DateTime.UtcNow.Add(_lifetime);
        record.AttemptCount = 0;
        await PersistAsync(record, ct);
    }

    public async Task<PendingRegistrationRecord?> GetAsync(string phoneNumber, CancellationToken ct = default)
    {
        var key = BuildKey(phoneNumber);
        var json = await _cache.GetStringAsync(key, ct);
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<PendingRegistrationRecord>(json, SerializerOptions);
        }
        catch (JsonException)
        {
            await _cache.RemoveAsync(key, ct);
            return null;
        }
    }

    public Task UpdateAsync(PendingRegistrationRecord record, CancellationToken ct = default)
        => PersistAsync(record, ct);

    public Task RemoveAsync(string phoneNumber, CancellationToken ct = default)
        => _cache.RemoveAsync(BuildKey(phoneNumber), ct);

    private async Task PersistAsync(PendingRegistrationRecord record, CancellationToken ct)
    {
        var expiration = record.ExpiresAt - DateTime.UtcNow;
        if (expiration <= TimeSpan.Zero)
        {
            expiration = TimeSpan.FromSeconds(30);
        }

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration
        };

        var json = JsonSerializer.Serialize(record, SerializerOptions);
        await _cache.SetStringAsync(BuildKey(record.PhoneNumber), json, options, ct);
    }

    public static string HashOtp(string otp)
    {
        ArgumentException.ThrowIfNullOrEmpty(otp);

        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(otp));
        return Convert.ToHexString(hash);
    }

    private static string BuildKey(string phoneNumber)
        => $"{CacheKeyPrefix}{phoneNumber}";
}
