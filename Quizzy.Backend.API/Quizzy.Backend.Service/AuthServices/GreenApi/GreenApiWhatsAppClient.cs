using System;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quizzy.Backend.Infrastructure.Configuration;

namespace Quizzy.Backend.Service.AuthServices.GreenApi;

public class GreenApiWhatsAppClient : IGreenApiWhatsAppClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;
    private readonly GreenApiOptions _options;
    private readonly ILogger<GreenApiWhatsAppClient> _logger;

    public GreenApiWhatsAppClient(
        HttpClient httpClient,
        IOptions<GreenApiOptions> options,
        ILogger<GreenApiWhatsAppClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;

        if (_httpClient.BaseAddress is null)
        {
            var baseAddress = _options.BaseUrl?.Trim();
            if (string.IsNullOrWhiteSpace(baseAddress))
            {
                throw new InvalidOperationException("Green API base URL is not configured.");
            }

            if (!baseAddress.EndsWith("/"))
            {
                baseAddress += "/";
            }

            _httpClient.BaseAddress = new Uri(baseAddress, UriKind.Absolute);
        }
    }

    public async Task SendOtpAsync(string phoneNumber, string otpCode, string? countryCallingCode = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new ArgumentException("Phone number cannot be empty.", nameof(phoneNumber));
        }

        if (string.IsNullOrWhiteSpace(_options.InstanceId) || string.IsNullOrWhiteSpace(_options.Token))
        {
            throw new InvalidOperationException(
                "Green API credentials are not configured. Please set 'GreenApi:InstanceId' and 'GreenApi:Token' in configuration.");
        }

        var sanitizedNumber = NormalizePhoneNumber(phoneNumber, countryCallingCode);

        var payload = new
        {
            chatId = $"{sanitizedNumber}@c.us",
            message = $"Your Quizzy verification code is {otpCode}."
        };

        var endpoint = $"waInstance{_options.InstanceId}/SendMessage/{_options.Token}";

        _logger.LogInformation("Sending WhatsApp OTP via Green API to {Phone}.", sanitizedNumber);

        using var response = await _httpClient.PostAsJsonAsync(endpoint, payload, SerializerOptions, ct);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("Green API send OTP failed with status {StatusCode}: {Body}", response.StatusCode, body);
            throw new InvalidOperationException($"Unable to send OTP via Green API. Status: {(int)response.StatusCode}.");
        }
    }

    private string NormalizePhoneNumber(string phoneNumber, string? countryCallingCode)
    {
        var digits = new string(phoneNumber.Where(char.IsDigit).ToArray());

        if (string.IsNullOrEmpty(digits))
        {
            throw new ArgumentException("Phone number must contain digits.", nameof(phoneNumber));
        }

        var normalizedCountryCode = NormalizeCountryCallingCode(countryCallingCode)
                                    ?? NormalizeCountryCallingCode(_options.DefaultCountryCode);

        if (string.IsNullOrWhiteSpace(normalizedCountryCode))
        {
            return digits;
        }

        if (string.IsNullOrWhiteSpace(countryCallingCode)
            && !digits.StartsWith(normalizedCountryCode, StringComparison.Ordinal)
            && digits.Length >= 11
            && digits[0] != '0')
        {
            return digits;
        }

        var nationalNumber = digits;
    
        if (nationalNumber.Length > 2 && nationalNumber.StartsWith("00", StringComparison.Ordinal))
        {
            nationalNumber = nationalNumber[2..];
        }

        if (nationalNumber.StartsWith(normalizedCountryCode, StringComparison.Ordinal))
        {
            nationalNumber = nationalNumber[normalizedCountryCode.Length..];
        }

        if (nationalNumber.Length > 0 && nationalNumber[0] == '0')
        {
            nationalNumber = nationalNumber[1..];
        }

        if (string.IsNullOrEmpty(nationalNumber))
        {
            throw new ArgumentException("Phone number does not contain a valid national number part.", nameof(phoneNumber));
        }

        var normalized = $"{normalizedCountryCode}{nationalNumber}";

        return normalized;
    }

    private static string? NormalizeCountryCallingCode(string? countryCallingCode)
    {
        if (string.IsNullOrWhiteSpace(countryCallingCode))
        {
            return null;
        }

        var digits = new string(countryCallingCode.Where(char.IsDigit).ToArray());
        return string.IsNullOrWhiteSpace(digits) ? null : digits;
    }
}
