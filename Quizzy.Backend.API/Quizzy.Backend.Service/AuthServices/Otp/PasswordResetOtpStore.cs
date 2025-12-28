using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Distributed;

namespace Quizzy.Backend.Service.AuthServices.Otp;

public class PasswordResetOtpStore : IPasswordResetOtpStore
{
    private const string CacheKeyPrefix = "auth:reset:";
    private const string PhoneKeyPrefix = $"{CacheKeyPrefix}phone:";
    private const string OtpKeyPrefix = $"{CacheKeyPrefix}otp:";
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly IDistributedCache _cache;
    private readonly TimeSpan _lifetime;

    public PasswordResetOtpStore(IDistributedCache cache, TimeSpan? lifetime = null)
    {
        _cache = cache;
        _lifetime = lifetime ?? TimeSpan.FromMinutes(5);
    }

    public async Task StoreAsync(PasswordResetRecord record, CancellationToken ct = default)
    {
        record.ExpiresAt = DateTime.UtcNow.Add(_lifetime);
        record.AttemptCount = 0;
        var otpHash = record.OtpHash;

        var existingOtpHash = await _cache.GetStringAsync(BuildPhoneKey(record.PhoneNumber), ct);
        if (!string.IsNullOrWhiteSpace(existingOtpHash))
        {
            await _cache.RemoveAsync(BuildOtpKey(existingOtpHash), ct);
        }

        await PersistAsync(record, BuildOtpKey(otpHash), ct);

        var options = BuildCacheOptions(record.ExpiresAt);
        await _cache.SetStringAsync(BuildPhoneKey(record.PhoneNumber), otpHash, options, ct);
    }

    public async Task<PasswordResetRecord?> GetAsync(string phoneNumber, CancellationToken ct = default)
    {
        var otpHash = await _cache.GetStringAsync(BuildPhoneKey(phoneNumber), ct);
        if (string.IsNullOrWhiteSpace(otpHash))
        {
            return null;
        }

        return await GetByOtpHashAsync(otpHash, ct);
    }

    public Task<PasswordResetRecord?> GetByOtpCodeAsync(string otpCode, CancellationToken ct = default)
    {
        var otpHash = RegistrationOtpStore.HashOtp(otpCode);
        return GetByOtpHashAsync(otpHash, ct);
    }

    public async Task UpdateAsync(PasswordResetRecord record, CancellationToken ct = default)
    {
        await PersistAsync(record, BuildOtpKey(record.OtpHash), ct);
        await _cache.SetStringAsync(BuildPhoneKey(record.PhoneNumber), record.OtpHash, BuildCacheOptions(record.ExpiresAt), ct);
    }

    public Task RemoveAsync(string phoneNumber, CancellationToken ct = default)
        => RemoveByPhoneAsync(phoneNumber, ct);

    private async Task PersistAsync(PasswordResetRecord record, string key, CancellationToken ct)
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
        await _cache.SetStringAsync(key, json, options, ct);
    }

    private async Task<PasswordResetRecord?> GetByOtpHashAsync(string otpHash, CancellationToken ct)
    {
        var key = BuildOtpKey(otpHash);
        var json = await _cache.GetStringAsync(key, ct);
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<PasswordResetRecord>(json, SerializerOptions);
        }
        catch (JsonException)
        {
            await _cache.RemoveAsync(key, ct);
            return null;
        }
    }

    private async Task RemoveByPhoneAsync(string phoneNumber, CancellationToken ct)
    {
        var otpHash = await _cache.GetStringAsync(BuildPhoneKey(phoneNumber), ct);
        if (!string.IsNullOrWhiteSpace(otpHash))
        {
            await _cache.RemoveAsync(BuildOtpKey(otpHash), ct);
        }

        await _cache.RemoveAsync(BuildPhoneKey(phoneNumber), ct);
    }

    private DistributedCacheEntryOptions BuildCacheOptions(DateTime expiresAt)
    {
        var expiration = expiresAt - DateTime.UtcNow;
        if (expiration <= TimeSpan.Zero)
        {
            expiration = TimeSpan.FromSeconds(30);
        }

        return new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration
        };
    }

    private static string BuildPhoneKey(string phoneNumber)
        => $"{PhoneKeyPrefix}{phoneNumber}";

    private static string BuildOtpKey(string otpHash)
        => $"{OtpKeyPrefix}{otpHash}";
}
