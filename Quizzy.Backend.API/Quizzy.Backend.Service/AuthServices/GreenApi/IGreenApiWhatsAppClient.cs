namespace Quizzy.Backend.Service.AuthServices.GreenApi;

public interface IGreenApiWhatsAppClient
{
    Task SendOtpAsync(string phoneNumber, string otpCode, string? countryCallingCode = null, CancellationToken ct = default);
}
